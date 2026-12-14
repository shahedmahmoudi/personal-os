using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics;
using PersonalOS.Planner.Presentation.Exceptions;


namespace PersonalOS.Planner.Presentation;

public static class PlannerModule
{
    public static IServiceCollection AddPlannerModule(
        this IServiceCollection services)
    {
        services.AddControllers()
            .AddApplicationPart(typeof(PlannerModule).Assembly);
        
        services.AddExceptionHandler<PlannerExceptionHandler>();
        return services;
    }

   
}