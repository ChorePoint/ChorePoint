using ChorePoint.Domain.IntegrationEventModels;

using MassTransit;

namespace ChorePoint.CompletionStreakBreakerService.Consumers;

public class CompletionStreakIncreasedConsumer(ILogger<CompletionStreakIncreasedConsumer> logger) : IConsumer<CompletionStreakIncreasedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CompletionStreakIncreasedIntegrationEvent> integrationEventContext)
    {
        logger.LogInformation("WOOOOO!!! {Event}", integrationEventContext.Message);
    }
}
