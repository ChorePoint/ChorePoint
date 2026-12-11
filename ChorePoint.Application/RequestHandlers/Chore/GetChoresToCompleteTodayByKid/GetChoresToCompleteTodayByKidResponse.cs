using ChorePoint.Domain.Entities;
using ChorePoint.Domain.Enums;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoresToCompleteTodayByKid;

public record GetChoresToCompleteTodayByKidResponse(
    int ChoreId,
    string Name,
    string Icon,
    string? Description,
    int Points,
    ChoreDifficulty Difficulty,
    ChoreFrequency Frequency,
    DateTime? LastCompletedAt,
    int CompletionCount,
    Category? Category,
    DayOfWeek? DueDay,
    bool IsVisible
);
