using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Finances;
using FootballManager.Application.Services;
using FootballManager.Domain.Finances;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class FinancesController(IFinancesService financesService) : ControllerBase
{
    /// <summary>
    /// The user's club's finances: balance, transfer and wage budgets, the wages per squad status, this season's income
    /// and spending line by line, debts and loans, and the game's projections. Amounts in pounds, wages per week.
    /// </summary>
    [HttpGet]
    public async Task<Results<Ok<ClubFinancesResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await financesService.GetFinancesAsync(cancellationToken);
        return result.ToGetResult<ClubFinances, ClubFinancesResponse>(f => f.Adapt<ClubFinancesResponse>());
    }
}
