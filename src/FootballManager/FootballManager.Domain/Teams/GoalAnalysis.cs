namespace FootballManager.Domain.Teams;

/// <summary>
/// A team's goal analysis for the season, as its team report shows it: how its goals come and how it concedes, and the
/// game's notes on its set pieces.
/// </summary>
public class GoalAnalysis
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public GoalPattern Scoring { get; set; } = new();
    public GoalPattern Conceding { get; set; } = new();

    /// <summary>The game's set-piece notes, one per topic (e.g. "Goals from set pieces").</summary>
    public List<SetPieceNote> SetPieces { get; set; } = [];
}
