using NSubstitute;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.StartTask;
using PersonalOS.Planner.Application.Tasks.CompleteTask;
using PersonalOS.Planner.Application.Tasks.CancelTask;
using PersonalOS.Planner.Domain.Tasks;
using Xunit;
using PersonalOS.Planner.Domain.Exceptions;

namespace PersonalOS.UnitTests.Planner.Application;

public sealed class TaskLifecycleCommandHandlerTests
{
    private readonly IPlannerTaskRepository _repository =
        Substitute.For<IPlannerTaskRepository>();

    private readonly IPlannerUnitOfWork _unitOfWork =
        Substitute.For<IPlannerUnitOfWork>();

    [Theory]
    [InlineData("Start", PlannerTaskStatus.Pending,
        PlannerTaskStatus.InProgress)]
    [InlineData("Complete", PlannerTaskStatus.InProgress,
        PlannerTaskStatus.Completed)]
    [InlineData("Cancel", PlannerTaskStatus.Pending,
        PlannerTaskStatus.Cancelled)]
    [InlineData("Cancel", PlannerTaskStatus.InProgress,
        PlannerTaskStatus.Cancelled)]
    public async Task HandleShouldChangeStatusAndSave(
        string action,
        PlannerTaskStatus initialStatus,
        PlannerTaskStatus expectedStatus)
    {
        var task = CreateTask(initialStatus);

        _repository.GetForUpdateAsync(
                task.Id, CancellationToken.None)
            .Returns(task);

        var result = await ExecuteAsync(action, task.Id);

        Assert.True(result);
        Assert.Equal(expectedStatus, task.Status);

        await _unitOfWork.Received(1)
            .SaveChangesAsync(CancellationToken.None);
    }

    [Theory]
    [InlineData("Start")]
    [InlineData("Complete")]
    [InlineData("Cancel")]
    public async Task HandleShouldReturnFalseForMissingTask(
        string action)
    {
        var id = Guid.NewGuid();

        _repository.GetForUpdateAsync(
                id, CancellationToken.None)
            .Returns((PlannerTask?)null);

        var result = await ExecuteAsync(action, id);

        Assert.False(result);

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("Start", PlannerTaskStatus.InProgress)]
    [InlineData("Start", PlannerTaskStatus.Completed)]
    [InlineData("Start", PlannerTaskStatus.Cancelled)]
    [InlineData("Complete", PlannerTaskStatus.Pending)]
    [InlineData("Complete", PlannerTaskStatus.Completed)]
    [InlineData("Complete", PlannerTaskStatus.Cancelled)]
    [InlineData("Cancel", PlannerTaskStatus.Completed)]
    [InlineData("Cancel", PlannerTaskStatus.Cancelled)]
    public async Task HandleShouldRejectInvalidTransition(
        string action,
        PlannerTaskStatus initialStatus)
    {
        var task = CreateTask(initialStatus);

        _repository.GetForUpdateAsync(
                task.Id, CancellationToken.None)
            .Returns(task);

        await Assert.ThrowsAsync<PlannerTaskStateException>(
            () => ExecuteAsync(action, task.Id));

        Assert.Equal(initialStatus, task.Status);

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private Task<bool> ExecuteAsync(string action, Guid id)
    {
        return action switch
        {
            "Start" => new StartTaskCommandHandler(
                _repository, _unitOfWork)
                .HandleAsync(new StartTaskCommand(id)),

            "Complete" => new CompleteTaskCommandHandler(
                _repository, _unitOfWork)
                .HandleAsync(new CompleteTaskCommand(id)),

            "Cancel" => new CancelTaskCommandHandler(
                _repository, _unitOfWork)
                .HandleAsync(new CancelTaskCommand(id)),

            _ => throw new ArgumentOutOfRangeException(
                nameof(action))
        };
    }

    private static PlannerTask CreateTask(
        PlannerTaskStatus status)
    {
        var task = PlannerTask.Create("Test task");

        switch (status)
        {
            case PlannerTaskStatus.Pending:
                break;

            case PlannerTaskStatus.InProgress:
                task.Start();
                break;

            case PlannerTaskStatus.Completed:
                task.Start();
                task.Complete();
                break;

            case PlannerTaskStatus.Cancelled:
                task.Cancel();
                break;

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(status));
        }

        return task;
    }
}