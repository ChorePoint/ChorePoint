using ChorePoint.Domain.DomainEventModels;

namespace ChorePoint.Domain.Entities;

public class KidChore : EntityBase
{
    public int KidId { get; set; }
    public int ChoreId { get; set; }

    public DayOfWeek? DueDay { get; set; }
    public bool IsVisible { get; set; }
    public int CompletionStreak { get; set; }
    public DateTime? CompletionStreakResetsAt { get; set; }
    public string? ResetJobId { get; set; } = string.Empty;

    public static KidChore Create(int kidId, DayOfWeek? dueDay, bool isVisible)
    {
        return new KidChore
        {
            KidId = kidId,
            DueDay = dueDay,
            IsVisible = isVisible
        };
    }

    public void IncreaseCompletionStreak()
    {
        CompletionStreak++;

        AddDomainEvent(new CompletionStreakIncreasedDomainEvent(this));
    }

    public void ResetCompletionStreak()
    {
        CompletionStreak = 0;

        AddDomainEvent(new CompletionStreakBrokenDomainEvent(this));
    }

    public void UpdateCompletionStreakResetsAt(DateTimeOffset now)
    {
        CompletionStreakResetsAt = now.UtcDateTime;
    }
}
