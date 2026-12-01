import type { MeterReading, MeterReadingAggregation } from '../models/meter-reading';

export const LOCATIONS = ['Building A', 'Building B', 'Building C', 'Substation N-1', 'Warehouse'];
export const TYPES = ['electricity', 'water', 'gas', 'heat'];

const rand = (min: number, max: number) => min + Math.random() * (max - min);
const pick = <T,>(arr: T[]) => arr[Math.floor(Math.random() * arr.length)];

export function makeMockReading(overrides: Partial<MeterReading> = {}): MeterReading {
  const type = overrides.type ?? pick(TYPES);
  const base = type === 'electricity' ? 80 : type === 'water' ? 30 : type === 'gas' ? 45 : 60;
  const now = new Date();
  return {
    id: crypto.randomUUID(),
    location: overrides.location ?? pick(LOCATIONS),
    type,
    value: overrides.value ?? +rand(base * 0.4, base * 1.6).toFixed(2),
    recordedAt: overrides.recordedAt ?? now.toISOString(),
    ingestedAt: overrides.ingestedAt ?? now.toISOString(),
    ...overrides,
  };
}

export function makeMockReadings(count = 60): MeterReading[] {
  const out: MeterReading[] = [];
  const now = Date.now();
  for (let i = 0; i < count; i++) {
    const ts = new Date(now - i * 1000 * 60 * rand(1, 8)).toISOString();
    out.push(makeMockReading({ recordedAt: ts, ingestedAt: ts }));
  }
  return out.sort((a, b) => +new Date(b.recordedAt) - +new Date(a.recordedAt));
}

export function aggregateBy(
  readings: MeterReading[],
  key: 'location' | 'type',
): MeterReadingAggregation[] {
  const groups = new Map<string, number[]>();
  for (const r of readings) {
    const k = r[key];
    if (!groups.has(k)) groups.set(k, []);
    groups.get(k)!.push(r.value);
  }
  return Array.from(groups.entries())
    .map(([k, values]) => ({
      key: k,
      count: values.length,
      average: +(values.reduce((a, b) => a + b, 0) / values.length).toFixed(2),
      min: +Math.min(...values).toFixed(2),
      max: +Math.max(...values).toFixed(2),
    }))
    .sort((a, b) => b.count - a.count);
}
