using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Application.Tasks.CreateTask;

public sealed class CreateTaskCommandHandler(
    IPlannerTaskRepository repository,
    IPlannerUnitOfWork unitOfWork)
{
    public async Task<Guid> HandleAsync(
        CreateTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var task = PlannerTask.Create(
            command.Title,
            command.Description,
            command.Priority,
            command.DueDate);

        repository.Add(task);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return task.Id;
    }
}