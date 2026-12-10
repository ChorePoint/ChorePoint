using ChorePoint.Application.Extensions;
using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

using ChoreE = ChorePoint.Domain.Entities.Chore;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoresToCompleteTodayByKid;

public class GetChoresToCompleteTodayByKidHandler(IAppDbContext context, IKidContextService kidContextService)
    : IRequestHandler<GetChoresToCompleteTodayByKidQuery, IReadOnlyList<GetChoresToCompleteTodayByKidResponse>>
{
    public async Task<IReadOnlyList<GetChoresToCompleteTodayByKidResponse>> Handle(GetChoresToCompleteTodayByKidQuery request, CancellationToken cancellationToken)
    {
        var kidId = request.KidId ?? kidContextService.GetKidId();

        var now = DateTime.UtcNow;
        var chores = await context.Chores
            .Include(c => c.Category)
            .Include(c => c.KidChores.Where(kc => kc.KidId.Equals(kidId)))
            .Where(c => c.KidChores
                .Any(kc => kc.KidId.Equals(kidId) &&
                           kc.ChoreId.Equals(c.ChoreId) &&
                           ((c.Frequency == ChoreFrequency.Daily || c.Frequency == ChoreFrequency.Bonus) ||
                            c.Frequency == ChoreFrequency.Weekly &&
                            kc.DueDay == now.DayOfWeek)))
            .ToListAsync(cancellationToken);

        var choreSubmissions = await context.ChoreSubmissions
            .Where(cs => cs.KidId.Equals(kidId))
            .OrderByDescending(cs => cs.CreatedAt)
            .ToListAsync(cancellationToken);

        List<ChoreE> canBeCompletedChores = [];
        foreach (var chore in chores)
        {
            var submission = choreSubmissions.SingleOrDefault(cs => cs.ChoreId.Equals(chore.ChoreId));
            if (submission is null || chore.CanBeCompleted(submission, now))
            {
                canBeCompletedChores.Add(chore);
            }
        }

        if (canBeCompletedChores.Empty())
        {
            throw new NotFoundException($"No chores to complete today for kid with ID [{kidId}]");
        }

        GetChoresToCompleteTodayByKidMapper mapper = new();
        return mapper.ChoresToGetChoresByKidResponseList(canBeCompletedChores);
    }
}
