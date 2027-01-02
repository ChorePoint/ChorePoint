using ChorePoint.Application.Authorisation;
using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

using Microsoft.EntityFrameworkCore;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemById;

public class GetShopItemByIdHandler(IAppDbContext context, IIdentityService identityService)
    : IRequestHandler<GetShopItemByIdQuery, GetShopItemByIdResponse>
{
    public async Task<GetShopItemByIdResponse> Handle(GetShopItemByIdQuery request, CancellationToken cancellationToken)
    {
        var kidId = identityService.GetKidId();
        var shopItem = await context.ShopItems
            .SingleOrDefaultAsync(s => s.ShopItemId.Equals(request.ShopItemId), cancellationToken);

        if (shopItem is null)
        {
            throw new NotFoundException($"No shop item exists with ID [{request.ShopItemId}]");
        }

        AuthorisationHelper.EnsureOwnershipOfResource(request.ShopItemId, kidId);

        return new GetShopItemByIdResponse(
            shopItem.ShopItemId,
            shopItem.Name,
            shopItem.Icon,
            shopItem.Description,
            shopItem.Cost,
            shopItem.Quantity
            );
    }
}
