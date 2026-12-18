namespace FootballManager.Infrastructure.Dtos.Matches;

internal sealed class BridgeMatchShoutTargetDto
{
    public int PlayerId { get; init; }
    public string Position { get; init; } = "";
    public bool Eligible { get; init; }
}
