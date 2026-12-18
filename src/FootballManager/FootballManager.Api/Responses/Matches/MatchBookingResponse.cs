namespace FootballManager.Api.Responses.Matches;

public class MatchBookingResponse
{
    public required string Minute { get; set; }
    public bool IsOurs { get; set; }
    public string? Player { get; set; }
}
