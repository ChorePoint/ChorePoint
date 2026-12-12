using ChorePoint.Application.Authorisation;
using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;
using ChorePoint.Domain.Services;

using MediatR;

using Microsoft.EntityFrameworkCore;

using ChoreSubmissionE = ChorePoint.Domain.Entities.ChoreSubmission;

namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.CompleteChore;

public class CompleteChoreHandler(IAppDbContext context, IIdentityService identityService) : IRequestHandler<CompleteChoreCommand>
{
    public async Task Handle(CompleteChoreCommand request, CancellationToken cancellationToken)
    {
        var chore = await context.Chores
            .Include(c => c.KidChores)
            .SingleOrDefaultAsync(c => c.ChoreId.Equals(request.ChoreId), cancellationToken);

        if (chore is null)
        {
            throw new NotFoundException($"No chore exists with ID [{request.ChoreId}]");
        }

        var resourceKidIds = chore.KidChores.Select(kc => kc.KidId).ToList();
        var kidId = identityService.GetKidId();
        AuthorisationHelper.EnsureOwnershipOfResourceUsingJunctionEntities(resourceKidIds, kidId);

        var latestSubmission = await context.ChoreSubmissions
            .Where(cs => cs.ChoreId.Equals(request.ChoreId))
            .Where(cs => cs.KidId.Equals(kidId))
            .OrderByDescending(cs => cs.CompletedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var now = DateTime.UtcNow;
        if (latestSubmission is not null && !chore.CanBeCompleted(latestSubmission, now))
        {
            throw new ChoreAlreadyCompletedException($"Chore has already been completed within the frequency of [{chore.Frequency}]");
        }

        var newSubmission = chore.CreateSubmission(kidId, now);
        await context.ChoreSubmissions.AddAsync(newSubmission, cancellationToken);

        var parentId = chore.ParentId;
        var autoApproveChore = await context.ParentSettings
            .Where(ps => ps.ParentId.Equals(parentId))
            .Select(ps => ps.AutoApproveChores)
            .SingleOrDefaultAsync(cancellationToken);

        if (autoApproveChore)
        {
            // Explicitly load reference navigation properties as they are not loaded on a newly created entity
            await context.Entry(newSubmission).Reference(nameof(ChoreSubmissionE.Kid.KidChores)).LoadAsync(cancellationToken);

            var kid = newSubmission.Kid;
            var kidChore = kid.KidChores.Single(kc => kc.KidId.Equals(newSubmission.KidId));
            ChoreSubmissionReviewService.Review("Auto-approved", true, newSubmission, kid, chore, kidChore, now);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
