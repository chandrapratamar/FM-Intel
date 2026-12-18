namespace FootballManager.Domain.Matches;

public sealed class MatchShout
{
    public int ShoutId { get; init; }
    public string Label { get; init; } = "";
    public string Description { get; init; } = "";
    public string Scope { get; init; } = "";
    public bool Available { get; init; }
    public List<ShoutConsideration>? Considerations { get; init; }
}
