import { Injectable } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import * as signalR from '@microsoft/signalr';
import { Stroke } from './models/stroke';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SignalrService {
  private hubConnection!: signalR.HubConnection;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
  ) {}

  private strokeSubject = new Subject<Stroke>();
  public receivedStrokes$ = this.strokeSubject.asObservable();

  start() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5177/syncInkHub', { withCredentials: true })
      .withAutomaticReconnect()
      .build();

    this.receiveStroke();

    this.hubConnection
      .start()
      .then(async () => {
        console.log('SignalR connected');
      })
      .catch((err) => console.error(err));
  }

  async reqRoom() {
    const roomId = this.route.snapshot.paramMap.get('roomId');
    if (!roomId) {
      const roomId = await this.hubConnection.invoke<string>('MakeRoom');
      this.router.navigate(['room/', roomId]);
    }
  }
  async joinRoom(roomName: string) {
    const roomId = await this.hubConnection.invoke<string>('JoinRoom', roomName);
    this.router.navigate(['room/', roomId]);
  }
  async leaveRoom() {
    this.hubConnection.invoke('LeaveRoom');
    this.router.navigate(['home']);
  }

  sendStroke(stroke: Stroke) {
    this.hubConnection.invoke('SendStroke', stroke).catch((err) => console.error(err));
  }

  receiveStroke() {
    this.hubConnection.on('ReceiveStroke', (stroke: Stroke) => {
      this.strokeSubject.next(stroke);
    });
  }

  async getHistory(roomName: string) {
    if (this.hubConnection.state === signalR.HubConnectionState.Connected) {
      await this.hubConnection.invoke('GetHistory', roomName);
    }
  }
}
