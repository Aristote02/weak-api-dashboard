import { format } from 'date-fns';
import type { ChartGranularity, MeterReading } from '../models/meter-reading';

export type ChartBucket = { time: string; ts: number } & Record<string, number | string>;

export const GRANULARITY_OPTIONS: {
  value: ChartGranularity;
  label: string;
  ms: number;
  fmt: string;
}[] = [
  { value: '10s', label: '10 sec', ms: 10_000, fmt: 'HH:mm:ss' },
  { value: '1m', label: '1 min', ms: 60_000, fmt: 'HH:mm' },
  { value: '1h', label: '1 hour', ms: 3_600_000, fmt: 'dd MMM HH:00' },
];

export const CHART_COLORS: Record<string, string> = {
  electricity: '#4ade80',
  water: '#38bdf8',
  gas: '#f472b6',
  heat: '#a78bfa',
};

export function buildSeries(readings: MeterReading[], granularity: ChartGranularity) {
  const g = GRANULARITY_OPTIONS.find((x) => x.value === granularity) ?? GRANULARITY_OPTIONS[1];
  const buckets = new Map<number, Record<string, number[]>>();
  const types = new Set<string>();

  for (const r of readings) {
    const ts = Math.floor(+new Date(r.recordedAt) / g.ms) * g.ms;
    types.add(r.type);
    if (!buckets.has(ts)) buckets.set(ts, {});
    const b = buckets.get(ts)!;
    if (!b[r.type]) b[r.type] = [];
    b[r.type].push(r.value);
  }

  const data: ChartBucket[] = Array.from(buckets.entries())
    .sort(([a], [b]) => a - b)
    .map(([ts, m]) => {
      const row: ChartBucket = { time: format(new Date(ts), g.fmt), ts };
      for (const type of types) {
        const vals = m[type] ?? [];
        if (vals.length) {
          row[type] = +(vals.reduce((a, b) => a + b, 0) / vals.length).toFixed(2);
        }
      }
      return row;
    })
    .slice(-40);

  return { data, types: Array.from(types) };
}
