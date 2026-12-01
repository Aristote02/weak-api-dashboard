export interface MeterReading {
  id: string;
  location: string;
  type: string;
  value: number;
  recordedAt: string;
  ingestedAt: string;
}

export interface MeterReadingAggregation {
  key: string;
  count: number;
  average: number;
  min: number;
  max: number;
}

/** @deprecated Use MeterReadingAggregation */
export type MeterAggregation = MeterReadingAggregation;

export type StreamStatus = 'connecting' | 'live' | 'reconnecting' | 'mock';

export type TimeRange = '15m' | '1h' | '24h' | '7d' | 'all';

export type ChartGranularity = '10s' | '1m' | '1h';

export interface DashboardFilters {
  location?: string;
  type?: string;
  search?: string;
  range?: TimeRange;
}
