using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Teams;
using FootballManager.Application.Services;
using FootballManager.Domain.Teams;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class TeamsController(ITeamsService teamsService) : ControllerBase
{
    /// <summary>
    /// A scouting report on any team of the user's league or competitions, read live from the running game: record,
    /// style per match (home and away, for and against), shapes and regular starters, squad, and every match.
    /// </summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}")]
    public async Task<Results<Ok<TeamReportResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetTeamAsync(team, cancellationToken);
        return result.ToGetResult<TeamReport, TeamReportResponse>(r => r.Adapt<TeamReportResponse>());
    }

    /// <summary>
    /// A team's formation analysis, as the game's Data Hub shows it: its shapes and its opponents', in and out of
    /// possession, with minutes and chances.
    /// </summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/formations")]
    public async Task<Results<Ok<FormationAnalysisResponse>, BadRequest, NotFound, ProblemHttpResult>> GetFormationsAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetFormationAnalysisAsync(team, cancellationToken);
        return result.ToGetResult<FormationAnalysis, FormationAnalysisResponse>(r => r.Adapt<FormationAnalysisResponse>());
    }

    /// <summary>The line-up the game's opposition report expects the team to play, with roles in and out of possession.</summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/expected-lineup")]
    public async Task<Results<Ok<ExpectedLineupResponse>, BadRequest, NotFound, ProblemHttpResult>> GetExpectedLineupAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetExpectedLineupAsync(team, cancellationToken);
        return result.ToGetResult<ExpectedLineup, ExpectedLineupResponse>(r => r.Adapt<ExpectedLineupResponse>());
    }

    /// <summary>A team's goal analysis: how it scores and concedes, and the game's set-piece notes.</summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/goals")]
    public async Task<Results<Ok<GoalAnalysisResponse>, BadRequest, NotFound, ProblemHttpResult>> GetGoalsAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetGoalAnalysisAsync(team, cancellationToken);
        return result.ToGetResult<GoalAnalysis, GoalAnalysisResponse>(r => r.Adapt<GoalAnalysisResponse>());
    }

    /// <summary>A team's opposition report overview (from the user's scouting) and team news: injuries and bans.</summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/report")]
    public async Task<Results<Ok<OppositionReportResponse>, BadRequest, NotFound, ProblemHttpResult>> GetReportAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetOppositionReportAsync(team, cancellationToken);
        return result.ToGetResult<OppositionReport, OppositionReportResponse>(r => r.Adapt<OppositionReportResponse>());
    }

    /// <summary>A team's expected style and team instructions in and out of possession, and its manager's profile.</summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/tactics")]
    public async Task<Results<Ok<ExpectedTacticsResponse>, BadRequest, NotFound, ProblemHttpResult>> GetTacticsAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetExpectedTacticsAsync(team, cancellationToken);
        return result.ToGetResult<ExpectedTactics, ExpectedTacticsResponse>(r => r.Adapt<ExpectedTacticsResponse>());
    }

    /// <summary>The Data Hub's analysis of a team: performance against the league and key findings on its players.</summary>
    /// <param name="team">The team's name as the game writes it (any case, accents optional), or its FM id.</param>
    [HttpGet("{team}/data-hub")]
    public async Task<Results<Ok<DataHubResponse>, BadRequest, NotFound, ProblemHttpResult>> GetDataHubAsync(
        string team,
        CancellationToken cancellationToken = default)
    {
        var result = await teamsService.GetDataHubAsync(team, cancellationToken);
        return result.ToGetResult<DataHubReport, DataHubResponse>(r => r.Adapt<DataHubResponse>());
    }
}
