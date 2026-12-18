namespace FootballManager.Api.Responses.Teams;

public class ExpectedLineupResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? Formation { get; set; }
    public string? OutOfPossessionFormation { get; set; }
    public string? Summary { get; set; }
    public List<ExpectedPlayerResponse> Players { get; set; } = [];
}
