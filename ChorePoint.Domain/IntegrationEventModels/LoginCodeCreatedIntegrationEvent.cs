namespace ChorePoint.Domain.IntegrationEventModels;

public sealed record LoginCodeCreatedIntegrationEvent(int KidId, string Code);
