import { Component, computed, input } from '@angular/core';
import type { StreamStatus } from '../../../../core/models/meter-reading';

@Component({
  selector: 'app-stream-status',
  standalone: true,
  templateUrl: './stream-status.html',
  styleUrl: './stream-status.scss',
})
export class StreamStatusBadge {
  readonly status = input.required<StreamStatus>();

  protected readonly meta = computed(() => {
    switch (this.status()) {
      case 'connecting':
        return {
          label: 'Connecting…',
          className: 'text-muted-foreground',
          spin: true,
          icon: 'loader',
        };
      case 'live':
        return { label: 'Live · SignalR', className: 'text-primary', spin: false, icon: 'radio' };
      case 'reconnecting':
        return {
          label: 'Reconnecting…',
          className: 'text-accent-foreground',
          spin: true,
          icon: 'refresh',
        };
      default:
        return {
          label: 'Offline · mock stream',
          className: 'text-muted-foreground',
          spin: false,
          icon: 'wifi-off',
        };
    }
  });
}
