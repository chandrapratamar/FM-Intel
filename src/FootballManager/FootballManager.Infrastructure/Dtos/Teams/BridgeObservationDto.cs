namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeObservationDto
{
    public string? GraphType { get; set; }
    public string? PerformanceSummaryExtended { get; set; }
    public string? TimeFrame { get; set; }
    public List<BridgeDataPointDto>? DataPointList { get; set; }
}
