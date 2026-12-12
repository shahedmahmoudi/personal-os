using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalOS.Planner.Infrastructure.Persistence;


namespace PersonalOS.Planner.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlannerInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            connectionString);

        services.AddDbContext<PlannerDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    PlannerDbContext.Schema)));



        return services;
    }
     public static IHealthChecksBuilder AddPlannerHealthChecks(
        this IHealthChecksBuilder builder)
    {
        return builder.AddDbContextCheck<PlannerDbContext>(
            name: "planner-database",
            tags: ["ready"]);
    }
}