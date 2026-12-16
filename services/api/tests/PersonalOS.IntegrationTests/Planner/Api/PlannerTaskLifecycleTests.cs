using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PersonalOS.IntegrationTests.Infrastructure;
using Xunit;

namespace PersonalOS.IntegrationTests.Planner.Api;

public sealed class PlannerTaskLifecycleTests(
    ApiIntegrationTestFixture fixture)
    : IClassFixture<ApiIntegrationTestFixture>
{
    private const string BaseUrl = "/api/v1/planner/tasks";

    [Theory]
    [InlineData("pending", "start", "inProgress")]
    [InlineData("inProgress", "complete", "completed")]
    [InlineData("pending", "cancel", "cancelled")]
    [InlineData("inProgress", "cancel", "cancelled")]
    public async Task ValidTransitionShouldPersistNewStatus(
        string initialStatus,
        string action,
        string expectedStatus)
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client, initialStatus);

        using var response = await client.PostAsync(
            $"{BaseUrl}/{id}/{action}", null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var task = await GetTaskAsync(client, id);

        Assert.Equal(
            expectedStatus,
            task.GetProperty("status").GetString());

        Assert.Equal(
            JsonValueKind.String,
            task.GetProperty("updatedAt").ValueKind);

        if (expectedStatus == "completed")
        {
            Assert.Equal(
                JsonValueKind.String,
                task.GetProperty("completedAt").ValueKind);

            Assert.Equal(
                task.GetProperty("updatedAt").GetDateTimeOffset(),
                task.GetProperty("completedAt").GetDateTimeOffset());
        }
        else
        {
            Assert.Equal(
                JsonValueKind.Null,
                task.GetProperty("completedAt").ValueKind);
        }
    }

    [Theory]
    [InlineData("pending", "complete")]
    [InlineData("inProgress", "start")]
    [InlineData("completed", "start")]
    [InlineData("completed", "complete")]
    [InlineData("completed", "cancel")]
    [InlineData("cancelled", "start")]
    [InlineData("cancelled", "complete")]
    [InlineData("cancelled", "cancel")]
    public async Task InvalidTransitionShouldReturnConflict(
        string initialStatus,
        string action)
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client, initialStatus);

        var before = await GetTaskAsync(client, id);

        using var response = await client.PostAsync(
            $"{BaseUrl}/{id}/{action}", null);

        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            409,
            problem.GetProperty("status").GetInt32());

        Assert.Equal(
            "Invalid task state",
            problem.GetProperty("title").GetString());

        var after = await GetTaskAsync(client, id);

        Assert.Equal(
            initialStatus,
            after.GetProperty("status").GetString());

        Assert.Equal(
            before.GetProperty("updatedAt").GetRawText(),
            after.GetProperty("updatedAt").GetRawText());

        Assert.Equal(
            before.GetProperty("completedAt").GetRawText(),
            after.GetProperty("completedAt").GetRawText());
    }

    [Theory]
    [InlineData("start")]
    [InlineData("complete")]
    [InlineData("cancel")]
    public async Task MissingTaskShouldReturnNotFound(
        string action)
    {
        using var client = fixture.CreateClient();

        using var response = await client.PostAsync(
            $"{BaseUrl}/{Guid.NewGuid()}/{action}", null);

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    private static async Task<Guid> CreateTaskAsync(
        HttpClient client,
        string initialStatus)
    {
        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new
            {
                title = "Lifecycle integration test",
                priority = "normal"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var task = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        var id = task.GetProperty("id").GetGuid();

        switch (initialStatus)
        {
            case "pending":
                break;

            case "inProgress":
                await ExecuteActionAsync(client, id, "start");
                break;

            case "completed":
                await ExecuteActionAsync(client, id, "start");
                await ExecuteActionAsync(client, id, "complete");
                break;

            case "cancelled":
                await ExecuteActionAsync(client, id, "cancel");
                break;

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(initialStatus));
        }

        return id;
    }

    private static async Task ExecuteActionAsync(
        HttpClient client,
        Guid id,
        string action)
    {
        using var response = await client.PostAsync(
            $"{BaseUrl}/{id}/{action}", null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    private static async Task<JsonElement> GetTaskAsync(
        HttpClient client,
        Guid id)
    {
        using var response =
            await client.GetAsync($"{BaseUrl}/{id}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        return await response.Content
            .ReadFromJsonAsync<JsonElement>();
    }
}