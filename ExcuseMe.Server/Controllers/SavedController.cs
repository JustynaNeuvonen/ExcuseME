using ExcuseMe.Server.Features.Saved;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExcuseMe.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SavedController : ControllerBase
{
    private readonly IMediator _mediator;

    public SavedController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/saved?recipientId=1&absurdityLevelId=1
    [HttpGet]
    public async Task<ActionResult<SavedExcusesScreenDto>> GetSavedExcuses(
        [FromQuery] int recipientId,
        [FromQuery] int absurdityLevelId,
        CancellationToken ct)
    {
        var result = await _mediator.Send(
            new GetSavedExcusesQuery(recipientId, absurdityLevelId),
            ct);

        return Ok(result);
    }

    // DELETE: api/saved/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSavedExcuse(
        [FromRoute] int id,
        CancellationToken ct)
    {
        var deleted = await _mediator.Send(
            new DeleteSavedExcuseCommand(id),
            ct);

        if (!deleted)
        {
            return NotFound(new { message = "Saved excuse not found." });
        }

        return NoContent();
    }
}