using ChorePoint.Domain.Entities;

using Riok.Mapperly.Abstractions;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemsByKid;

[Mapper]
public partial class GetShopItemsByKidMapper
{
    public partial IReadOnlyList<GetShopItemsByKidResponse> ShopItemsToGetShopItemsByKidResponseList(IReadOnlyList<ShopItem> shopItems);

    [MapProperty(nameof(ShopItem.KidShopItems), nameof(GetShopItemsByKidResponse.PendingApproval), Use = nameof(KidShopItemsToPendingApproval))]
    [MapProperty(nameof(ShopItem.KidShopItems), nameof(GetShopItemsByKidResponse.IsActive), Use = nameof(KidShopItemsToIsActive))]
    private partial GetShopItemsByKidResponse ShopItemToGetShopItemsByKidResponse(ShopItem shopItem);

    [UserMapping]
    private static bool KidShopItemsToPendingApproval(ICollection<KidShopItem> kidShopItems)
    {
        var kidShopItem = kidShopItems.Single();
        return kidShopItem.PendingApproval;
    }

    [UserMapping]
    private static bool KidShopItemsToIsActive(ICollection<KidShopItem> kidShopItems)
    {
        var kidShopItem = kidShopItems.Single();
        return kidShopItem.IsActive;
    }
}
