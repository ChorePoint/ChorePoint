using ChorePoint.Application.Authorisation;
using ChorePoint.Application.Extensions;
using ChorePoint.Application.Interfaces;
using ChorePoint.Application.Policies;
using ChorePoint.Domain.Enums;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemsByParent;

internal sealed class GetShopItemsByParentHandler(IAppDbContext context, IParentContextService parentContextService, IShopOperationPolicy shopOperationPolicy)
    : IRequestHandler<GetShopItemsByParentQuery, IReadOnlyList<GetShopItemsByParentResponse>>
{
    public async Task<IReadOnlyList<GetShopItemsByParentResponse>> Handle(GetShopItemsByParentQuery request, CancellationToken cancellationToken)
    {
        await shopOperationPolicy.EnsureShopOperationIsValidIfKid(ShopOperationToGate.Viewing, cancellationToken);

        var parentId = parentContextService.GetParentId();

        var shopItems = await context.ShopItems
            .Include(si => si.Category)
            .Include(si => si.KidShopItems)
            .Where(si => si.ParentId.Equals(parentId))
            .Where(si => request.IsVisible == null || si.KidShopItems.Any(ksi => ksi.IsVisible.Equals(request.IsVisible)))
            .ToListAsync(cancellationToken);

        if (shopItems.Empty())
        {
            throw new NotFoundException($"No shop items exist for parent ID [{parentId}]");
        }

        var resourceParentIds = shopItems.Select(c => c.ParentId).ToList();
        AuthorisationHelper.EnsureOwnershipOfAllResources(resourceParentIds, parentId);

        GetShopItemsByParentMapper mapper = new();
        return mapper.ShopItemsToGetShopItemsByParentResponseList(shopItems);
    }
}
