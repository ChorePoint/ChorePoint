using MediatR;

namespace ChorePoint.Application.Handlers.Chore.GetChoresToCompleteTodayByKid;

public record GetChoresToCompleteTodayByKidQuery(int? KidId) : IRequest<IReadOnlyList<GetChoresToCompleteTodayByKidResponse>>;
