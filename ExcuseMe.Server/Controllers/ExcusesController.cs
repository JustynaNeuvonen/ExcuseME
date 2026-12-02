using ExcuseMe.Server.Features.Excuses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExcuseMe.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExcusesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExcusesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("options")]
    public async Task<ActionResult<GeneratorOptionsDto>> GetOptions(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetGeneratorOptionsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("generate")]
    public async Task<ActionResult<GeneratedExcuseDto>> Generate(
        [FromQuery] int recipientId,
        [FromQuery] int absurdityLevelId,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GenerateRandomExcuseQuery(recipientId, absurdityLevelId), ct);
        return Ok(result);
    }

    [HttpGet("reroll-part")]
    public async Task<ActionResult<ExcusePartDto>> RerollPart(
        [FromQuery] int recipientId,
        [FromQuery] int absurdityLevelId,
        [FromQuery] byte partNumber,
        [FromQuery] int? excludePartId,
        CancellationToken ct)
    {
        if (partNumber < 1 || partNumber > 4)
        {
            return BadRequest("Part number must be between 1 and 4.");
        }

        var result = await _mediator.Send(
            new RerollExcusePartQuery(recipientId, absurdityLevelId, partNumber, excludePartId), ct);
        return Ok(result);
    }

    [HttpPost("save")]
    public async Task<ActionResult<int>> Save([FromBody] SaveExcuseCommand command, CancellationToken ct)
    {
        var savedId = await _mediator.Send(command, ct);
        return Ok(new { id = savedId });
    }
}