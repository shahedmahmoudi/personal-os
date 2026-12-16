using System.Net;
using PersonalOS.IntegrationTests.Infrastructure;
using Xunit;

namespace PersonalOS.IntegrationTests.Planner.Api;

public sealed class PlannerApiSmokeTests(
    ApiIntegrationTestFixture fixture)
    : IClassFixture<ApiIntegrationTestFixture>
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    [InlineData("/api/v1/planner/tasks")]
    public async Task EndpointShouldReturnSuccess(string path)
    {
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}