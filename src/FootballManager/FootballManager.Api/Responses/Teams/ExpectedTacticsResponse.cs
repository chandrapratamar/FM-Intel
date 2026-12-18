namespace FootballManager.Api.Responses.Teams;

public class ExpectedTacticsResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? Style { get; set; }
    public string? StyleDescription { get; set; }
    public List<string> InPossessionInstructions { get; set; } = [];
    public List<string> OutOfPossessionInstructions { get; set; } = [];
    public ManagerProfileResponse? Manager { get; set; }
}
