namespace FootballManager.Domain.Teams;

/// <summary>
/// The Data Hub's analysis of a team this season: the analyst's overall view, the general, attacking and defending
/// performance against the league, and the analyst's key findings on its players.
/// </summary>
public class DataHubReport
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;

    /// <summary>The analyst's overall view, e.g. "...good in both defence and attack...".</summary>
    public string? Summary { get; set; }

    /// <summary>General Performance, Team Attacking and Team Defending, when the game has them.</summary>
    public List<PerformanceArea> Areas { get; set; } = [];

    public List<KeyFinding> KeyFindings { get; set; } = [];
}
