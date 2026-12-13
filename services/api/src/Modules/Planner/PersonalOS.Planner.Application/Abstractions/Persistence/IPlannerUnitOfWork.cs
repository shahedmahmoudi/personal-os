namespace PersonalOS.Planner.Application.Abstractions.Persistence;

public interface IPlannerUnitOfWork
{
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}