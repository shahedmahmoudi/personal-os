using Microsoft.Extensions.DependencyInjection;

namespace PersonalOS.Planner.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPlannerInfrastructure(
        this IServiceCollection services)
    {
        return services;
    }
}