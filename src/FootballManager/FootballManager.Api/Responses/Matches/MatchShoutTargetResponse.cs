namespace FootballManager.Api.Responses.Matches;

public sealed class MatchShoutTargetResponse
{
    public int PlayerId { get; init; }
    public string Position { get; init; } = "";
    public bool Eligible { get; init; }
}
