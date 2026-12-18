namespace FootballManager.Domain.Teams;

public class BannedPlayer
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>E.g. "Sending off", "5 yellow cards".</summary>
    public string? Reason { get; set; }

    public int? MatchesRemaining { get; set; }

    /// <summary>Which matches the ban covers, e.g. "English" (all English competitions).</summary>
    public string? Scope { get; set; }
}
