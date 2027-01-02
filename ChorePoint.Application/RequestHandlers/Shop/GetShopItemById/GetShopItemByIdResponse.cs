namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemById;

public record GetShopItemByIdResponse(
    int ShopItemId,
    string Name,
    string Icon,
    string? Description,
    int Cost,
    int? Quantity
);

