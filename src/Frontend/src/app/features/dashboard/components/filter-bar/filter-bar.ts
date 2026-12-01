import { Component, computed, input, output } from '@angular/core';
import type { DashboardFilters, TimeRange } from '../../../../core/models/meter-reading';
import { LOCATIONS, TYPES } from '../../../../core/utils/mock-data';

const RANGES: { value: TimeRange; label: string }[] = [
  { value: '15m', label: 'Last 15 min' },
  { value: '1h', label: 'Last hour' },
  { value: '24h', label: 'Last 24 h' },
  { value: '7d', label: 'Last 7 days' },
  { value: 'all', label: 'All time' },
];

@Component({
  selector: 'app-filter-bar',
  standalone: true,
  templateUrl: './filter-bar.html',
  styleUrl: './filter-bar.scss',
})
export class FilterBar {
  readonly filters = input.required<DashboardFilters>();
  readonly filtersChange = output<DashboardFilters>();

  protected readonly locations = LOCATIONS;
  protected readonly types = TYPES;
  protected readonly ranges = RANGES;

  protected readonly hasActive = computed(() => {
    const f = this.filters();
    return !!(
      f.location ||
      f.type ||
      (f.search && f.search.length > 0) ||
      (f.range && f.range !== 'all')
    );
  });

  protected onSearch(value: string) {
    this.filtersChange.emit({ ...this.filters(), search: value });
  }

  protected onLocation(value: string) {
    this.filtersChange.emit({ ...this.filters(), location: value || undefined });
  }

  protected onType(value: string) {
    this.filtersChange.emit({ ...this.filters(), type: value || undefined });
  }

  protected onRange(value: string) {
    this.filtersChange.emit({ ...this.filters(), range: (value as TimeRange) || 'all' });
  }

  protected clear() {
    this.filtersChange.emit({ range: 'all' });
  }
}
