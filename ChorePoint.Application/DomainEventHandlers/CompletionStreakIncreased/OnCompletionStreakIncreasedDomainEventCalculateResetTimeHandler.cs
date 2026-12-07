using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.DomainEventModels;
using ChorePoint.Domain.Entities;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.DomainEventHandlers.CompletionStreakIncreased;

public class OnCompletionStreakIncreasedDomainEventCalculateResetTimeHandler(IAppDbContext context) : INotificationHandler<CompletionStreakIncreasedDomainEvent>
{
    public async Task Handle(CompletionStreakIncreasedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var kidChore = domainEvent.KidChore;
        int parentId;
        try
        {
            parentId = await context.Kids
                .Where(k => k.KidId.Equals(kidChore.KidId))
                .Select(k => k.ParentId)
                .SingleAsync(cancellationToken);
        }
        catch (InvalidOperationException)
        {
            throw new NotFoundException($"ParentId for Kid with ID [{kidChore.KidId}] does not exist");
        }

        var ianaTimeZone = await context.ParentSettings
            .Where(ps => ps.ParentId.Equals(parentId))
            .Select(ps => ps.IanaTimeZone)
            .SingleOrDefaultAsync(cancellationToken)
        ?? ParentSettings.DefaultTimeZone;

        ChoreFrequency frequency;
        try
        {
            frequency = await context.Chores
                .Where(c => c.ChoreId.Equals(kidChore.ChoreId))
                .Select(c => c.Frequency)
                .SingleAsync(cancellationToken);
        }
        catch (InvalidOperationException)
        {
            throw new NotFoundException($"Frequency for Chore with ID [{kidChore.ChoreId}] does not exist");
        }

        kidChore.UpdateCompletionStreakResetsAt(ianaTimeZone, frequency);
    }
}
