using ChorePoint.Domain.Enums;

using ChoreE = ChorePoint.Domain.Entities.Chore;

<<<<<<<< HEAD:ChorePoint.Application/RequestHandlers/ChoreSubmission/GetLatestSubmissionByKid/GetLatestSubmissionByKidResponse.cs
namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.GetSubmissionsByKid
{
    |||||||| ebf6585:GetLatestSubmissionByKid.ChorePoint.Application/Handlers/ChoreSubmission/GetLatestSubmissionByKid/GetLatestSubmissionByKidResponse.cs
}

namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.GetLatestSubmissionByKid.ChorePoint.Application.Handlers.ChoreSubmission.GetLatestSubmissionByKid;
========
namespace ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;
>>>>>>>> origin:ChorePoint.Application/Handlers/ChoreSubmission/GetSubmissionsByKid/GetSubmissionsByKidResponse.cs

public record GetSubmissionsByKidResponse(
    int ChoreSubmissionId,
    string? ReviewNotes,
    ChoreApprovalStatus ApprovalStatus,
    DateTime? ReviewedAt,
    DateTime CompletedAt,
    ChoreE Chore
);
