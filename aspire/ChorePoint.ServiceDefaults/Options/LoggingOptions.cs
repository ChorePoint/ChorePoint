namespace ChorePoint.ServiceDefaults.Options;

public class LoggingOptions
{
    public const string ConfigurationSectionName = "Logging";

    public string GlobalMinimumLevel { get; init; } = string.Empty;
    public string MicrosoftMinimumLevelOverride { get; init; } = string.Empty;
    public string AspNetCoreMinimumLevelOverride { get; init; } = string.Empty;
}
