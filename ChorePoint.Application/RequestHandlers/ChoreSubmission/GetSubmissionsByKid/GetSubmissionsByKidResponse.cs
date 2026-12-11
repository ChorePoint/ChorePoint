using ChorePoint.Domain.Enums;

using ChoreE = ChorePoint.Domain.Entities.Chore;

namespace ChorePoint.Application.RequestHandlers.ChoreSubmission.GetSubmissionsByKid;

public record GetSubmissionsByKidResponse(
    int ChoreSubmissionId,
    string? ReviewNotes,
    ChoreApprovalStatus ApprovalStatus,
    DateTime? ReviewedAt,
    DateTime CompletedAt,
    ChoreE Chore
);
