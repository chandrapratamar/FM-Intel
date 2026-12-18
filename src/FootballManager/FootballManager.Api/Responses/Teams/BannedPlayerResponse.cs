namespace FootballManager.Api.Responses.Teams;

public class BannedPlayerResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public string? Reason { get; set; }
    public int? MatchesRemaining { get; set; }
    public string? Scope { get; set; }
}
