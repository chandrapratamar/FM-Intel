using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Fitness;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class FitnessController(IFitnessService fitnessService) : ControllerBase
{
    /// <summary>The user's first team as the Medical Centre sees it: condition, load, injury risk, current injuries.</summary>
    [HttpGet]
    public async Task<Results<Ok<SquadFitnessResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await fitnessService.GetFitnessAsync(cancellationToken);
        return result.ToGetResult<SquadFitness, SquadFitnessResponse>(r => r.Adapt<SquadFitnessResponse>());
    }
}
