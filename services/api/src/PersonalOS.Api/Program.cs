using PersonalOS.Api.Configuration;
using Scalar.AspNetCore;
using PersonalOS.Planner.Infrastructure;
using PersonalOS.Planner.Presentation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services
    .AddHealthChecks()
    .AddPlannerHealthChecks();

builder.Services
    .AddOptions<ApiOptions>()
    .BindConfiguration(ApiOptions.SectionName)
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Name),
        "API name is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Version),
        "API version is required.")
    .ValidateOnStart();

var plannerConnectionString = builder.Configuration
    .GetConnectionString("Planner")
    ?? throw new InvalidOperationException(
        "Planner connection string is missing.");

builder.Services
    .AddPlannerModule()
    .AddPlannerInfrastructure(plannerConnectionString);

builder.Services.AddProblemDetails();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(
                JsonNamingPolicy.CamelCase,
                allowIntegerValues: false));
    });
    
var app = builder.Build();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
app.Run();

public partial class Program
{
}
