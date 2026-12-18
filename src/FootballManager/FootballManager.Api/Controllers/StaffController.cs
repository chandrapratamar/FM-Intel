using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Staff;
using FootballManager.Application.Services;
using FootballManager.Domain.Staff;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class StaffController(IStaffService staffService) : ControllerBase
{
    /// <summary>
    /// The user's club staff: department headcounts, coaching category star ratings (0-20 scale) and workloads,
    /// and each staff member's job, contract, coaching assignments and visible attributes.
    /// </summary>
    /// <param name="department">Optional filter: Coaching, Recruitment or Medical.</param>
    /// <param name="includeAllTeams">False (the default) lists first-team/senior staff; true lists all club teams.</param>
    [HttpGet]
    public async Task<Results<Ok<ClubStaffResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        [FromQuery] string? department = null,
        [FromQuery] bool includeAllTeams = false,
        CancellationToken cancellationToken = default)
    {
        var result = await staffService.GetStaffAsync(department, includeAllTeams, cancellationToken);
        return result.ToGetResult<ClubStaff, ClubStaffResponse>(s => s.Adapt<ClubStaffResponse>());
    }
}
