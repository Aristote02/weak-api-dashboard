import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import type { MeterReading, StreamStatus } from '../models/meter-reading';
import { makeMockReading } from '../utils/mock-data';

export const EVENT_NAME = 'meterReadingReceived';

type ReadingHandler = (reading: MeterReading) => void;
type StatusHandler = (status: StreamStatus) => void;

/**
 * Subscribes to real-time meter readings via SignalR, with a 3s timeout
 * fallback to a mock stream (every 10s) when the hub is unreachable.
 */
@Injectable({ providedIn: 'root' })
export class NotificationHubService {
  subscribe(onReading: ReadingHandler, onStatus?: StatusHandler): () => void {
    let disposed = false;
    let mockTimer: ReturnType<typeof setInterval> | null = null;
    let connection: HubConnection | null = null;

    const status = (s: StreamStatus) => {
      if (!disposed) onStatus?.(s);
    };

    status('connecting');

    const startMock = () => {
      if (disposed || mockTimer) return;
      status('mock');
      mockTimer = setInterval(() => {
        onReading(makeMockReading());
      }, 10_000);
    };

    connection = new HubConnectionBuilder()
      .withUrl(environment.signalrHubUrl)
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Error)
      .build();

    connection.on(EVENT_NAME, (payload: MeterReading) => {
      if (!disposed) onReading(payload);
    });

    connection.onreconnecting(() => status('reconnecting'));
    connection.onreconnected(() => status('live'));
    connection.onclose(() => startMock());

    const connectTimeout = setTimeout(() => {
      if (connection?.state !== HubConnectionState.Connected) startMock();
    }, 3000);

    connection
      .start()
      .then(() => {
        if (mockTimer) return;
        status('live');
      })
      .catch(() => startMock());

    return () => {
      disposed = true;
      clearTimeout(connectTimeout);
      if (mockTimer) clearInterval(mockTimer);
      connection?.stop().catch(() => undefined);
    };
  }
}
