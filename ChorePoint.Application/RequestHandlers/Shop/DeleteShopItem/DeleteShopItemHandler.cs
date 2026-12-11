using ChorePoint.Application.Authorisation;
using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

namespace ChorePoint.Application.RequestHandlers.Shop.DeleteShopItem;

public class DeleteShopItemHandler(IAppDbContext context, IIdentityService identityService) : IRequestHandler<DeleteShopItemCommand>
{
    public async Task Handle(DeleteShopItemCommand request, CancellationToken cancellationToken)
    {
        var shopItem = await context.ShopItems.FindAsync([request.ShopItemId], cancellationToken);

        if (shopItem is null)
        {
            throw new NotFoundException($"No shop item exists with ID [{request.ShopItemId}]");
        }

        var parentId = identityService.GetParentId();
        AuthorisationHelper.EnsureOwnershipOfResource(shopItem.ParentId, parentId);

        context.ShopItems.Remove(shopItem);
        await context.SaveChangesAsync(cancellationToken);
    }
}
