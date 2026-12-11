namespace ChorePoint.Infrastructure.Options;

public class DatabaseOptions
{
    public const string ConfigurationSectionName = "Database";

    public bool EnableSensitiveLogging { get; init; }
    public bool SeedTestData { get; init; }
}
