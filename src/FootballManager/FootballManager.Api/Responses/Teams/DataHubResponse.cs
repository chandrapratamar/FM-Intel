namespace FootballManager.Api.Responses.Teams;

public class DataHubResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public List<PerformanceAreaResponse> Areas { get; set; } = [];
    public List<KeyFindingResponse> KeyFindings { get; set; } = [];
}
