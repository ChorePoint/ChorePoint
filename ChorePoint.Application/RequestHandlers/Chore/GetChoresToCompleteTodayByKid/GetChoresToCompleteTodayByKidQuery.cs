using MediatR;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoresToCompleteTodayByKid;

public record GetChoresToCompleteTodayByKidQuery(int? KidId) : IRequest<IReadOnlyList<GetChoresToCompleteTodayByKidResponse>>;
