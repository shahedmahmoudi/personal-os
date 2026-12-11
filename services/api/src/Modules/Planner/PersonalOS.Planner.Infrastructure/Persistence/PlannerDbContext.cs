using Microsoft.EntityFrameworkCore;

namespace PersonalOS.Planner.Infrastructure.Persistence;

public sealed class PlannerDbContext(
    DbContextOptions<PlannerDbContext> options)
    : DbContext(options)
{
    public const string Schema = "planner";

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PlannerDbContext).Assembly);
    }
}