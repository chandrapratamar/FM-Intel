namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A player's foot preference record; PreferredFoot 5 with zeroed strengths means masked by scouting.</summary>
internal sealed class BridgeFootednessDto
{
    public int? PreferredFoot { get; set; }
    public string? PreferredFootShortString { get; set; }
    public string? PreferredFootString { get; set; }
    public int? LeftFootedness { get; set; }
    public int? RightFootedness { get; set; }
}
