namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeDataHubDto
{
    public string? PerformanceSummary { get; set; }
    public BridgeObservationDto? GeneralPerformanceVisual { get; set; }
    public BridgeObservationDto? OffensivePerformanceVisual { get; set; }
    public BridgeObservationDto? DefensivePerformanceVisual { get; set; }
    public List<BridgeKeyFindingDto>? SubjectRecordList { get; set; }
}
