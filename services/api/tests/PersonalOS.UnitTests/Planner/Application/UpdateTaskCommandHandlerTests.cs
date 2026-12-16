using NSubstitute;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.UpdateTask;
using PersonalOS.Planner.Domain.Exceptions;
using PersonalOS.Planner.Domain.Tasks;
using Xunit;

namespace PersonalOS.UnitTests.Planner.Application;

public sealed class UpdateTaskCommandHandlerTests
{
    private readonly IPlannerTaskRepository _repository =
        Substitute.For<IPlannerTaskRepository>();

    private readonly IPlannerUnitOfWork _unitOfWork =
        Substitute.For<IPlannerUnitOfWork>();

    [Fact]
    public async Task HandleShouldUpdateAndSaveTask()
    {
        var task = PlannerTask.Create("Old title");

        _repository.GetForUpdateAsync(
                task.Id, CancellationToken.None)
            .Returns(task);

        var handler = new UpdateTaskCommandHandler(
            _repository, _unitOfWork);

        var command = new UpdateTaskCommand(
            task.Id,
            "New title",
            "New description",
            PlannerTaskPriority.High,
            null);

        var result = await handler.HandleAsync(command);

        Assert.True(result);
        Assert.Equal("New title", task.Title);
        Assert.Equal("New description", task.Description);
        Assert.Equal(PlannerTaskPriority.High, task.Priority);

        await _unitOfWork.Received(1)
            .SaveChangesAsync(CancellationToken.None);
    }

    [Fact]
    public async Task HandleShouldReturnFalseForMissingTask()
    {
        var id = Guid.NewGuid();

        _repository.GetForUpdateAsync(
                id, CancellationToken.None)
            .Returns((PlannerTask?)null);

        var handler = new UpdateTaskCommandHandler(
            _repository, _unitOfWork);

        var result = await handler.HandleAsync(
            new UpdateTaskCommand(
                id, "New title", null,
                PlannerTaskPriority.Normal, null));

        Assert.False(result);

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleShouldRejectClosedTask()
    {
        var task = PlannerTask.Create("Original title");
        task.Cancel();

        _repository.GetForUpdateAsync(
                task.Id, CancellationToken.None)
            .Returns(task);

        var handler = new UpdateTaskCommandHandler(
            _repository, _unitOfWork);

        await Assert.ThrowsAsync<PlannerTaskStateException>(
            () => handler.HandleAsync(
                new UpdateTaskCommand(
                    task.Id, "New title", null,
                    PlannerTaskPriority.Normal, null)));

        Assert.Equal("Original title", task.Title);

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}