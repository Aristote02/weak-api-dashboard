-- Initial schema for Weak API Dashboard
-- Tables will evolve with domain models; this bootstrap is enough for migrations tooling.

CREATE EXTENSION IF NOT EXISTS "pgcrypto";

CREATE TABLE IF NOT EXISTS meter_readings (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    external_id     TEXT,
    location        TEXT NOT NULL,
    meter_type      TEXT NOT NULL,
    value           DOUBLE PRECISION NOT NULL,
    unit            TEXT,
    recorded_at     TIMESTAMPTZ NOT NULL,
    ingested_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    raw_payload     JSONB
);

CREATE INDEX IF NOT EXISTS ix_meter_readings_recorded_at ON meter_readings (recorded_at DESC);
CREATE INDEX IF NOT EXISTS ix_meter_readings_location ON meter_readings (location);
CREATE INDEX IF NOT EXISTS ix_meter_readings_meter_type ON meter_readings (meter_type);

CREATE TABLE IF NOT EXISTS outbox_events (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    event_type      TEXT NOT NULL,
    payload         JSONB NOT NULL,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_at    TIMESTAMPTZ
);
