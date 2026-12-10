using Microsoft.Extensions.DependencyInjection;

namespace PersonalOS.Planner.Presentation;

public static class PlannerModule
{
    public static IServiceCollection AddPlannerModule(
        this IServiceCollection services)
    {
        services.AddControllers()
            .AddApplicationPart(typeof(PlannerModule).Assembly);

        return services;
    }
}