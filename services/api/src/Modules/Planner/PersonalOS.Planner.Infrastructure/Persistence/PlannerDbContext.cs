using Microsoft.EntityFrameworkCore;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Infrastructure.Persistence;

public sealed class PlannerDbContext(DbContextOptions<PlannerDbContext> options)
    : DbContext(options), IPlannerUnitOfWork
{
    public const string Schema = "planner";
    public DbSet<PlannerTask> Tasks => Set<PlannerTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlannerDbContext).Assembly);
    }
}
