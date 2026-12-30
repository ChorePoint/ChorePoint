using MediatR;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCompletionEligibilityById;

public record GetChoreCompletionEligibilityByIdQuery(int ChoreId) : IRequest<GetChoreCompletionEligibilityByIdResponse>;
