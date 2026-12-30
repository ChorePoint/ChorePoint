using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCompletionEligibilityById;

public class GetChoreCompletionEligibilityByIdHandler(IAppDbContext context, IIdentityService identityService)
    : IRequestHandler<GetChoreCompletionEligibilityByIdQuery, GetChoreCompletionEligibilityByIdResponse>
{
    public async Task<GetChoreCompletionEligibilityByIdResponse> Handle(GetChoreCompletionEligibilityByIdQuery request,
        CancellationToken cancellationToken)
    {
        var chore = await context.Chores
            .FindAsync([request.ChoreId], cancellationToken);

        if (chore is null)
        {
            throw new NotFoundException($"No chore exists with ID [{request.ChoreId}]");
        }

        var kidId = identityService.GetKidId();
        var latestSubmission = await context.ChoreSubmissions
            .Where(cs => cs.ChoreId.Equals(request.ChoreId))
            .Where(cs => cs.KidId.Equals(kidId))
            .OrderByDescending(cs => cs.CompletedAt)
            .FirstOrDefaultAsync(cancellationToken);

        return new GetChoreCompletionEligibilityByIdResponse(
            latestSubmission is null || chore.CanBeCompleted(latestSubmission, DateTime.UtcNow)
        );
    }
}
