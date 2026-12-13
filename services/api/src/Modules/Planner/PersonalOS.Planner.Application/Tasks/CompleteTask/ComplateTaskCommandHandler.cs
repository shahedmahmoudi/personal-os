using PersonalOS.Planner.Application.Abstractions.Persistence;

namespace PersonalOS.Planner.Application.Tasks.CompleteTask;

public sealed class CompleteTaskCommandHandler(
    IPlannerTaskRepository repository,
    IPlannerUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        CompleteTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var task = await repository.GetForUpdateAsync(
            command.Id,
            cancellationToken);

        if (task is null)
        {
            return false;
        }

        task.Complete();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}