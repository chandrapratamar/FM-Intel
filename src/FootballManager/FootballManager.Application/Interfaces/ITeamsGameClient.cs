using FootballManager.Domain.Teams;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads other teams from the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface ITeamsGameClient
{
    /// <summary>The teams the game can be asked about: the user's league, then every competition the user plays in.</summary>
    Task<List<KnownTeam>> GetTeamsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// A club the game's search has listed (<see cref="IDatabaseSearchGameClient"/>), as itself or as a person's club,
    /// by its FM id: its first team. Null when no search has listed it.
    /// </summary>
    Task<KnownTeam?> GetSearchedTeamAsync(int clubId, CancellationToken cancellationToken = default);

    /// <summary>A team's season, by its FM id (one of <see cref="GetTeamsAsync"/>'s or <see cref="GetSearchedTeamAsync"/>'s).</summary>
    Task<TeamSeason> GetSeasonAsync(int teamId, CancellationToken cancellationToken = default);

    /// <summary>A team's formation analysis (shapes used and faced, in and out of possession), by its FM id.</summary>
    Task<FormationAnalysis> GetFormationAnalysisAsync(int teamId, CancellationToken cancellationToken = default);

    /// <summary>The line-up the game's opposition report expects the team to play next, by its FM id.</summary>
    Task<ExpectedLineup> GetExpectedLineupAsync(int teamId, CancellationToken cancellationToken = default);

    /// <summary>A team's goal analysis (how it scores and concedes) and set-piece notes, by its FM id.</summary>
    Task<GoalAnalysis> GetGoalAnalysisAsync(int teamId, CancellationToken cancellationToken = default);

    /// <summary>A team's opposition report overview and team news (injuries, bans), by its FM id.</summary>
    Task<OppositionReport> GetOppositionReportAsync(int teamId, CancellationToken cancellationToken = default);

    /// <summary>A team's expected style and team instructions, and its manager's profile, by its FM id.</summary>
    Task<ExpectedTactics> GetExpectedTacticsAsync(int teamId, CancellationToken cancellationToken = default);

    Task<DataHubReport> GetDataHubAsync(int teamId, CancellationToken cancellationToken = default);
}
