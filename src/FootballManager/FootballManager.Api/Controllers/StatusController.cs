using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Status;
using FootballManager.Application.Services;
using FootballManager.Domain.Status;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class StatusController(IStatusService statusService) : ControllerBase
{
    /// <summary>Whether the game runs, a save is open, the club, the in-game date, and whether the game is processing.</summary>
    [HttpGet]
    public async Task<Results<Ok<GameStatusResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await statusService.GetStatusAsync(cancellationToken);
        return result.ToGetResult<GameStatus, GameStatusResponse>(r => r.Adapt<GameStatusResponse>());
    }
}
