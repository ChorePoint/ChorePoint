using MediatR;

namespace ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;

public record GetSubmissionsByKidQuery(int? KidId, bool Pending) : IRequest<IReadOnlyList<GetSubmissionsByKidResponse>>;
