namespace FootballManager.Api.Responses.Matches;

public sealed class MatchShoutOptionsResponse
{
    public bool Enabled { get; init; }
    public bool? Pending { get; init; }
    public List<MatchShoutResponse> Shouts { get; init; } = [];
    public List<MatchShoutTargetResponse> Targets { get; init; } = [];
}
