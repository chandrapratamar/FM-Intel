namespace FootballManager.Api.Responses.Teams;

public class PerformanceAreaResponse
{
    public string Area { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? TimeFrame { get; set; }
    public List<DataHubStatResponse> Stats { get; set; } = [];
}
