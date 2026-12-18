namespace FootballManager.Domain.Matches;

public sealed class MatchShoutOptions
{
    public bool Enabled { get; init; }
    public bool? Pending { get; init; }
    public List<MatchShout> Shouts { get; init; } = [];
    public List<MatchShoutTarget> Targets { get; init; } = [];
}
