namespace FootballManager.Api.Responses.Fitness;

public class SquadFitnessResponse
{
    public string TeamName { get; set; } = string.Empty;
    public List<PlayerFitnessResponse> Players { get; set; } = [];
}
