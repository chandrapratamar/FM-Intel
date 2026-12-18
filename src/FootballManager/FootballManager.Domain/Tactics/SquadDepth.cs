namespace FootballManager.Domain.Tactics;

/// <summary>Squad depth across every position and role of one tactic slot.</summary>
public class SquadDepth
{
    /// <summary>1, 2 or 3, as the game numbers them.</summary>
    public int Slot { get; set; }

    public required string Name { get; set; }
    public bool IsActive { get; set; }
    public string? InPossessionFormation { get; set; }
    public string? OutOfPossessionFormation { get; set; }

    /// <summary>True for the active slot; false for inactive slots whose out-of-possession shape can't be read without switching.</summary>
    public bool OutOfPossessionIncluded { get; set; }

    public string? Note { get; set; }
    public List<LineupDepthSlot> Positions { get; set; } = [];
}
