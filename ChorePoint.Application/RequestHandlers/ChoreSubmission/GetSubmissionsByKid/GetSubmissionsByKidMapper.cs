using Riok.Mapperly.Abstractions;

using ChoreSubmissionE = ChorePoint.Domain.Entities.ChoreSubmission;

namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.GetSubmissionsByKid;

[Mapper]
public partial class GetSubmissionsByKidMapper
{
    public partial IReadOnlyList<GetSubmissionsByKidResponse> ChoreSubmissionToGetSubmissionsByKidResponseList(
        IReadOnlyList<ChoreSubmissionE> choreSubmission);

    private partial GetSubmissionsByKidResponse choreSubmissionToGetSubmissionsByKidResponse(ChoreSubmissionE choreSubmission);
}
