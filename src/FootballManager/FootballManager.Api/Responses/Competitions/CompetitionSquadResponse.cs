namespace FootballManager.Api.Responses.Competitions;

public class CompetitionSquadResponse
{
    public int TeamId { get; set; }
    public required string TeamName { get; set; }

    /// <summary>Soonest-ending contract first.</summary>
    public List<ContractedPlayerResponse> Players { get; set; } = [];
}
