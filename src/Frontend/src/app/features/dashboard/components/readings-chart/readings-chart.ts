import {
  Component,
  effect,
  ElementRef,
  input,
  OnDestroy,
  signal,
  viewChild,
} from '@angular/core';
import {
  Chart,
  Filler,
  LineController,
  LineElement,
  LinearScale,
  CategoryScale,
  PointElement,
  Tooltip,
  Legend,
  type ChartConfiguration,
} from 'chart.js';
import type { ChartGranularity, MeterReading } from '../../../../core/models/meter-reading';
import {
  buildSeries,
  CHART_COLORS,
  GRANULARITY_OPTIONS,
} from '../../../../core/utils/chart-series';

Chart.register(
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Filler,
  Tooltip,
  Legend,
);

@Component({
  selector: 'app-readings-chart',
  standalone: true,
  templateUrl: './readings-chart.html',
  styleUrl: './readings-chart.scss',
})
export class ReadingsChart implements OnDestroy {
  readonly readings = input.required<MeterReading[]>();

  protected readonly granularity = signal<ChartGranularity>('1m');
  protected readonly options = GRANULARITY_OPTIONS;
  protected readonly legendTypes = signal<string[]>([]);

  private readonly canvas = viewChild<ElementRef<HTMLCanvasElement>>('chartCanvas');
  private chart?: Chart;

  constructor() {
    effect(() => {
      const readings = this.readings();
      const gran = this.granularity();
      const { data, types } = buildSeries(readings, gran);
      this.legendTypes.set(types);
      queueMicrotask(() => this.render(data, types));
    });
  }

  protected setGranularity(value: ChartGranularity) {
    this.granularity.set(value);
  }

  protected colorFor(type: string) {
    return CHART_COLORS[type] ?? '#4ade80';
  }

  ngOnDestroy() {
    this.chart?.destroy();
  }

  private render(
    data: ReturnType<typeof buildSeries>['data'],
    types: string[],
  ) {
    const canvas = this.canvas()?.nativeElement;
    if (!canvas) return;

    const datasets = types.map((t) => {
      const c = CHART_COLORS[t] ?? '#4ade80';
      return {
        label: t,
        data: data.map((row) => (typeof row[t] === 'number' ? (row[t] as number) : null)),
        borderColor: c,
        backgroundColor: (ctx: { chart: Chart }) => {
          const { ctx: c2, chartArea } = ctx.chart;
          if (!chartArea) return c + '55';
          const gradient = c2.createLinearGradient(0, chartArea.top, 0, chartArea.bottom);
          gradient.addColorStop(0, c + '8c');
          gradient.addColorStop(1, c + '00');
          return gradient;
        },
        borderWidth: 2,
        fill: true,
        tension: 0.35,
        pointRadius: 0,
        pointHoverRadius: 4,
        spanGaps: true,
      };
    });

    const config: ChartConfiguration<'line'> = {
      type: 'line',
      data: {
        labels: data.map((d) => d.time),
        datasets,
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        interaction: { mode: 'index', intersect: false },
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: 'oklch(0.19 0.05 270 / 92%)',
            borderColor: 'oklch(1 0 0 / 12%)',
            borderWidth: 1,
            titleColor: 'oklch(0.75 0.03 265)',
            bodyColor: 'oklch(0.97 0.01 260)',
            padding: 12,
          },
        },
        scales: {
          x: {
            grid: { display: false },
            ticks: { color: 'oklch(1 0 0 / 40%)', font: { size: 11 }, maxRotation: 0 },
            border: { display: false },
          },
          y: {
            grid: { color: 'oklch(1 0 0 / 6%)' },
            ticks: { color: 'oklch(1 0 0 / 40%)', font: { size: 11 } },
            border: { display: false },
          },
        },
        animation: { duration: 800 },
      },
    };

    if (this.chart) {
      this.chart.data = config.data;
      this.chart.update();
    } else {
      this.chart = new Chart(canvas, config);
    }
  }
}
