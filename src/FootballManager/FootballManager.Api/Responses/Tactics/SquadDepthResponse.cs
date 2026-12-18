namespace FootballManager.Api.Responses.Tactics;

/// <summary>Squad depth across every position and role of one tactic slot.</summary>
public class SquadDepthResponse
{
    public int Slot { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; }
    public string? InPossessionFormation { get; set; }
    public string? OutOfPossessionFormation { get; set; }
    public bool OutOfPossessionIncluded { get; set; }
    public string? Note { get; set; }
    public List<LineupDepthSlotResponse> Positions { get; set; } = [];
}
