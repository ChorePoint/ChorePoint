namespace ChorePoint.Contracts.IntegrationEventModels;

public sealed record CompletionStreakIncreasedIntegrationEvent(int KidId, int ChoreId, int CompletionStreak);
