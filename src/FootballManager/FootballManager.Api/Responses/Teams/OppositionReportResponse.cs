namespace FootballManager.Api.Responses.Teams;

public class OppositionReportResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? Scout { get; set; }
    public string? Assessment { get; set; }
    public ReportPlayerResponse? KeyPlayer { get; set; }
    public List<ReportNoteResponse> Strengths { get; set; } = [];
    public List<ReportNoteResponse> Weaknesses { get; set; } = [];
    public List<InjuredPlayerResponse> Injuries { get; set; } = [];
    public string? ReturnsNote { get; set; }
    public List<BannedPlayerResponse> Suspensions { get; set; } = [];
}
