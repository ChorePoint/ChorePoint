using Riok.Mapperly.Abstractions;

using ChoreSubmissionE = ChorePoint.Domain.Entities.ChoreSubmission;

namespace ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;

[Mapper]
public partial class GetSubmissionsByKidMapper
{
    public partial IReadOnlyList<GetSubmissionsByKidResponse> ChoreSubmissionToGetSubmissionsByKidResponse(
        IReadOnlyList<ChoreSubmissionE> choreSubmission);

    private partial GetSubmissionsByKidResponse choreSubmissionToGetSubmissionsByKidResponse(ChoreSubmissionE choreSubmission);
}
