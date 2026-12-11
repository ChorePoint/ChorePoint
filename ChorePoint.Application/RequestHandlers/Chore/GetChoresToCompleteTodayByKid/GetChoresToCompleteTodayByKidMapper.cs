using ChorePoint.Domain.Entities;

using Riok.Mapperly.Abstractions;

using ChoreE = ChorePoint.Domain.Entities.Chore;

namespace ChorePoint.Application.RequestHandlers.Chore.GetChoresToCompleteTodayByKid;

[Mapper]
public partial class GetChoresToCompleteTodayByKidMapper
{
    public partial IReadOnlyList<GetChoresToCompleteTodayByKidResponse> ChoresToGetChoresByKidResponseList(IReadOnlyList<ChoreE> chores);

    [MapProperty(nameof(ChoreE.KidChores), nameof(GetChoresToCompleteTodayByKidResponse.DueDay))]
    [MapProperty(nameof(ChoreE.KidChores), nameof(GetChoresToCompleteTodayByKidResponse.IsVisible))]
    private partial GetChoresToCompleteTodayByKidResponse ChoreToGetChoresToCompleteTodayByKidResponse(ChoreE chore);

    [UserMapping]
    private static DayOfWeek? KidChoresToDueDay(ICollection<KidChore> kidChores)
    {
        var kidChore = kidChores.Single();
        return kidChore.DueDay;
    }

    [UserMapping]
    private static bool KidChoresToIsVisible(ICollection<KidChore> kidChores)
    {
        var kidChore = kidChores.Single();
        return kidChore.IsVisible;
    }
}
