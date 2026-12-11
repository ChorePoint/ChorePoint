using ChorePoint.Contracts.IntegrationEventModels;
using ChorePoint.Domain.DomainEventModels;

using MassTransit;

using MediatR;

namespace ChorePoint.Application.DomainEventHandlers.CompletionStreakIncreased;

public class OnCompletionStreakIncreasedDomainEventWriteIntegrationEventHandler(IPublishEndpoint publishEndpoint) : INotificationHandler<CompletionStreakIncreasedDomainEvent>
{
    public async Task Handle(CompletionStreakIncreasedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var kidChore = domainEvent.KidChore;
        await publishEndpoint.Publish(new CompletionStreakIncreasedIntegrationEvent(kidChore.KidId, kidChore.ChoreId, kidChore.CompletionStreak), cancellationToken);
    }
}
