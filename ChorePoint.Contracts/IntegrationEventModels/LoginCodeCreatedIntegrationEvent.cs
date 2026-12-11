namespace ChorePoint.Contracts.IntegrationEventModels;

public sealed record LoginCodeCreatedIntegrationEvent(int KidId, string Code);
