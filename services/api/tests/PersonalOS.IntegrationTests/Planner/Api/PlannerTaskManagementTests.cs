using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PersonalOS.IntegrationTests.Infrastructure;
using Xunit;

namespace PersonalOS.IntegrationTests.Planner.Api;

public sealed class PlannerTaskManagementTests(
    ApiIntegrationTestFixture fixture)
    : IClassFixture<ApiIntegrationTestFixture>
{
    private const string BaseUrl = "/api/v1/planner/tasks";

    [Fact]
    public async Task CreateShouldReturnCreatedTask()
    {
        using var client = fixture.CreateClient();

        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new
            {
                title = "Learn SwiftUI",
                description = "Build the first screen",
                priority = "high",
                dueDate = "2026-12-20"
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var task = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.NotEqual(
            Guid.Empty,
            task.GetProperty("id").GetGuid());

        Assert.Equal(
            "Learn SwiftUI",
            task.GetProperty("title").GetString());

        Assert.Equal(
            "pending",
            task.GetProperty("status").GetString());

        Assert.Equal(
            "high",
            task.GetProperty("priority").GetString());

        Assert.Equal(
            "2026-12-20",
            task.GetProperty("dueDate").GetString());

        using var locationResponse =
            await client.GetAsync(response.Headers.Location);

        Assert.Equal(
            HttpStatusCode.OK,
            locationResponse.StatusCode);
    }

    [Fact]
    public async Task GetShouldReturnExistingTask()
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client);

        using var response =
            await client.GetAsync($"{BaseUrl}/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var task = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(id, task.GetProperty("id").GetGuid());

        Assert.Equal(
            "Integration test task",
            task.GetProperty("title").GetString());
    }

    [Fact]
    public async Task GetAllShouldReturnTasks()
    {
        using var client = fixture.CreateClient();

        await CreateTaskAsync(client);

        using var response =
            await client.GetAsync($"{BaseUrl}?page=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tasks = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(JsonValueKind.Array, tasks.ValueKind);
        Assert.Equal(1, tasks.GetArrayLength());
    }

    [Fact]
    public async Task UpdateShouldPersistChanges()
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client);

        using var response = await client.PutAsJsonAsync(
            $"{BaseUrl}/{id}",
            new
            {
                title = "Updated task",
                description = "Updated description",
                priority = "urgent",
                dueDate = "2026-12-25"
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        using var getResponse =
            await client.GetAsync($"{BaseUrl}/{id}");

        Assert.Equal(
            HttpStatusCode.OK,
            getResponse.StatusCode);

        var task = await getResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            "Updated task",
            task.GetProperty("title").GetString());

        Assert.Equal(
            "Updated description",
            task.GetProperty("description").GetString());

        Assert.Equal(
            "urgent",
            task.GetProperty("priority").GetString());

        Assert.Equal(
            "2026-12-25",
            task.GetProperty("dueDate").GetString());

        Assert.Equal(
            JsonValueKind.String,
            task.GetProperty("updatedAt").ValueKind);
    }

    [Fact]
    public async Task GetShouldReturnNotFoundForMissingTask()
    {
        using var client = fixture.CreateClient();

        using var response =
            await client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateShouldReturnNotFoundForMissingTask()
    {
        using var client = fixture.CreateClient();

        using var response = await client.PutAsJsonAsync(
            $"{BaseUrl}/{Guid.NewGuid()}",
            new
            {
                title = "Missing task",
                priority = "normal"
            });

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    private static async Task<Guid> CreateTaskAsync(
        HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new
            {
                title = "Integration test task",
                priority = "normal"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var task = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        return task.GetProperty("id").GetGuid();
    }
}