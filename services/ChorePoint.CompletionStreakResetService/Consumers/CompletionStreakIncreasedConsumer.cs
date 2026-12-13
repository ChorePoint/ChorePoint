using ChorePoint.CompletionStreakResetService.HangfireJobs;
using ChorePoint.Contracts.Constants;
using ChorePoint.Contracts.IntegrationEventModels;
using ChorePoint.Contracts.Interfaces;

using Hangfire;

using MassTransit;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.CompletionStreakResetService.Consumers;

public class CompletionStreakIncreasedConsumer(IAppDbContext context, IBackgroundJobClient backgroundJobClient)
    : IConsumer<CompletionStreakIncreasedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CompletionStreakIncreasedIntegrationEvent> integrationEventContext)
    {
        var integrationEvent = integrationEventContext.Message;
        var kidChore = await context.KidChores
            .Where(kc => kc.KidId.Equals(integrationEvent.KidId))
            .Where(kc => kc.ChoreId.Equals(integrationEvent.ChoreId))
            .SingleOrDefaultAsync(integrationEventContext.CancellationToken);

        if (kidChore is null)
        {
            throw new InvalidOperationException($"No KidChore exists with KidId [{integrationEvent.KidId}] and ChoreId [{integrationEvent.ChoreId}]");
        }

        if (kidChore.CompletionStreakResetsAt is null)
        {
            throw new InvalidOperationException($"Completion streak attempted to be reset for KidChore with KidId [{integrationEvent.KidId}] and ChoreId [{integrationEvent.ChoreId}] that has a null CompletionStreakResetsAt");
        }

        var resetOffsetTime = new DateTimeOffset(kidChore.CompletionStreakResetsAt.Value);
        if (kidChore.ResetJobId is null)
        {
            kidChore.ResetJobId = backgroundJobClient.Schedule<ICompletionStreakResetJob>(
                HangfireConstants.CompletionStreakResetServiceHangfireQueueName,
                j => j.StartCompletionStreakResetJob(kidChore.KidId, kidChore.ChoreId, integrationEventContext.CancellationToken),
                resetOffsetTime
            );

            await context.SaveChangesAsync(integrationEventContext.CancellationToken);
        }
        else
        {
            backgroundJobClient.Reschedule(kidChore.ResetJobId, resetOffsetTime);
        }
    }
}
