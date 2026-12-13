using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Abstractions.Persistence;

public interface IPlannerTaskRepository
{
    void Add(PlannerTask task);
}