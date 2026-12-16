using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using PersonalOS.IntegrationTests.Infrastructure;
using Xunit;

namespace PersonalOS.IntegrationTests.Planner.Api;

public sealed class PlannerTaskValidationTests(
    ApiIntegrationTestFixture fixture)
    : IClassFixture<ApiIntegrationTestFixture>
{
    private const string BaseUrl = "/api/v1/planner/tasks";

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateShouldRejectInvalidTitle(
        string title)
    {
        using var client = fixture.CreateClient();

        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new { title, priority = "normal" });

        await AssertValidationProblemAsync(response);
    }

    [Theory]
    [InlineData(201, 0)]
    [InlineData(10, 4001)]
    public async Task CreateShouldRejectInvalidFieldLength(
        int titleLength,
        int descriptionLength)
    {
        using var client = fixture.CreateClient();

        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new
            {
                title = new string('a', titleLength),
                description = new string('b', descriptionLength),
                priority = "normal"
            });

        await AssertValidationProblemAsync(response);
    }

    [Theory]
    [InlineData("""{"priority":"normal"}""")]
    [InlineData("""{"title":"Test","priority":"unknown"}""")]
    [InlineData("""{"title":"Test","priority":2}""")]
    [InlineData("""{"title":"Test","dueDate":"invalid"}""")]
    [InlineData("""{"title":""")]
    public async Task CreateShouldRejectInvalidJson(
        string json)
    {
        using var client = fixture.CreateClient();

        using var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        using var response =
            await client.PostAsync(BaseUrl, content);

        await AssertValidationProblemAsync(response);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public async Task GetAllShouldRejectInvalidPagination(
        int page,
        int pageSize)
    {
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync(
            $"{BaseUrl}?page={page}&pageSize={pageSize}");

        await AssertValidationProblemAsync(response);
    }

    [Fact]
    public async Task UpdateShouldRejectInvalidTitle()
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client);

        using var response = await client.PutAsJsonAsync(
            $"{BaseUrl}/{id}",
            new
            {
                title = "",
                priority = "normal"
            });

        await AssertValidationProblemAsync(response);

        var task = await GetTaskAsync(client, id);

        Assert.Equal(
            "Validation test task",
            task.GetProperty("title").GetString());

        Assert.Equal(
            JsonValueKind.Null,
            task.GetProperty("updatedAt").ValueKind);
    }

    [Theory]
    [InlineData("completed")]
    [InlineData("cancelled")]
    public async Task UpdateShouldRejectClosedTask(
        string status)
    {
        using var client = fixture.CreateClient();

        var id = await CreateTaskAsync(client);

        if (status == "completed")
        {
            await ExecuteActionAsync(client, id, "start");
            await ExecuteActionAsync(client, id, "complete");
        }
        else
        {
            await ExecuteActionAsync(client, id, "cancel");
        }

        var before = await GetTaskAsync(client, id);

        using var response = await client.PutAsJsonAsync(
            $"{BaseUrl}/{id}",
            new
            {
                title = "Modified task",
                priority = "urgent"
            });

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
            before.GetProperty("title").GetString(),
            after.GetProperty("title").GetString());

        Assert.Equal(
            before.GetProperty("priority").GetString(),
            after.GetProperty("priority").GetString());

        Assert.Equal(
            status,
            after.GetProperty("status").GetString());

        Assert.Equal(
            before.GetProperty("updatedAt").GetRawText(),
            after.GetProperty("updatedAt").GetRawText());
    }

    private static async Task AssertValidationProblemAsync(
        HttpResponseMessage response)
    {
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            400,
            problem.GetProperty("status").GetInt32());

        var errors = problem.GetProperty("errors");

        Assert.Equal(JsonValueKind.Object, errors.ValueKind);
        Assert.NotEmpty(errors.EnumerateObject());
    }

    private static async Task<Guid> CreateTaskAsync(
        HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(
            BaseUrl,
            new
            {
                title = "Validation test task",
                priority = "normal"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var task = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        return task.GetProperty("id").GetGuid();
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