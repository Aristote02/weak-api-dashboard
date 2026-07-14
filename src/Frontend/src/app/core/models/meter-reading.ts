/**
 * Meter reading models mirrored from the domain / GraphQL schema.
 * Filled in as the API contract is defined.
 */
export interface MeterReading {
  id: string;
  location: string;
  type: string;
  value: number;
  recordedAt: string;
}

export interface MeterAggregation {
  key: string;
  count: number;
  average: number;
  min: number;
  max: number;
}
