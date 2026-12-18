namespace FootballManager.Api.Responses.Tactics;

/// <summary>Depth candidates for one lineup slot (0-10), in and out of possession.</summary>
public class LineupDepthSlotResponse
{
    public int Index { get; set; }
    public int? StarterId { get; set; }
    public string? StarterName { get; set; }
    public PhaseDepthResponse? InPossession { get; set; }
    public PhaseDepthResponse? OutOfPossession { get; set; }
}
