namespace ChorePoint.Contracts.IntegrationEventModels;

public sealed record CompletionStreakBrokenIntegrationEvent(int KidId, int ChoreId, int CompletionStreak);
