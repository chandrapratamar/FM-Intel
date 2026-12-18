namespace FootballManager.Api.Responses.Matches;

public sealed class MatchActionResponse
{
    public string MatchKey { get; init; } = "";
    public string? TweakId { get; init; }
    public int? ShoutId { get; init; }
    public int? PlayerId { get; init; }
    public int? PlayerOutId { get; init; }
    public int? PlayerInId { get; init; }
    public string? Label { get; init; }
    public bool DryRun { get; init; }
    public string Outcome { get; init; } = "";
}
