import { Component, computed, DestroyRef, inject, OnInit, signal } from '@angular/core';
import type {
  DashboardFilters,
  MeterReading,
  MeterReadingAggregation,
  StreamStatus,
} from '../../core/models/meter-reading';
import { GraphqlApiService } from '../../core/services/graphql-api.service';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { AuroraBackground } from '../../shared/components/aurora-background/aurora-background';
import { ScrollReveal } from '../../shared/components/scroll-reveal/scroll-reveal';
import { Aggregations } from './components/aggregations/aggregations';
import { FilterBar } from './components/filter-bar/filter-bar';
import { Hero } from './components/hero/hero';
import { LiveReadings } from './components/live-readings/live-readings';
import { ReadingsChart } from './components/readings-chart/readings-chart';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    AuroraBackground,
    ScrollReveal,
    Hero,
    FilterBar,
    LiveReadings,
    ReadingsChart,
    Aggregations,
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit {
  private readonly graphql = inject(GraphqlApiService);
  private readonly hub = inject(NotificationHubService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly filters = signal<DashboardFilters>({ range: 'all' });
  protected readonly liveReadings = signal<MeterReading[]>([]);
  protected readonly serverReadings = signal<MeterReading[]>([]);
  protected readonly streamStatus = signal<StreamStatus>('connecting');
  protected readonly loading = signal(true);
  protected readonly queryError = signal<Error | undefined>(undefined);
  protected readonly byLocation = signal<MeterReadingAggregation[]>([]);
  protected readonly byType = signal<MeterReadingAggregation[]>([]);

  private destroyed = false;
  private loadSeq = 0;

  protected readonly recordedFrom = computed(() => {
    const range = this.filters().range;
    const now = Date.now();
    switch (range) {
      case '15m':
        return new Date(now - 15 * 60_000).toISOString();
      case '1h':
        return new Date(now - 60 * 60_000).toISOString();
      case '24h':
        return new Date(now - 24 * 60 * 60_000).toISOString();
      case '7d':
        return new Date(now - 7 * 24 * 60 * 60_000).toISOString();
      default:
        return undefined;
    }
  });

  protected readonly readings = computed(() => {
    const filters = this.filters();
    const recordedFrom = this.recordedFrom();
    const merged = [...this.liveReadings(), ...this.serverReadings()];
    const seen = new Set<string>();
    const dedup: MeterReading[] = [];
    const q = filters.search?.trim().toLowerCase();
    const fromTs = recordedFrom ? +new Date(recordedFrom) : null;

    for (const r of merged) {
      if (seen.has(r.id)) continue;
      if (filters.location && r.location !== filters.location) continue;
      if (filters.type && r.type !== filters.type) continue;
      if (fromTs && +new Date(r.recordedAt) < fromTs) continue;
      if (q && !`${r.location} ${r.type}`.toLowerCase().includes(q)) continue;
      seen.add(r.id);
      dedup.push(r);
    }

    return dedup.sort((a, b) => +new Date(b.recordedAt) - +new Date(a.recordedAt));
  });

  protected readonly liveCount = computed(
    () => this.readings().length + this.liveReadings().length,
  );

  ngOnInit() {
    const unsub = this.hub.subscribe(
      (r) => {
        if (!this.destroyed) {
          this.liveReadings.update((prev) => [r, ...prev].slice(0, 60));
        }
      },
      (s) => {
        if (!this.destroyed) this.streamStatus.set(s);
      },
    );
    this.destroyRef.onDestroy(() => {
      this.destroyed = true;
      unsub();
    });

    this.loadAggregations();
    this.loadReadings();
  }

  protected onFiltersChange(f: DashboardFilters) {
    const prev = this.filters();
    this.filters.set(f);
    if (prev.location !== f.location || prev.type !== f.type || prev.range !== f.range) {
      this.loadReadings();
    }
  }

  private loadReadings() {
    const seq = ++this.loadSeq;
    this.loading.set(true);
    const f = this.filters();
    this.graphql
      .latestReadings({
        take: 50,
        location: f.location,
        type: f.type,
        recordedFrom: this.recordedFrom(),
      })
      .subscribe({
        next: (result) => {
          if (this.destroyed || seq !== this.loadSeq) return;
          this.serverReadings.set(result.data);
          this.queryError.set(result.usedMock ? result.error : undefined);
          this.loading.set(false);
        },
        error: (err: Error) => {
          if (this.destroyed || seq !== this.loadSeq) return;
          this.queryError.set(err);
          this.loading.set(false);
        },
      });
  }

  private loadAggregations() {
    this.graphql.aggregationsByLocation().subscribe((data) => {
      if (!this.destroyed) this.byLocation.set(data);
    });
    this.graphql.aggregationsByType().subscribe((data) => {
      if (!this.destroyed) this.byType.set(data);
    });
  }
}
