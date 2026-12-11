using ChorePoint.Application.Authorisation;
using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.Entities;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.RequestHandlers.Chore.UpdateChore;

public class UpdateChoreHandler(IAppDbContext context, IParentContextService parentContextService) : IRequestHandler<UpdateChoreCommand>
{
    public async Task Handle(UpdateChoreCommand request, CancellationToken cancellationToken)
    {
        var chore = await context.Chores
            .Include(c => c.KidChores)
            .SingleOrDefaultAsync(c => c.ChoreId.Equals(request.ChoreId), cancellationToken);

        if (chore is null)
        {
            throw new NotFoundException($"No chore exists with ID [{request.ChoreId}]");
        }

        var parentId = parentContextService.GetParentId();
        AuthorisationHelper.EnsureOwnershipOfResource(chore.ParentId, parentId);

        chore.Update(
            request.CategoryId,
            request.Name,
            request.Icon,
            request.Description,
            request.Points,
            request.Difficulty,
            request.Frequency
        );

        chore.KidChores.Clear();
        foreach (var assignedKid in request.AssignedKids)
        {
            var kidChore = KidChore.Create(assignedKid.KidId, assignedKid.DueDay, assignedKid.IsVisible);
            chore.KidChores.Add(kidChore);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
