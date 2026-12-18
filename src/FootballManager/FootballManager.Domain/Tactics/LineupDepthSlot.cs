namespace FootballManager.Domain.Tactics;

/// <summary>Squad candidates for one of the eleven lineup slots of a tactic, in and out of possession.</summary>
public class LineupDepthSlot
{
    /// <summary>The slot's index, 0 (goalkeeper) to 10, as the game numbers them.</summary>
    public int Index { get; set; }

    public int? StarterId { get; set; }
    public string? StarterName { get; set; }
    public PhaseDepth? InPossession { get; set; }
    public PhaseDepth? OutOfPossession { get; set; }
}
