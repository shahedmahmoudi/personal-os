using NSubstitute;
using PersonalOS.Planner.Application.Abstractions.Persistence;
using PersonalOS.Planner.Application.Tasks.GetTasks;
using PersonalOS.Planner.Application.Tasks.Models;
using Xunit;

namespace PersonalOS.UnitTests.Planner.Application;

public sealed class GetTasksQueryHandlerTests
{
    private readonly IPlannerTaskRepository _repository =
        Substitute.For<IPlannerTaskRepository>();

    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(2, 20, 20)]
    [InlineData(3, 10, 20)]
    [InlineData(1, 100, 0)]
    public async Task HandleShouldApplyPagination(
        int page,
        int pageSize,
        int expectedSkip)
    {
        _repository.GetAllAsync(
                expectedSkip,
                pageSize,
                CancellationToken.None)
            .Returns(Array.Empty<PlannerTaskDto>());

        var handler = new GetTasksQueryHandler(_repository);

        var result = await handler.HandleAsync(
            new GetTasksQuery(page, pageSize));

        Assert.Empty(result);

        await _repository.Received(1).GetAllAsync(
            expectedSkip,
            pageSize,
            CancellationToken.None);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public void HandleShouldRejectInvalidPagination(
        int page,
        int pageSize)
    {
        var handler = new GetTasksQueryHandler(_repository);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = handler.HandleAsync(
                new GetTasksQuery(page, pageSize));
        });
    }
}