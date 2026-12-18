namespace FootballManager.Api.Responses.Teams;

public class KeyFindingResponse
{
    public string Topic { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public List<DataHubStatResponse> Stats { get; set; } = [];
}
