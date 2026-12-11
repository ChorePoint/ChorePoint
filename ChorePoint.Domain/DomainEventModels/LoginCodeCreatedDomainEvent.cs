using ChorePoint.Domain.Entities;

using MediatR;

namespace ChorePoint.Domain.DomainEventModels;

public sealed record LoginCodeCreatedDomainEvent(LoginCode LoginCode) : INotification;
