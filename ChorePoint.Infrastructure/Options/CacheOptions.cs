namespace ChorePoint.Infrastructure.Options;

public class CacheOptions
{
    public const string ConfigurationSectionName = "Cache";

    public bool EnableCaching { get; init; }
}
