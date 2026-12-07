using ChorePoint.Application.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChorePoint.Application.HangfireJobs;

public interface ICompletionStreakResetJob
{
    Task StartCompletionStreakResetJob(int kidId, int choreId, CancellationToken cancellationToken);
}

public sealed partial class CompletionStreakResetJob(IAppDbContext context, ILogger<CompletionStreakResetJob> logger) : ICompletionStreakResetJob
{
    public async Task StartCompletionStreakResetJob(int kidId, int choreId, CancellationToken cancellationToken)
    {
        var kidChore = await context.KidChores
            .Where(kc => kc.KidId.Equals(kidId))
            .Where(kc => kc.ChoreId.Equals(choreId))
            .SingleOrDefaultAsync(cancellationToken);

        if (kidChore is null)
        {
            LogKidChoreNotFound(choreId, kidId);
            return;
        }

        kidChore.ResetCompletionStreak();

        await context.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(LogLevel.Information, "No chore with ID [{ChoreId}] found assigned to kid with ID [{KidId}] during completion streak reset job")]
    partial void LogKidChoreNotFound(int choreId, int kidId);
}
