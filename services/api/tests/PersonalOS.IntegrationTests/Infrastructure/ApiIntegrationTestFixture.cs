using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalOS.Planner.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace PersonalOS.IntegrationTests.Infrastructure;

public sealed class ApiIntegrationTestFixture : IAsyncLifetime, IAsyncDisposable
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:18")
            .WithDatabase("personal_os_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .Build();

    private PersonalOSApiFactory? _factory;

    public HttpClient CreateClient()
    {
        return (_factory ?? throw new InvalidOperationException(
            "The test fixture is not initialized."))
            .CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        _factory = new PersonalOSApiFactory(
            _container.GetConnectionString());

        await using var scope =
            _factory.Services.CreateAsyncScope();

        var context = scope.ServiceProvider
            .GetRequiredService<PlannerDbContext>();

        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await _container.DisposeAsync();
    }
    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        await DisposeAsync();
    }
}