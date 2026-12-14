using MediatR;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemsByParent;

public record GetShopItemsByParentQuery(bool? IsActive) : IRequest<IReadOnlyList<GetShopItemsByParentResponse>>;
