using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Matches;
using FootballManager.Application.Services;
using FootballManager.Domain.Matches;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/matches/live")]
public sealed class MatchControlsController(MatchControlsService controls) : ControllerBase
{
    [HttpGet("tweaks")]
    public async Task<Results<Ok<List<MatchTweakResponse>>, BadRequest, NotFound, ProblemHttpResult>> GetTweaksAsync(
        [FromQuery] bool active = false, CancellationToken cancellationToken = default)
    {
        var result = await controls.GetTweaksAsync(active, cancellationToken);
        return result.ToGetResult<IReadOnlyList<MatchTweak>, List<MatchTweakResponse>>(value => value.Adapt<List<MatchTweakResponse>>());
    }

    [HttpPost("tweaks/{tweakId}")]
    public async Task<Results<Ok<MatchActionResponse>, BadRequest, NotFound, ProblemHttpResult>> ChangeTweakAsync(
        string tweakId, [FromQuery] bool remove = false, [FromQuery] bool apply = false, [FromQuery] string? matchKey = null,
        CancellationToken cancellationToken = default)
    {
        var result = await controls.ChangeTweakAsync(tweakId, remove, apply, matchKey, cancellationToken);
        return result.ToGetResult<MatchAction, MatchActionResponse>(value => value.Adapt<MatchActionResponse>());
    }

    [HttpGet("shouts")]
    public async Task<Results<Ok<MatchShoutOptionsResponse>, BadRequest, NotFound, ProblemHttpResult>> GetShoutsAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await controls.GetShoutsAsync(cancellationToken);
        return result.ToGetResult<MatchShoutOptions, MatchShoutOptionsResponse>(value => value.Adapt<MatchShoutOptionsResponse>());
    }

    [HttpPost("shouts/{shoutId:int}")]
    public async Task<Results<Ok<MatchActionResponse>, BadRequest, NotFound, ProblemHttpResult>> ApplyShoutAsync(
        int shoutId, [FromQuery] int? playerId = null, [FromQuery] bool apply = false, [FromQuery] string? matchKey = null,
        CancellationToken cancellationToken = default)
    {
        var result = await controls.ApplyShoutAsync(shoutId, playerId, apply, matchKey, cancellationToken);
        return result.ToGetResult<MatchAction, MatchActionResponse>(value => value.Adapt<MatchActionResponse>());
    }

    [HttpPost("substitutions")]
    public async Task<Results<Ok<MatchActionResponse>, BadRequest, NotFound, ProblemHttpResult>> SubstituteAsync(
        [FromQuery] int playerOutId, [FromQuery] int playerInId, [FromQuery] bool apply = false, [FromQuery] string? matchKey = null,
        CancellationToken cancellationToken = default)
    {
        var result = await controls.SubstituteAsync(playerOutId, playerInId, apply, matchKey, cancellationToken);
        return result.ToGetResult<MatchAction, MatchActionResponse>(value => value.Adapt<MatchActionResponse>());
    }
}
