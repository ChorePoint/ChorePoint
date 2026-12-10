using ChorePoint.Application.Handlers.ChoreSubmission.CompleteChore;
using ChorePoint.Application.Handlers.ChoreSubmission.GetStatsByKid;
using ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByKid;
using ChorePoint.Application.Handlers.ChoreSubmission.GetSubmissionsByParent;
using ChorePoint.Application.Handlers.ChoreSubmission.ReviewSubmission;
using ChorePoint.Infrastructure.Authentication;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChorePoint.API.Controllers;

[Authorize]
[ApiController]
[Route("api/chore/submissions")]
public class ChoreSubmissionController(IMediator mediator) : ControllerBase
{
    [HttpPost("complete/{choreId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CompleteChore(int choreId, int? kidId)
    {
        await mediator.Send(new CompleteChoreCommand(choreId));

        var message = kidId == null
            ? $"Chore with ID [{choreId}] completed successfully by logged in kid"
            : $"Chore with ID [{choreId}] completed successfully by kid with ID [{kidId}]";

        return Ok(
            new
            {
                success = true,
                message
            }
        );
    }

    [HttpGet("kid/{kidId:int?}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSubmissionsByKid(int? kidId, [FromQuery] bool pending = false)
    {
        var result = await mediator.Send(new GetSubmissionsByKidQuery(kidId, pending));

        var message = kidId == null
            ? $"Chore submissions for logged in kid successfully retrieved"
            : $"Chore submissions with kid ID [{kidId}] successfully retrieved";

        return Ok(
            new
            {
                success = true,
                message,
                data = result
            }
        );
    }

    [HttpGet("stats/{kidId:int?}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetStatsByKid(int? kidId)
    {
        var result = await mediator.Send(new GetStatsByKidQuery(kidId));

        var message = kidId == null
            ? $"Logged in kid's stats retrieved successfully"
            : $"Kid with ID [{kidId}] stats retrieved successfully";

        return Ok(
            new
            {
                success = true,
                message,
                data = result
            }
        );
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSubmissionsByParent([FromQuery] bool pending = false)
    {
        var result = await mediator.Send(new GetSubmissionsByParentQuery(pending));
        return Ok(
            new
            {
                success = true,
                message = "Chore submissions retrieved successfully",
                data = result
            }
        );
    }

    [HttpPut("review")]
    [Authorize(Roles = AuthenticationConstants.ParentRole)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReviewSubmission([FromBody] ReviewSubmissionCommand command)
    {
        await mediator.Send(command);
        return Ok(
            new
            {
                success = true,
                message = $"Chore submission with ID [{command.ChoreSubmissionId}] reviewed successfully"
            }
        );
    }
}
