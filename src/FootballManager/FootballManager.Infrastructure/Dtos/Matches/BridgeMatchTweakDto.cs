namespace FootballManager.Infrastructure.Dtos.Matches;

internal sealed class BridgeMatchTweakDto
{
    public string TweakId { get; init; } = "";
    public string? Label { get; init; }
    public string? Description { get; init; }
    public string? Scope { get; init; }
    public string? Category { get; init; }
    public int? TargetSelectionIndex { get; init; }
    public bool? Active { get; init; }
    public bool? CanApply { get; init; }
    public bool? CanRemove { get; init; }
    public string? Pending { get; init; }
}
