namespace FootballManager.Domain.Players;

/// <summary>
/// A player's squad status, in the game's display language: the playing time his contract agrees ("Key player",
/// "Rotation player"), the one it agrees for later, the one he's getting, and how the two compare.
/// </summary>
public class SquadStatus
{
    /// <summary>The playing time his contract agrees.</summary>
    public string? Agreed { get; set; }

    /// <summary>The playing time agreed for a later season, when the contract sets one.</summary>
    public string? Future { get; set; }

    /// <summary>The playing time he's getting, on the same scale.</summary>
    public string? Actual { get; set; }

    /// <summary>The game's verdict, e.g. "Matches promised playing time" or "Less than promised playing time".</summary>
    public string? ComparedWithAgreed { get; set; }
}
