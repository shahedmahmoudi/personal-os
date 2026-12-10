namespace PersonalOS.Api.Configuration;

public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string Name { get; init; } = "Personal OS API";

    public string Version { get; init; } = "1.0";
}