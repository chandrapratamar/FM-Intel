namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeExpectedTacticDto
{
    public string? FormationType { get; set; }
    public string? TacticSummaryString { get; set; }
    public List<BridgeExpectedSlotDto>? Players { get; set; }
}
