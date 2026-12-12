using ChorePoint.Domain.DomainEventModels;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;

namespace ChorePoint.Domain.Entities;

public class KidChore : EntityBase
{
    public int KidId { get; set; }
    public int ChoreId { get; set; }

    public DayOfWeek? DueDay { get; set; }
    public bool IsVisible { get; set; }
    public int CompletionStreak { get; set; }
    public DateTime? CompletionStreakResetsAt { get; set; }
    public string? ResetJobId { get; set; }

    public static KidChore Create(int kidId, DayOfWeek? dueDay, bool isVisible)
    {
        return new KidChore
        {
            KidId = kidId,
            DueDay = dueDay,
            IsVisible = isVisible
        };
    }

    public void MakeInvisible()
    {
        IsVisible = false;
    }

    public void IncreaseCompletionStreak()
    {
        CompletionStreak++;

        AddDomainEvent(new CompletionStreakIncreasedDomainEvent(this));
    }

    public void ResetCompletionStreak()
    {
        CompletionStreak = 0;
        CompletionStreakResetsAt = null;
        ResetJobId = null;

        AddDomainEvent(new CompletionStreakBrokenDomainEvent(this));
    }

    public void UpdateCompletionStreakResetsAt(string ianaTimeZone, ChoreFrequency frequency)
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(ianaTimeZone);
        var currentTimeInTimeZone = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZoneInfo);

        var frequencyOffsetTimeInTimeZone = frequency switch
        {
            ChoreFrequency.Daily => currentTimeInTimeZone.AddDays(2),
            ChoreFrequency.Weekly => currentTimeInTimeZone.AddDays(8),
            _ => throw new ArgumentOutOfRangeException(frequency.ToString()),
        };

        var midnightResetTimeInTimeZone = new DateTimeOffset(frequencyOffsetTimeInTimeZone.Year, frequencyOffsetTimeInTimeZone.Month,
            frequencyOffsetTimeInTimeZone.Day, 0, 0, 0, 0, frequencyOffsetTimeInTimeZone.Offset);

        CompletionStreakResetsAt = midnightResetTimeInTimeZone.UtcDateTime;
    }
}
