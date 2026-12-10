using ChorePoint.Application.Authorisation;
using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;
using ChorePoint.Domain.Extensions;

using MediatR;

using Microsoft.EntityFrameworkCore;

using ChoreE = ChorePoint.Domain.Entities.Chore;

namespace ChorePoint.Application.Handlers.Chore.GetChoresToCompleteTodayByKid;

public class GetChoresToCompleteTodayByKidHandler(IAppDbContext context, IKidContextService kidContextService)
    : IRequestHandler<GetChoresToCompleteTodayByKidQuery, IReadOnlyList<GetChoresToCompleteTodayByKidResponse>>
{
    public async Task<IReadOnlyList<GetChoresToCompleteTodayByKidResponse>> Handle(GetChoresToCompleteTodayByKidQuery request, CancellationToken cancellationToken)
    {
        var kidId = request.KidId ?? kidContextService.GetKidId();

        var chores = await context.Chores
            .Include(c => c.Category)
            .Include(c => c.KidChores.Where(kc => kc.KidId.Equals(kidId)))
            .Where(c => c.KidChores
                .Any(kc => kc.KidId.Equals(kidId) &&
                           kc.ChoreId.Equals(c.ChoreId) &&
                           ((c.Frequency == ChoreFrequency.Daily || c.Frequency == ChoreFrequency.Bonus) ||
                            c.Frequency == ChoreFrequency.Weekly &&
                            kc.DueDay == DateTime.Now.DayOfWeek)))
            .ToListAsync(cancellationToken);

        var choreSubmissions = await context.ChoreSubmissions
            .Where(cs => cs.KidId == kidId)
            .OrderByDescending(cs => cs.CreatedAt)
            .ToListAsync(cancellationToken);

        List<ChoreE> filteredChores = [];
        foreach (var chore in chores)
        {
            var submission = choreSubmissions.FirstOrDefault(cs => cs.ChoreId == chore.ChoreId);
            if (submission == null)
            {
                filteredChores.Add(chore);
                continue;
            }

            if (chore.EnsureCanBeCompleted(submission, DateTime.Now)) continue;

            filteredChores.Add(chore);
        }

        if (filteredChores.Empty())
        {
            throw new NotFoundException($"No chores to complete today for kid [{kidId}]");
        }

        GetChoresToCompleteTodayByKidMapper mapper = new();
        return mapper.ChoresToGetChoresByKidResponseList(filteredChores);
    }
}
