namespace FootballManager.Domain.Matches;

public sealed class MatchShoutTarget
{
    public int PlayerId { get; init; }
    public string Position { get; init; } = "";
    public bool Eligible { get; init; }
}
