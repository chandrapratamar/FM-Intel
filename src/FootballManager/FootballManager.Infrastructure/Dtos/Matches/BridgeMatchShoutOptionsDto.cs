namespace FootballManager.Infrastructure.Dtos.Matches;

internal sealed class BridgeMatchShoutOptionsDto
{
    public bool MatchActive { get; init; }
    public bool Enabled { get; init; }
    public bool? Pending { get; init; }
    public List<BridgeMatchShoutDto> Shouts { get; init; } = [];
    public List<BridgeMatchShoutTargetDto> Targets { get; init; } = [];
}
