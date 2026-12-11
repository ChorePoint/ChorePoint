using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;

namespace ChorePoint.Domain.Entities;

public class Chore : EntityBase
{
    public int ChoreId { get; set; }
    public int ParentId { get; set; }
    public int? CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Points { get; set; }
    public ChoreDifficulty Difficulty { get; set; }
    public ChoreFrequency Frequency { get; set; }
    public DateTime? LastCompletedAt { get; set; }
    public int CompletionCount { get; set; }

    public Parent Parent { get; set; } = null!;
    public Category? Category { get; set; }
    public ICollection<Kid> Kids { get; set; } = new List<Kid>();
    public ICollection<KidChore> KidChores { get; set; } = new List<KidChore>();

    public static Chore Create(
        int parentId,
        int? categoryId,
        string name,
        string icon,
        string? description,
        int points,
        ChoreDifficulty difficulty,
        ChoreFrequency frequency
    )
    {
        return new Chore
        {
            ParentId = parentId,
            CategoryId = categoryId,
            Name = name,
            Icon = icon,
            Description = description,
            Points = points,
            Difficulty = difficulty,
            Frequency = frequency,
            CompletionCount = 0
        };
    }

    public void Update(
        int? categoryId,
        string name,
        string icon,
        string? description,
        int points,
        ChoreDifficulty difficulty,
        ChoreFrequency frequency
    )
    {
        CategoryId = categoryId;
        Name = name;
        Icon = icon;
        Description = description;
        Points = points;
        Difficulty = difficulty;
        Frequency = frequency;
    }

    public ChoreSubmission CreateSubmission(int kidId, DateTime now)
    {
        return new ChoreSubmission
        {
            ChoreId = ChoreId,
            ParentId = ParentId,
            KidId = kidId,
            ApprovalStatus = ChoreApprovalStatus.Pending,
            CompletedAt = now
        };
    }

    public bool CanBeCompleted(ChoreSubmission latestSubmission, DateTime now)
    {
        return Frequency switch
        {
            ChoreFrequency.Daily => latestSubmission.CompletedAt.Date != now.Date,
            ChoreFrequency.Weekly => latestSubmission.CompletedAt.AddDays(7) <= now,
            ChoreFrequency.Bonus => true,
            _ => throw new DomainException($"Unexpected chore frequency [{Frequency}] used to calculate if chore can be completed"),
        };
    }
}
