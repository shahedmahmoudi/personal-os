using NSubstitute;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.CreateTask;
using PersonalOS.Planner.Domain.Exceptions;
using PersonalOS.Planner.Domain.Tasks;
using Xunit;

namespace PersonalOS.UnitTests.Planner.Application;

public sealed class CreateTaskCommandHandlerTests
{
    private readonly IPlannerTaskRepository _repository =
        Substitute.For<IPlannerTaskRepository>();

    private readonly IPlannerUnitOfWork _unitOfWork =
        Substitute.For<IPlannerUnitOfWork>();

    [Fact]
    public async Task HandleShouldCreateAndSaveTask()
    {
        // Arrange
        var handler = new CreateTaskCommandHandler(
            _repository, _unitOfWork);

        var command = new CreateTaskCommand(
            "Learn SwiftUI");

        var cancellationToken = CancellationToken.None;

        // Act
        var result = await handler.HandleAsync(
            command, cancellationToken);

        // Assert
        Assert.NotEqual(Guid.Empty, result);

        _repository.Received(1).Add(
            Arg.Is<PlannerTask>(task =>
                task.Id == result &&
                task.Title == command.Title &&
                task.Status == PlannerTaskStatus.Pending));

        await _unitOfWork.Received(1)
            .SaveChangesAsync(cancellationToken);
    }

    [Fact]
    public async Task HandleShouldRejectInvalidTitle()
    {
        // Arrange
        var handler = new CreateTaskCommandHandler(
            _repository, _unitOfWork);

        var command = new CreateTaskCommand(" ");

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        // Assert
        _repository.DidNotReceive()
            .Add(Arg.Any<PlannerTask>());

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}