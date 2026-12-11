namespace ChorePoint.Application;

public class ApiOptions
{
    public const string ConfigurationSectionName = "Api";

    public int KidLoginCodeTimeout { get; init; }
    public bool EnableRequestHandlerPerformanceLogging { get; init; }
}
