import { AfterViewInit, Component, OnInit } from '@angular/core';
import { SignalrService } from '../signalr.service';
import { Canvas } from '../canvas/canvas';
import { BrushSettings } from '../brush-settings/brush-settings';

@Component({
  selector: 'app-room',
  imports: [Canvas, BrushSettings],
  templateUrl: './room.html',
  styleUrl: './room.scss',
})
export class Room {
  constructor(private signalrService: SignalrService) {}

  async LeaveRoom() {
    this.signalrService.leaveRoom();
  }
}
