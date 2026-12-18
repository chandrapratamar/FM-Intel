namespace FootballManager.Domain.Teams;

/// <summary>One point of the report: its topic (e.g. "Corners") and the scout's sentence.</summary>
public class ReportNote
{
    public string Topic { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}
