namespace FootballManager.Api.Responses.Teams;

public class InjuredPlayerResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public string? Positions { get; set; }
    public string? Injury { get; set; }
    public string? Return { get; set; }
    public int? ReturnDays { get; set; }
}
