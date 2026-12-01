import { Injectable } from '@angular/core';
import {
  ApolloClient,
  ApolloLink,
  gql,
  HttpLink,
  InMemoryCache,
  Observable,
  type FetchResult,
} from '@apollo/client';
import { from, map, of, type Observable as RxObservable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import type { MeterReading, MeterReadingAggregation } from '../models/meter-reading';
import { aggregateBy, makeMockReadings } from '../utils/mock-data';

export const LATEST_READINGS = gql`
  query LatestReadings(
    $location: String
    $type: String
    $recordedFrom: DateTime
    $recordedTo: DateTime
    $take: Int = 50
  ) {
    meterReadings(
      location: $location
      type: $type
      recordedFrom: $recordedFrom
      recordedTo: $recordedTo
      take: $take
    ) {
      id
      location
      type
      value
      recordedAt
      ingestedAt
    }
  }
`;

export const AGGREGATIONS_BY_LOCATION = gql`
  query AggregationsByLocation {
    meterReadingAggregations(groupBy: LOCATION) {
      key
      count
      average
      min
      max
    }
  }
`;

export const AGGREGATIONS_BY_TYPE = gql`
  query AggregationsByType {
    meterReadingAggregations(groupBy: TYPE) {
      key
      count
      average
      min
      max
    }
  }
`;

export interface LatestReadingsVariables {
  location?: string;
  type?: string;
  recordedFrom?: string;
  recordedTo?: string;
  take?: number;
  skip?: number;
}

const mockReadings = makeMockReadings(80);

function mockResolve(operationName: string | undefined, variables: Record<string, unknown>) {
  if (operationName === 'LatestReadings' || operationName === 'FilteredReadings') {
    let data = [...mockReadings];
    const {
      location,
      type,
      recordedFrom,
      recordedTo,
      take = 50,
      skip = 0,
    } = variables as LatestReadingsVariables;
    if (location) data = data.filter((r) => r.location === location);
    if (type) data = data.filter((r) => r.type === type);
    if (recordedFrom) data = data.filter((r) => +new Date(r.recordedAt) >= +new Date(recordedFrom));
    if (recordedTo) data = data.filter((r) => +new Date(r.recordedAt) <= +new Date(recordedTo));
    return { meterReadings: data.slice(skip, skip + take) };
  }
  if (operationName === 'AggregationsByLocation') {
    return { meterReadingAggregations: aggregateBy(mockReadings, 'location') };
  }
  if (operationName === 'AggregationsByType') {
    return { meterReadingAggregations: aggregateBy(mockReadings, 'type') };
  }
  return {};
}

@Injectable({ providedIn: 'root' })
export class GraphqlApiService {
  private readonly client: ApolloClient;
  private lastUsedMock = false;

  constructor() {
    const httpLink = new HttpLink({ uri: environment.graphqlUrl });

    const fallbackLink = new ApolloLink((operation, forward) => {
      return new Observable<FetchResult>((observer) => {
        const sub = forward(operation).subscribe({
          next: (result) => {
            if (result.errors?.length) {
              this.lastUsedMock = true;
              observer.next({
                data: mockResolve(operation.operationName, operation.variables ?? {}),
              });
              observer.complete();
              return;
            }

            this.lastUsedMock = false;
            observer.next(result);
          },
          complete: () => observer.complete(),
          error: () => {
            this.lastUsedMock = true;
            observer.next({
              data: mockResolve(operation.operationName, operation.variables ?? {}),
            });
            observer.complete();
          },
        });
        return () => sub.unsubscribe();
      });
    });

    this.client = new ApolloClient({
      link: fallbackLink.concat(httpLink),
      cache: new InMemoryCache(),
      defaultOptions: {
        watchQuery: { fetchPolicy: 'cache-and-network' },
        query: { fetchPolicy: 'network-only' },
      },
    });
  }

  latestReadings(
    variables: LatestReadingsVariables = {},
  ): RxObservable<{ data: MeterReading[]; usedMock: boolean; error?: Error }> {
    const queryVariables: LatestReadingsVariables = { take: 50 };
    if (variables.location) queryVariables.location = variables.location;
    if (variables.type) queryVariables.type = variables.type;
    if (variables.recordedFrom) queryVariables.recordedFrom = variables.recordedFrom;
    if (variables.recordedTo) queryVariables.recordedTo = variables.recordedTo;
    if (variables.take !== undefined) queryVariables.take = variables.take;
    if (variables.skip !== undefined) queryVariables.skip = variables.skip;

    return from(
      this.client
        .query<{ meterReadings: MeterReading[] }>({
          query: LATEST_READINGS,
          variables: queryVariables,
          fetchPolicy: 'network-only',
          errorPolicy: 'all',
        })
        .then((result) => ({
          data: result.data?.meterReadings ?? [],
          usedMock: this.lastUsedMock,
          error: this.lastUsedMock ? new Error('GraphQL backend unreachable') : undefined,
        })),
    );
  }

  aggregationsByLocation(): RxObservable<MeterReadingAggregation[]> {
    return from(
      this.client.query<{ meterReadingAggregations: MeterReadingAggregation[] }>({
        query: AGGREGATIONS_BY_LOCATION,
        fetchPolicy: 'network-only',
        errorPolicy: 'all',
      }),
    ).pipe(
      map((r) => r.data?.meterReadingAggregations ?? []),
      catchError(() => of(aggregateBy(mockReadings, 'location'))),
    );
  }

  aggregationsByType(): RxObservable<MeterReadingAggregation[]> {
    return from(
      this.client.query<{ meterReadingAggregations: MeterReadingAggregation[] }>({
        query: AGGREGATIONS_BY_TYPE,
        fetchPolicy: 'network-only',
        errorPolicy: 'all',
      }),
    ).pipe(
      map((r) => r.data?.meterReadingAggregations ?? []),
      catchError(() => of(aggregateBy(mockReadings, 'type'))),
    );
  }
}
