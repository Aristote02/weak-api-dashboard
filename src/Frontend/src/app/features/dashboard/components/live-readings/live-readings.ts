import { Component, computed, effect, HostListener, input, signal } from '@angular/core';
import { formatDistanceToNow } from 'date-fns';
import type { MeterReading, StreamStatus } from '../../../../core/models/meter-reading';
import { downloadReadingsCsv } from '../../../../core/utils/export-csv';
import { ReadingDetail } from '../reading-detail/reading-detail';
import { StreamStatusBadge } from '../stream-status/stream-status';

const TYPE_META: Record<string, { color: string; unit: string; ring: string; icon: string }> = {
  electricity: {
    color: 'var(--aurora-1)',
    unit: 'kWh',
    ring: 'oklch(0.78 0.18 155 / 40%)',
    icon: 'zap',
  },
  water: {
    color: 'var(--aurora-3)',
    unit: 'm³',
    ring: 'oklch(0.7 0.18 220 / 40%)',
    icon: 'droplet',
  },
  gas: {
    color: 'var(--aurora-4)',
    unit: 'm³',
    ring: 'oklch(0.75 0.19 340 / 40%)',
    icon: 'flame',
  },
  heat: {
    color: 'var(--aurora-2)',
    unit: 'MJ',
    ring: 'oklch(0.72 0.17 300 / 40%)',
    icon: 'thermometer',
  },
};

function meta(type: string) {
  return TYPE_META[type] ?? TYPE_META['electricity'];
}

@Component({
  selector: 'app-live-readings',
  standalone: true,
  imports: [StreamStatusBadge, ReadingDetail],
  templateUrl: './live-readings.html',
  styleUrl: './live-readings.scss',
})
export class LiveReadings {
  readonly readings = input.required<MeterReading[]>();
  readonly loading = input(false);
  readonly error = input<Error | undefined>(undefined);
  readonly status = input<StreamStatus>('mock');

  protected readonly paused = signal(false);
  protected readonly flashIncoming = signal(0);
  protected readonly selected = signal<MeterReading | null>(null);
  private frozenIds = signal<Set<string> | null>(null);
  private frozenList = signal<MeterReading[] | null>(null);

  protected readonly display = computed(() => {
    const frozen = this.frozenList();
    const source = this.paused() && frozen ? frozen : this.readings();
    return source.slice(0, 12);
  });

  constructor() {
    effect(() => {
      if (!this.paused()) return;
      const ids = this.frozenIds();
      if (!ids) return;
      const incoming = this.readings().filter((r) => !ids.has(r.id)).length;
      this.flashIncoming.set(incoming);
    });
  }

  @HostListener('window:keydown', ['$event'])
  onKey(e: KeyboardEvent) {
    const target = e.target as HTMLElement | null;
    if (target && /input|textarea|select/i.test(target.tagName)) return;
    if (e.code === 'Space') {
      e.preventDefault();
      this.togglePause();
    }
    if (e.key === 'Escape') this.selected.set(null);
  }

  protected togglePause() {
    this.paused.update((p) => {
      const next = !p;
      if (next) {
        const snap = this.readings();
        this.frozenList.set(snap);
        this.frozenIds.set(new Set(snap.map((r) => r.id)));
      } else {
        this.frozenList.set(null);
        this.frozenIds.set(null);
        this.flashIncoming.set(0);
      }
      return next;
    });
  }

  protected exportCsv() {
    downloadReadingsCsv(this.readings());
  }

  protected select(r: MeterReading) {
    this.selected.set(r);
  }

  protected closeDetail() {
    this.selected.set(null);
  }

  protected metaFor(type: string) {
    return meta(type);
  }

  protected relativeTime(iso: string) {
    return formatDistanceToNow(new Date(iso), { addSuffix: true });
  }

  protected historyFor(selected: MeterReading | null) {
    if (!selected) return [];
    return this.readings().filter(
      (r) => r.location === selected.location && r.type === selected.type,
    );
  }

  protected skeletons = Array.from({ length: 6 });
}
