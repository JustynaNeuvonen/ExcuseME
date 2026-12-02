using ExcuseMe.Server.Features.Stats;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExcuseMe.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StatsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<UserStatsDto>> GetUserStats(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserStatsQuery(), ct);
        return Ok(result);
    }
}