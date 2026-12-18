namespace FootballManager.Api.Responses.Tactics;

/// <summary>One squad player ranked for a tactical role, with condition and availability.</summary>
public class DepthCandidateResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }

    /// <summary>0-20, the game's stars (20 = five).</summary>
    public required string Rating { get; set; }

    /// <summary>Physical condition in percent; null while injured.</summary>
    public int? Condition { get; set; }

    /// <summary>Match sharpness in percent.</summary>
    public int? MatchSharpness { get; set; }

    public bool IsInjured { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsStarter { get; set; }
    public int? LineupIndex { get; set; }
    public List<string>? AvailabilityIssues { get; set; }
}
