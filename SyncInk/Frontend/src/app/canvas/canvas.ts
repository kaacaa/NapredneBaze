import {
  AfterViewInit,
  Component,
  ElementRef,
  Input,
  SimpleChanges,
  ViewChild,
} from '@angular/core';
import {
  combineLatest,
  finalize,
  fromEvent,
  merge,
  Observable,
  pairwise,
  Subscription,
  switchMap,
  takeUntil,
  tap,
} from 'rxjs';

import { CommonModule } from '@angular/common';
import { SignalrService } from '../signalr.service';
import { Position, Stroke } from '../models/stroke';
import { Store } from '@ngrx/store';
import { selectBrushColor, selectBrushSize } from '../store/syncink.selectors';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-canvas',
  imports: [CommonModule],
  templateUrl: './canvas.html',
  styleUrl: './canvas.scss',
})
export class Canvas implements AfterViewInit {
  @ViewChild('canvas') public canvas!: ElementRef<HTMLCanvasElement>;
  @Input() public width = 700;
  @Input() public height = 700;

  private cx: CanvasRenderingContext2D;
  private myBrushColor: string;
  private myBrushSize: number;
  private strokes: Stroke[] = [];
  private undoneStrokes: Stroke[] = [];

  constructor(
    private connection: SignalrService,
    private store: Store,
    private route: ActivatedRoute,
  ) {
    this.store.select(selectBrushColor).subscribe((value) => {
      this.myBrushColor = value;
    });
    this.store.select(selectBrushSize).subscribe((value) => {
      this.myBrushSize = value;
    });
  }

  public ngAfterViewInit() {
    const canvasEl: HTMLCanvasElement = this.canvas.nativeElement;

    this.cx = canvasEl.getContext('2d')!;

    canvasEl.width = this.width;
    canvasEl.height = this.height;

    this.cx.fillStyle = '#fff';
    this.cx.fillRect(0, 0, canvasEl.width, canvasEl.height);

    this.cx.lineCap = 'round';

    this.captureEvents(canvasEl);

    this.connection.receivedStrokes$.subscribe((stroke) => {
      this.drawOnCanvas(stroke, true);
    });

    const roomId = this.route.snapshot.paramMap.get('roomId');
    if (roomId) {
      setTimeout(() => {
        this.connection.getHistory(roomId);
      }, 200);
    }
  }

  private captureEvents(canvasEl: HTMLCanvasElement) {
    fromEvent<MouseEvent>(canvasEl, 'mousedown')
      .pipe(
        switchMap(() => {
          const points: Position[] = [];
          const mouseMove$ = fromEvent<MouseEvent>(canvasEl, 'mousemove').pipe(
            takeUntil(fromEvent<MouseEvent>(canvasEl, 'mouseup')),
            takeUntil(fromEvent<MouseEvent>(canvasEl, 'mouseleave')),
          );

          return mouseMove$.pipe(
            pairwise(),
            // record each segment
            tap(([prev, curr]) => {
              const rect = canvasEl.getBoundingClientRect();
              const previousPos: Position = {
                x: prev.clientX - rect.left,
                y: prev.clientY - rect.top,
              };
              const currentPos: Position = {
                x: curr.clientX - rect.left,
                y: curr.clientY - rect.top,
              };
              points.push(previousPos, currentPos);
              // optional: draw live preview
              this.drawSegment(previousPos, currentPos);
            }),
            // finish drag
            finalize(() => {
              if (points.length > 0) {
                const stroke: Stroke = {
                  points,
                  color: this.myBrushColor,
                  size: this.myBrushSize,
                  strokeDate: new Date().toISOString(),
                };
                this.strokes.push(stroke);
                this.undoneStrokes = [];
                this.connection.sendStroke(stroke);
              }
            }),
          );
        }),
      )
      .subscribe();
  }

  private drawOnCanvas(stroke: Stroke, received: boolean = false) {
    this.drawStroke(stroke); // use the multi-point version

    if (!received) {
      this.strokes.push(stroke);
      this.undoneStrokes = [];
      this.connection.sendStroke(stroke);
    }
  }

  public undo() {
    if (!this.strokes.length) return;

    const stroke = this.strokes.pop()!;
    this.undoneStrokes.push(stroke);
    this.redrawCanvas(); // re-render only active strokes
  }

  public redo() {
    if (!this.undoneStrokes.length) return;

    const stroke = this.undoneStrokes.pop()!;
    this.strokes.push(stroke);
    this.redrawCanvas();
  }

  private redrawCanvas() {
    const canvasEl = this.canvas.nativeElement;
    this.cx.clearRect(0, 0, canvasEl.width, canvasEl.height);

    // redraw background
    this.cx.fillStyle = '#fff';
    this.cx.fillRect(0, 0, canvasEl.width, canvasEl.height);

    for (let stroke of this.strokes) {
      this.drawStroke(stroke);
    }
  }

  private drawStroke(stroke: Stroke) {
    if (!this.cx || stroke.points.length < 2) return;

    this.cx.strokeStyle = stroke.color;
    this.cx.lineWidth = stroke.size;
    this.cx.beginPath();

    this.cx.moveTo(stroke.points[0].x, stroke.points[0].y);
    for (let i = 1; i < stroke.points.length; i++) {
      this.cx.lineTo(stroke.points[i].x, stroke.points[i].y);
    }

    this.cx.stroke(); // only call once per stroke
  }

  private drawSegment(prev: Position, cur: Position) {
    if (!this.cx) return;

    this.cx.strokeStyle = this.myBrushColor;
    this.cx.lineWidth = this.myBrushSize;
    this.cx.beginPath();
    this.cx.moveTo(prev.x, prev.y);
    this.cx.lineTo(cur.x, cur.y);
    this.cx.stroke();
  }
}
