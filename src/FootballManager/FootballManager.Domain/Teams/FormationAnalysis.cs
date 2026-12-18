namespace FootballManager.Domain.Teams;

/// <summary>
/// A team's formation analysis, as the game's Data Hub shows it: the shapes it used, and the shapes its opponents
/// used against it, each split into in and out of possession, for the current season.
/// </summary>
public class FormationAnalysis
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;

    /// <summary>The team's own shapes.</summary>
    public FormationPhases Used { get; set; } = new();

    /// <summary>Its opponents' shapes.</summary>
    public FormationPhases Faced { get; set; } = new();
}
