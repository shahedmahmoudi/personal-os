using NSubstitute;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.GetTask;
using PersonalOS.Planner.Application.Tasks.Models;
using PersonalOS.Planner.Domain.Tasks;
using Xunit;

namespace PersonalOS.UnitTests.Planner.Application;

public sealed class GetTaskQueryHandlerTests
{
    private readonly IPlannerTaskRepository _repository =
        Substitute.For<IPlannerTaskRepository>();

    [Fact]
    public async Task HandleShouldReturnExistingTask()
    {
        var id = Guid.NewGuid();

        var expected = new PlannerTaskDto(
            id,
            "Learn SwiftUI",
            null,
            PlannerTaskStatus.Pending,
            PlannerTaskPriority.Normal,
            null,
            DateTimeOffset.UtcNow,
            null,
            null);

        _repository.GetByIdAsync(id, CancellationToken.None)
            .Returns(expected);

        var handler = new GetTaskQueryHandler(_repository);

        var result = await handler.HandleAsync(
            new GetTaskQuery(id));

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task HandleShouldReturnNullForMissingTask()
    {
        var id = Guid.NewGuid();

        _repository.GetByIdAsync(id, CancellationToken.None)
            .Returns((PlannerTaskDto?)null);

        var handler = new GetTaskQueryHandler(_repository);

        var result = await handler.HandleAsync(
            new GetTaskQuery(id));

        Assert.Null(result);
    }
}