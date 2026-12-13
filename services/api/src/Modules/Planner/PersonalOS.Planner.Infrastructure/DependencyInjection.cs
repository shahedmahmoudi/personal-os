using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalOS.Planner.Infrastructure.Persistence;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.CreateTask;
using PersonalOS.Planner.Infrastructure.Persistence.Repositories;
using PersonalOS.Planner.Application.Tasks.GetTask;
using PersonalOS.Planner.Application.Tasks.GetTasks;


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

        services.AddScoped<
            IPlannerTaskRepository,
            PlannerTaskRepository>();


        services.AddScoped<IPlannerUnitOfWork>(
            provider => provider.GetRequiredService<PlannerDbContext>());

        services.AddScoped<CreateTaskCommandHandler>();
        services.AddScoped<GetTaskQueryHandler>();
        services.AddScoped<GetTasksQueryHandler>();
        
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