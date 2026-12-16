using PersonalOS.Planner.Application.Tasks.Models;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Abstractions.Persistence;

public interface IPlannerTaskRepository
{
    void Add(PlannerTask task);
    Task<PlannerTaskDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlannerTaskDto>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default);
    Task<PlannerTask?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
}