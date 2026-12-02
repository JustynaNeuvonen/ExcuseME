using ExcuseMe.Server.Features.Submit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExcuseMe.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubmitController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubmitController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<MySubmissionDto>>> GetMySubmissions(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetMySubmissionsQuery(), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> SubmitExcuse([FromBody] SubmitExcuseCommand command, CancellationToken ct)
    {
        try
        {
            var id = await _mediator.Send(command, ct);
            return Ok(new { id });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePendingSubmission(
        [FromRoute] int id,
        [FromBody] UpdatePendingSubmissionRequest body,
        CancellationToken ct)
    {
        try
        {
            var updated = await _mediator.Send(
                new UpdatePendingSubmissionCommand(
                    id,
                    body.Part1Content,
                    body.Part2Content,
                    body.Part3Content,
                    body.Part4Content),
                ct);

            if (!updated)
            {
                return NotFound(new { message = "Submission not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePendingSubmission([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var deleted = await _mediator.Send(new DeletePendingSubmissionCommand(id), ct);
            if (!deleted)
            {
                return NotFound(new { message = "Submission not found." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}