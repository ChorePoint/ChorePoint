using ChorePoint.Contracts.IntegrationEventModels;
using ChorePoint.Domain.DomainEventModels;

using MassTransit;

using MediatR;

namespace ChorePoint.Application.DomainEventHandlers.LoginCodeCreated;

public class OnLoginCodeCreatedDomainEventWriteIntegrationEventHandler(IPublishEndpoint publishEndpoint) : INotificationHandler<LoginCodeCreatedDomainEvent>
{
    public async Task Handle(LoginCodeCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var loginCode = domainEvent.LoginCode;
        await publishEndpoint.Publish(new LoginCodeCreatedIntegrationEvent(loginCode.KidId, loginCode.Code), cancellationToken);
    }
}
