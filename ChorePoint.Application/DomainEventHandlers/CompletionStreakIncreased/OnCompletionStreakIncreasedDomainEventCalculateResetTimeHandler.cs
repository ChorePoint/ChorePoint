using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.DomainEventModels;
using ChorePoint.Domain.Entities;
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
        catch (ArgumentNullException)
        {
            throw new NotFoundException($"ParentId for Kid with ID [{kidChore.KidId}] does not exist");
        }

        var ianaTimeZone = await context.ParentSettings
            .Where(ps => ps.ParentId.Equals(parentId))
            .Select(ps => ps.IanaTimeZone)
            .SingleOrDefaultAsync(cancellationToken)
        ?? ParentSettings.DefaultTimeZone;

        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(ianaTimeZone);
        var currentTimeInTimeZone = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZoneInfo);
        var midnightTomorrowInTimeZone = new DateTimeOffset(currentTimeInTimeZone.Year, currentTimeInTimeZone.Month,
            currentTimeInTimeZone.Day + 1, 0, 0, 0, 0, currentTimeInTimeZone.Offset);

        kidChore.UpdateCompletionStreakResetsAt(midnightTomorrowInTimeZone);
    }
}
