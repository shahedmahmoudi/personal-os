using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.Models;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Infrastructure.Persistence.Repositories;

internal sealed class PlannerTaskRepository(
    PlannerDbContext context) : IPlannerTaskRepository
{
    private static readonly
        Expression<Func<PlannerTask, PlannerTaskDto>>
        Projection = task => new PlannerTaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.DueDate,
            task.CreatedAt,
            task.UpdatedAt,
            task.CompletedAt);

    public void Add(PlannerTask task)
    {
        context.Tasks.Add(task);
    }

    public Task<PlannerTaskDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return context.Tasks
            .AsNoTracking()
            .Where(task => task.Id == id)
            .Select(Projection)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PlannerTaskDto>> GetAllAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await context.Tasks
            .AsNoTracking()
            .OrderByDescending(task => task.CreatedAt)
            .ThenBy(task => task.Id)
            .Skip(skip)
            .Take(take)
            .Select(Projection)
            .ToListAsync(cancellationToken);
    }
    public Task<PlannerTask?> GetForUpdateAsync(
    Guid id,
    CancellationToken cancellationToken = default)
    {
        return context.Tasks
            .AsTracking()
            .SingleOrDefaultAsync(
                task => task.Id == id,
                cancellationToken);
    }
}