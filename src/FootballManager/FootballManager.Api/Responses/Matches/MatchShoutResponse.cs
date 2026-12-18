namespace FootballManager.Api.Responses.Matches;

public sealed class MatchShoutResponse
{
    public int ShoutId { get; init; }
    public string Label { get; init; } = "";
    public string Description { get; init; } = "";
    public string Scope { get; init; } = "";
    public bool Available { get; init; }
    public List<ShoutConsiderationResponse>? Considerations { get; init; }
}
