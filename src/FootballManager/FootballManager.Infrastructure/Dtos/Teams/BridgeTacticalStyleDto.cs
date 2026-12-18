namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeTacticalStyleDto
{
    public string? TacticalStyleName { get; set; }
    public string? TacticalStyleString { get; set; }
    public List<long>? InPossessionInstructionList { get; set; }
    public List<long>? OutOfPossessionInstructionList { get; set; }
}
