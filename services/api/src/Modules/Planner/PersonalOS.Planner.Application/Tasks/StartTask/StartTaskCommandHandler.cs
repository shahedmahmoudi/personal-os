using PersonalOS.Planner.Application.Abstractions.Persistence;

namespace PersonalOS.Planner.Application.Tasks.StartTask;

public sealed class StartTaskCommandHandler(
    IPlannerTaskRepository repository,
    IPlannerUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        StartTaskCommand command,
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

        task.Start();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}