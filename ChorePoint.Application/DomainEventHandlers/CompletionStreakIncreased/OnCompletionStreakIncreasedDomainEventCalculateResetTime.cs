using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.DomainEventModels;

using MediatR;

namespace ChorePoint.Application.DomainEventHandlers.CompletionStreakIncreased;

public class OnCompletionStreakIncreasedDomainEventCalculateResetTime(IAppDbContext context) : INotificationHandler<CompletionStreakIncreasedDomainEvent>
{
    public async Task Handle(CompletionStreakIncreasedDomainEvent domainEvent, CancellationToken cancellationToken)
    {

    }
}
