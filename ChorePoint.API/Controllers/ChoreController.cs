using ChorePoint.Application.RequestHandlers.Chore.CreateChore;
using ChorePoint.Application.RequestHandlers.Chore.DeleteChore;
using ChorePoint.Application.RequestHandlers.Chore.GetChoreById;
using ChorePoint.Application.RequestHandlers.Chore.GetChoreCompletionEligibilityById;
using ChorePoint.Application.RequestHandlers.Chore.GetChoresByKid;
using ChorePoint.Application.RequestHandlers.Chore.GetChoresByParent;
using ChorePoint.Application.RequestHandlers.Chore.GetChoresToCompleteTodayByKid;
using ChorePoint.Application.RequestHandlers.Chore.UpdateChore;
using ChorePoint.Infrastructure.Authentication;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChorePoint.API.Controllers;

[Authorize]
[ApiController]
[Route("api/chore")]
public class ChoreController(IMediator mediator) : ControllerBase
{
    [HttpPost("create")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateChore([FromBody] CreateChoreCommand command)
    {
        await mediator.Send(command);
        return Ok(new { success = true, message = $"Chore with name [{command.Name}] successfully created" });
    }

    [HttpDelete("delete/{choreId:int}")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteChore(int choreId)
    {
        await mediator.Send(new DeleteChoreCommand(choreId));
        return Ok(new { success = true, message = $"Chore with ID [{choreId}] successfully deleted" });
    }

    [HttpGet("{choreId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetChoreById(int choreId)
    {
        var result = await mediator.Send(new GetChoreByIdQuery(choreId));
        return Ok(
            new
            {
                success = true,
                message = $"Chore with ID [{choreId}] successfully retrieved",
                data = result
            }
        );
    }

    [HttpGet("completion-eligibility/{choreId:int}")]
    [Authorize(Roles = AuthenticationConstants.KidRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetChoreCompletionEligibilityById(int choreId)
    {
        var result = await mediator.Send(new GetChoreCompletionEligibilityByIdQuery(choreId));
        return Ok(
            new
            {
                success = true,
                message = $"Chore completion eligibility with ID [{choreId}] successfully retrieved",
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
    public async Task<IActionResult> GetChoresByKid(int? kidId)
    {
        var result = await mediator.Send(new GetChoresByKidQuery(kidId));

        var message = kidId == null
            ? "Chores assigned to logged in kid successfully retrieved"
            : $"Chores assigned to kid with ID [{kidId}] successfully retrieved";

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
    public async Task<IActionResult> GetChoresByParent([FromQuery] bool? isActive)
    {
        var result = await mediator.Send(new GetChoresByParentQuery(isActive));
        return Ok(
            new
            {
                success = true,
                message = "Chores successfully retrieved",
                data = result
            }
        );
    }

    [HttpGet("kid/today")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetChoresToCompleteTodayByKid(int? kidId)
    {
        var result = await mediator.Send(new GetChoresToCompleteTodayByKidQuery(kidId));

        var message = kidId == null
            ? "Chores due today for logged in kid successfully retrieved"
            : $"Chores due today for kid with ID [{kidId}] successfully retrieved";

        return Ok(
            new
            {
                success = true,
                message,
                data = result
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
    public async Task<IActionResult> UpdateChore([FromBody] UpdateChoreCommand command)
    {
        await mediator.Send(command);
        return Ok(new { success = true, message = $"Chore with ID [{command.ChoreId}] successfully updated" });
    }
}
