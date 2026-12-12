using Microsoft.EntityFrameworkCore;
using PersonalOS.Planner.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace PersonalOS.IntegrationTests.Planner.Persistence;

public sealed class PlannerDbContextTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:18")
            .WithDatabase("personal_os_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .Build();

    public Task InitializeAsync()
    {
        return _container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    [Fact]
    public async Task DatabaseShouldBeConnectable()
    {
        var options =
            new DbContextOptionsBuilder<PlannerDbContext>()
                .UseNpgsql(_container.GetConnectionString())
                .Options;

        await using var context = new PlannerDbContext(options);

        var canConnect = await context.Database.CanConnectAsync();

        Assert.True(canConnect);
    }
}