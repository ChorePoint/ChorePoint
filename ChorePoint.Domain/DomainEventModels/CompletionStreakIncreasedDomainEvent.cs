using ChorePoint.Domain.Entities;

using MediatR;

namespace ChorePoint.Domain.DomainEventModels;

public sealed record CompletionStreakIncreasedDomainEvent(KidChore KidChore) : INotification;
