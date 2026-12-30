using MediatR;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoreCanBeCompletedById;

public record GetChoreCanBeCompletedByIdQuery(int ChoreId) : IRequest<GetChoreCanBeCompletedByIdResponse>;
