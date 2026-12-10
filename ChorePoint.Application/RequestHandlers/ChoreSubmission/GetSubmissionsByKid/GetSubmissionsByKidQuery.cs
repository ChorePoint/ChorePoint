using MediatR;

namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.GetSubmissionsByKid;

public record GetSubmissionsByKidQuery(int? KidId, bool Pending) : IRequest<IReadOnlyList<GetSubmissionsByKidResponse>>;
