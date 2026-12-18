namespace FootballManager.Infrastructure.Dtos.Matches;

internal sealed class BridgeMatchShoutDto
{
    public int ShoutId { get; init; }
    public string Label { get; init; } = "";
    public string Description { get; init; } = "";
    public string Scope { get; init; } = "";
    public bool Available { get; init; }
    public List<BridgeShoutConsiderationDto>? Considerations { get; init; }
}
