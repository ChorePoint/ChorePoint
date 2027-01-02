using MediatR;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemById;

public record GetShopItemByIdQuery(int ShopItemId) : IRequest<GetShopItemByIdResponse>;
