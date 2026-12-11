using ChorePoint.Application.Authorisation;
using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

namespace ChorePoint.Application.RequestHandlers.Chore.DeleteChore;

public class DeleteChoreHandler(IAppDbContext context, IIdentityService identityService) : IRequestHandler<DeleteChoreCommand>
{
    public async Task Handle(DeleteChoreCommand request, CancellationToken cancellationToken)
    {
        var chore = await context.Chores.FindAsync([request.ChoreId], cancellationToken);

        if (chore is null)
        {
            throw new NotFoundException($"No chore exists with ID [{request.ChoreId}]");
        }

        var parentId = identityService.GetParentId();
        AuthorisationHelper.EnsureOwnershipOfResource(chore.ParentId, parentId);

        context.Chores.Remove(chore);
        await context.SaveChangesAsync(cancellationToken);
    }
}
