using FluentValidation;

namespace ChorePoint.Application.RequestHandlers.Shop.GetShopItemById;

public class GetShopItemByIdValidator : AbstractValidator<GetShopItemByIdQuery>
{
    public GetShopItemByIdValidator()
    {
        RuleFor(x => x.ShopItemId).NotEmpty().WithMessage("ShopItemId is required");
    }
}
