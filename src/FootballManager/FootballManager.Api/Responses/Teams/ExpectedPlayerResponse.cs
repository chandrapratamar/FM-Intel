namespace FootballManager.Api.Responses.Teams;

public class ExpectedPlayerResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public string? Position { get; set; }
    public string? Role { get; set; }
    public string? Duty { get; set; }
    public string? OutOfPossessionPosition { get; set; }
    public string? OutOfPossessionRole { get; set; }
    public string? OutOfPossessionDuty { get; set; }
}
