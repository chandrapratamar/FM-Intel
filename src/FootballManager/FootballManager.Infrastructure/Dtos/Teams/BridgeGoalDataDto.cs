namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeGoalDataDto
{
    /// <summary>Goals per shot location, keyed "Location…".</summary>
    public Dictionary<string, BridgeShotLocationDto>? ShotLocationPitch { get; set; }

    /// <summary>Goals per period, keyed e.g. "OneToFifteenMinutes".</summary>
    public Dictionary<string, BridgeDisplayValueDto>? GoalTimes { get; set; }

    public List<BridgeLabelCountDto>? ShotTypeList { get; set; }
    public List<string>? SummaryStrings { get; set; }
}
