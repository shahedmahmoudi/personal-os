using PersonalOS.Planner.Domain.Tasks;
using Xunit;
using PersonalOS.Planner.Domain.Exceptions;

namespace PersonalOS.UnitTests.Planner.Tasks;

public sealed class PlannerTaskTests
{
    [Fact]
    public void CreateShouldInitializeTask()
    {
        var task = PlannerTask.Create("Learn Swift");

        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("Learn Swift", task.Title);
        Assert.Equal(PlannerTaskStatus.Pending, task.Status);
        Assert.Equal(PlannerTaskPriority.Normal, task.Priority);
        Assert.Null(task.CompletedAt);
        Assert.Null(task.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateShouldRejectEmptyTitle(string title)
    {
        Assert.Throws<ArgumentException>(
            () => PlannerTask.Create(title));
    }

    [Fact]
    public void CreateShouldRejectInvalidPriority()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PlannerTask.Create(
                "Learn Swift",
                priority: (PlannerTaskPriority)999));
    }

    [Fact]
    public void StartShouldChangeStatus()
    {
        var task = PlannerTask.Create("Learn Swift");

        task.Start();

        Assert.Equal(
            PlannerTaskStatus.InProgress, task.Status);

        Assert.NotNull(task.UpdatedAt);
    }

    [Fact]
    public void CompleteShouldSetCompletionTime()
    {
        var task = PlannerTask.Create("Learn Swift");

        task.Start();
        task.Complete();

        Assert.Equal(
            PlannerTaskStatus.Completed, task.Status);

        Assert.NotNull(task.CompletedAt);
        Assert.Equal(task.CompletedAt, task.UpdatedAt);
    }

    [Fact]
    public void CompleteShouldRejectPendingTask()
    {
        var task = PlannerTask.Create("Learn Swift");

        Assert.Throws<PlannerTaskStateException>(
            task.Complete);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CancelShouldCancelActiveTask(bool startFirst)
    {
        var task = PlannerTask.Create("Learn Swift");

        if (startFirst)
        {
            task.Start();
        }

        task.Cancel();

        Assert.Equal(
            PlannerTaskStatus.Cancelled, task.Status);

        Assert.NotNull(task.UpdatedAt);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void StartShouldRejectCancelledTask()
    {
        var task = PlannerTask.Create("Learn Swift");

        task.Cancel();

        Assert.Throws<PlannerTaskStateException>(
            task.Start);
    }

    [Fact]
    public void UpdateShouldChangeTaskDetails()
    {
        var task = PlannerTask.Create("Learn Swift");
        var dueDate = new DateOnly(2027, 1, 15);

        task.Update(
            "Learn SwiftUI",
            "Build the first screen",
            PlannerTaskPriority.High,
            dueDate);

        Assert.Equal("Learn SwiftUI", task.Title);
        Assert.Equal(
            "Build the first screen", task.Description);

        Assert.Equal(
            PlannerTaskPriority.High, task.Priority);

        Assert.Equal(dueDate, task.DueDate);
        Assert.NotNull(task.UpdatedAt);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpdateShouldRejectClosedTask(bool complete)
    {
        var task = PlannerTask.Create("Learn Swift");

        if (complete)
        {
            task.Start();
            task.Complete();
        }
        else
        {
            task.Cancel();
        }

        Assert.Throws<PlannerTaskStateException>(
            () => task.Update(
                "New title",
                null,
                PlannerTaskPriority.Normal,
                null));
    }
}