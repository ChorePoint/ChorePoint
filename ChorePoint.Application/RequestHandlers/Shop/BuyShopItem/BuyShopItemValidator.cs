using FluentValidation;

namespace ChorePoint.Application.RequestHandlers.Shop.BuyShopItem;

public class BuyShopItemValidator : AbstractValidator<BuyShopItemCommand>
{
    public BuyShopItemValidator()
    {
        RuleFor(x => x.ShopItemId).NotEmpty().WithMessage("ShopItemId is required");
    }
}
