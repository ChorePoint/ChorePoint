using ChorePoint.Contracts.IntegrationEventModels;
using ChorePoint.Domain.DomainEventModels;

using MassTransit;

using MediatR;

namespace ChorePoint.Application.DomainEventHandlers.CompletionStreakBroken;

public class OnCompletionStreakBrokenDomainEventWriteIntegrationEventHandler(IPublishEndpoint publishEndpoint) : INotificationHandler<CompletionStreakBrokenDomainEvent>
{
    public async Task Handle(CompletionStreakBrokenDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var kidChore = domainEvent.KidChore;
        await publishEndpoint.Publish(new CompletionStreakBrokenIntegrationEvent(kidChore.KidId, kidChore.ChoreId, kidChore.CompletionStreak), cancellationToken);
    }
}
