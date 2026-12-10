using ChorePoint.Application.Authorisation;
using ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;
using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;
using ChorePoint.Domain.Extensions;

using MediatR;

using ChoreSubmissionE = ChorePoint.Domain.Entities.ChoreSubmission;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;

public class GetSubmissionsByKidHandler(IAppDbContext context, IKidContextService kidContextService)
    : IRequestHandler<GetSubmissionsByKidQuery, IReadOnlyList<GetSubmissionsByKidResponse>>
{
    public async Task<IReadOnlyList<GetSubmissionsByKidResponse>> Handle(GetSubmissionsByKidQuery request, CancellationToken cancellationToken)
    {
        var kidId = request.KidId ?? kidContextService.GetKidId();

        var submissionsQueryable = context.ChoreSubmissions
            .Include(cs => cs.Chore)
            .Where(cs => cs.KidId.Equals(kidId));

        if (request.Pending)
        {
            submissionsQueryable = submissionsQueryable
                .Where(s => s.ApprovalStatus == ChoreApprovalStatus.Pending);
        }

        var submissions = await submissionsQueryable
            .OrderByDescending(cs => cs.CreatedAt)
            .ToListAsync(cancellationToken);

        if (submissions.Empty())
        {
            throw new NotFoundException($"No submission exists for kid ID [{kidId}]");
        }

        GetSubmissionsByKidMapper mapper = new();
        return mapper.ChoreSubmissionToGetSubmissionsByKidResponseList(submissions);
    }
}
