using MediatR;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoresByParent;

public record GetChoresByParentQuery(bool? IsActive) : IRequest<IReadOnlyList<GetChoresByParentResponse>>;
