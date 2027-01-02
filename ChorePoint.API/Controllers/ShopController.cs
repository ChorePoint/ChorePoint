using ChorePoint.Application.RequestHandlers.Shop.BuyShopItem;
using ChorePoint.Application.RequestHandlers.Shop.DeleteShopItem;
using ChorePoint.Application.RequestHandlers.Shop.GetShopItemById;
using ChorePoint.Application.RequestHandlers.Shop.GetShopItemsByKid;
using ChorePoint.Application.RequestHandlers.Shop.GetShopItemsByParent;
using ChorePoint.Application.RequestHandlers.Shop.NewShopItem;
using ChorePoint.Application.RequestHandlers.Shop.ReactivateShopItem;
using ChorePoint.Application.RequestHandlers.Shop.ReviewShopItemPurchase;
using ChorePoint.Application.RequestHandlers.Shop.UpdateShopItem;
using ChorePoint.Infrastructure.Authentication;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChorePoint.API.Controllers;

[Authorize]
[ApiController]
[Route("api/shop")]
public class ShopController(IMediator mediator) : ControllerBase
{
    [HttpPost("buy/{shopItemId:int}/{kidId:int?}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> BuyShopItem(int shopItemId, int? kidId)
    {
        await mediator.Send(new BuyShopItemCommand(shopItemId, kidId));

        var message = kidId == null
            ? $"Shop item with ID [{shopItemId}] bought successfully by logged in kid"
            : $"Shop item with ID [{shopItemId}] bought successfully by kid with ID [{kidId}]";

        return Ok(
            new
            {
                success = true,
                message
            }
        );
    }

    [HttpDelete("delete/{shopItemId:int}")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteShopItem(int shopItemId)
    {
        await mediator.Send(new DeleteShopItemCommand(shopItemId));
        return Ok(new { success = true, message = $"Shop item with ID [{shopItemId}] deleted successfully" });
    }

    [HttpGet("{shopItemId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopItemById(int shopItemId)
    {
        var result = await mediator.Send(new GetShopItemByIdQuery(shopItemId));

        var message = "Shop items for logged in kid retrieved successfully";

        return Ok(
            new
            {
                success = true,
                message,
                data = result
            }
        );
    }

    [HttpGet("kid/{kidId:int?}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopItemsByKid(int? kidId)
    {
        var result = await mediator.Send(new GetShopItemsByKidQuery(kidId));

        var message = kidId == null
            ? "Shop items for logged in kid retrieved successfully"
            : $"Shop items for kid with ID [{kidId}] retrieved successfully";

        return Ok(
            new
            {
                success = true,
                message,
                data = result
            }
        );
    }

    [HttpGet("parent")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopItemsByParent([FromQuery] bool? isActive)
    {
        var result = await mediator.Send(new GetShopItemsByParentQuery(isActive));
        return Ok(
            new
            {
                success = true,
                message = "Shop items retrieved successfully",
                data = result
            }
        );
    }

    [HttpPost("new")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> NewShopItem([FromBody] NewShopItemCommand command)
    {
        await mediator.Send(command);
        return Ok(new { success = true, message = $"Shop item with name [{command.Name}] created successfully" });
    }

    [HttpPost("reactivate")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReactivateShopItem([FromBody] ReactivateShopItemCommand command)
    {
        await mediator.Send(command);
        return Ok(
            new { success = true, message = $"Shop item with ID [{command.ShopItemId}] reactivated successfully" }
        );
    }

    [HttpPost("review")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReviewShopItemPurchase([FromBody] ReviewShopItemPurchaseCommand command)
    {
        await mediator.Send(command);
        return Ok(
            new
            {
                success = true,
                message = $"Purchase of shop item with ID [{command.ShopItemId}] reviewed successfully"
            }
        );
    }

    [HttpPut("update")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateShopItem([FromBody] UpdateShopItemCommand command)
    {
        await mediator.Send(command);
        return Ok(new { success = true, message = $"Shop item with ID [{command.ShopItemId}] updated successfully" });
    }
}
