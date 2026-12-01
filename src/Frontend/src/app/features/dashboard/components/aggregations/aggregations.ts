import { DecimalPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import type { MeterReadingAggregation } from '../../../../core/models/meter-reading';

@Component({
  selector: 'app-aggregations',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './aggregations.html',
  styleUrl: './aggregations.scss',
})
export class Aggregations {
  readonly byLocation = input<MeterReadingAggregation[]>([]);
  readonly byType = input<MeterReadingAggregation[]>([]);

  protected avgPos(agg: MeterReadingAggregation) {
    const spread = agg.max - agg.min || 1;
    return ((agg.average - agg.min) / spread) * 100;
  }
}
