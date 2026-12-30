using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCanBeCompletedById;

public class GetChoreCanBeCompletedByIdHandler(IAppDbContext context, IIdentityService identityService)
    : IRequestHandler<GetChoreCanBeCompletedByIdQuery, GetChoreCanBeCompletedByIdResponse>
{
    public async Task<GetChoreCanBeCompletedByIdResponse> Handle(GetChoreCanBeCompletedByIdQuery request,
        CancellationToken cancellationToken)
    {
        var chore = await context.Chores
            .Include(c => c.KidChores)
            .SingleOrDefaultAsync(c => c.ChoreId.Equals(request.ChoreId), cancellationToken);

        if (chore is null)
        {
            throw new NotFoundException($"No chore exists with ID [{request.ChoreId}]");
        }

        var kidId = identityService.GetKidId();

        var choreSubmissions = await context.ChoreSubmissions
            .Where(cs => cs.KidId.Equals(kidId))
            .OrderByDescending(cs => cs.CreatedAt)
            .ToListAsync(cancellationToken);

        var submission = choreSubmissions.SingleOrDefault(cs => cs.ChoreId.Equals(chore.ChoreId));

        return new GetChoreCanBeCompletedByIdResponse(
            submission is null || chore.CanBeCompleted(submission, DateTime.Now)
        );
    }
}
