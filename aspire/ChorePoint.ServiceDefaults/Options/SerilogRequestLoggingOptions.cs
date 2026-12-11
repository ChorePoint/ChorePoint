namespace ChorePoint.ServiceDefaults.Options;

public class SerilogRequestLoggingOptions
{
    public const string ConfigurationSectionName = "SerilogRequestLogging";

    public bool EnableSerilogRequestLoggingMiddleware { get; init; }
    public bool IncludeQueryInRequestPath { get; init; }
}
