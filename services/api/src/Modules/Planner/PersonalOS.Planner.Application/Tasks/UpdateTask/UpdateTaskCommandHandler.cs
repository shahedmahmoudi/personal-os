using PersonalOS.Planner.Application.Abstractions.Persistence;

namespace PersonalOS.Planner.Application.Tasks.UpdateTask;

public sealed class UpdateTaskCommandHandler(
    IPlannerTaskRepository repository,
    IPlannerUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(
        UpdateTaskCommand command,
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

        task.Update(
            command.Title,
            command.Description,
            command.Priority,
            command.DueDate);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}