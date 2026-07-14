using GraphQLGateway.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GraphQLGateway.Infrastructure.Data.MappingConfiguration;

public sealed class MeterReadingMappingConfiguration : IEntityTypeConfiguration<MeterReading>
{
    public void Configure(EntityTypeBuilder<MeterReading> builder)
    {
        builder.ToTable("meter_readings");

        builder.HasKey(reading => reading.Id);

        builder.Property(reading => reading.Id).HasColumnName("id");
        builder.Property(reading => reading.ExternalId).HasColumnName("external_id");
        builder.Property(reading => reading.Location).HasColumnName("location").IsRequired();
        builder.Property(reading => reading.MeterType).HasColumnName("meter_type").IsRequired();
        builder.Property(reading => reading.Value).HasColumnName("value");
        builder.Property(reading => reading.Unit).HasColumnName("unit");
        builder.Property(reading => reading.RecordedAt).HasColumnName("recorded_at");
        builder.Property(reading => reading.IngestedAt).HasColumnName("ingested_at");
        builder.Property(reading => reading.RawPayload).HasColumnName("raw_payload").HasColumnType("jsonb");
    }
}
