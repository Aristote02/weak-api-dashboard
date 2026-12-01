import type { MeterReading } from '../models/meter-reading';

const HEADERS = ['id', 'location', 'type', 'value', 'recordedAt', 'ingestedAt'] as const;

function escapeCsv(value: unknown) {
  const s = String(value ?? '');
  return /[",\n]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s;
}

export function readingsToCsv(readings: MeterReading[]) {
  const rows = readings.map((r) => HEADERS.map((h) => escapeCsv(r[h])).join(','));
  return [HEADERS.join(','), ...rows].join('\n');
}

export function downloadReadingsCsv(readings: MeterReading[], filename = 'meter-readings.csv') {
  const blob = new Blob([readingsToCsv(readings)], { type: 'text/csv;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  a.click();
  URL.revokeObjectURL(url);
}
