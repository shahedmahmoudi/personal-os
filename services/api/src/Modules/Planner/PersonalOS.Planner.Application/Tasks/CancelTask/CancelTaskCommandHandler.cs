using PersonalOS.Planner.Application.Abstractions.Persistence;

namespace PersonalOS.Planner.Application.Tasks.CancelTask;

public sealed class CancelTaskCommandHandler(
    IPlannerTaskRepository repository,
    IPlannerUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        CancelTaskCommand command,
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

        task.Cancel();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}