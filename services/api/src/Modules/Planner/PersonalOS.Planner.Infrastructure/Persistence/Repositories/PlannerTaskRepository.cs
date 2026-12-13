using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Infrastructure.Persistence.Repositories;

internal sealed class PlannerTaskRepository(
    PlannerDbContext context) : IPlannerTaskRepository
{
    public void Add(PlannerTask task)
    {
        context.Tasks.Add(task);
    }
}