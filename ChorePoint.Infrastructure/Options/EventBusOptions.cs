namespace ChorePoint.Infrastructure.Options;

public class EventBusOptions
{
    public const string ConfigurationSectionName = "EventBus";

    public int PublisherQueryDelayInSeconds { get; init; }
    public int ConsumerDuplicateDetectionWindowInSeconds { get; init; }
}
