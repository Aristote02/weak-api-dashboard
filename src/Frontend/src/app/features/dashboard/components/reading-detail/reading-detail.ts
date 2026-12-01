import {
  Component,
  computed,
  effect,
  ElementRef,
  input,
  OnDestroy,
  output,
  viewChild,
} from '@angular/core';
import { format } from 'date-fns';
import {
  Chart,
  Filler,
  LineController,
  LineElement,
  LinearScale,
  CategoryScale,
  PointElement,
  Tooltip,
  type ChartConfiguration,
} from 'chart.js';
import type { MeterReading } from '../../../../core/models/meter-reading';

Chart.register(
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Filler,
  Tooltip,
);

@Component({
  selector: 'app-reading-detail',
  standalone: true,
  templateUrl: './reading-detail.html',
  styleUrl: './reading-detail.scss',
})
export class ReadingDetail implements OnDestroy {
  readonly reading = input<MeterReading | null>(null);
  readonly history = input<MeterReading[]>([]);
  readonly color = input('#4ade80');
  readonly unit = input('kWh');
  readonly closed = output<void>();

  private readonly canvas = viewChild<ElementRef<HTMLCanvasElement>>('sparkline');
  private chart?: Chart;

  protected readonly series = computed(() =>
    this.history()
      .slice()
      .sort((a, b) => +new Date(a.recordedAt) - +new Date(b.recordedAt))
      .slice(-40)
      .map((r) => ({ t: format(new Date(r.recordedAt), 'HH:mm:ss'), v: r.value })),
  );

  protected readonly avg = computed(() => {
    const values = this.series().map((s) => s.v);
    return values.length ? values.reduce((a, b) => a + b, 0) / values.length : 0;
  });

  constructor() {
    effect(() => {
      const reading = this.reading();
      const series = this.series();
      const color = this.color();
      if (!reading) {
        this.destroyChart();
        return;
      }
      // Defer until canvas is in DOM
      queueMicrotask(() => this.renderChart(series, color));
    });
  }

  protected formatTime(iso: string) {
    return format(new Date(iso), 'HH:mm:ss');
  }

  protected close() {
    this.closed.emit();
  }

  ngOnDestroy() {
    this.destroyChart();
  }

  private renderChart(series: { t: string; v: number }[], color: string) {
    const canvas = this.canvas()?.nativeElement;
    if (!canvas) return;

    const config: ChartConfiguration<'line'> = {
      type: 'line',
      data: {
        labels: series.map((s) => s.t),
        datasets: [
          {
            data: series.map((s) => s.v),
            borderColor: color,
            backgroundColor: (ctx) => {
              const chart = ctx.chart;
              const { ctx: c, chartArea } = chart;
              if (!chartArea) return color + '33';
              const gradient = c.createLinearGradient(0, chartArea.top, 0, chartArea.bottom);
              gradient.addColorStop(0, color + '99');
              gradient.addColorStop(1, color + '00');
              return gradient;
            },
            borderWidth: 2,
            fill: true,
            tension: 0.35,
            pointRadius: 0,
            pointHoverRadius: 3,
          },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: 'oklch(0.19 0.05 270 / 92%)',
            borderColor: 'oklch(1 0 0 / 12%)',
            borderWidth: 1,
            titleColor: 'oklch(0.75 0.03 265)',
            bodyColor: 'oklch(0.97 0.01 260)',
            padding: 10,
          },
        },
        scales: {
          x: { display: false },
          y: { display: false },
        },
        animation: { duration: 600 },
      },
    };

    if (this.chart) {
      this.chart.data = config.data;
      this.chart.update();
    } else {
      this.chart = new Chart(canvas, config);
    }
  }

  private destroyChart() {
    this.chart?.destroy();
    this.chart = undefined;
  }
}
