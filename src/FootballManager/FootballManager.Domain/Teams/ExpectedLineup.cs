namespace FootballManager.Domain.Teams;

/// <summary>
/// The line-up the game expects a team to play next, as its opposition report predicts it: the shape, each player's
/// position, and their role and duty in and out of possession.
/// </summary>
public class ExpectedLineup
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;

    /// <summary>The game's shape name, e.g. "4-2-3-1 DM AM Wide".</summary>
    public string? Formation { get; set; }
    public string? OutOfPossessionFormation { get; set; }

    /// <summary>The game's one-line note on how the team sets up, e.g. a more cautious mentality away.</summary>
    public string? Summary { get; set; }

    public List<ExpectedPlayer> Players { get; set; } = [];
}
