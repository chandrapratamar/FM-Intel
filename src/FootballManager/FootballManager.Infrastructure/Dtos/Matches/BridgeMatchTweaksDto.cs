namespace FootballManager.Infrastructure.Dtos.Matches;

internal sealed class BridgeMatchTweaksDto
{
    public bool MatchActive { get; init; }
    public List<BridgeMatchTweakDto> Tweaks { get; init; } = [];
}
