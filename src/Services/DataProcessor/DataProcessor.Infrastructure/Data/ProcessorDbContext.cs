using DataProcessor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataProcessor.Infrastructure.Data;

public sealed class ProcessorDbContext : DbContext
{
    public ProcessorDbContext(DbContextOptions<ProcessorDbContext> options)
        : base(options)
    {
    }

    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProcessorDbContext).Assembly);
    }
}
