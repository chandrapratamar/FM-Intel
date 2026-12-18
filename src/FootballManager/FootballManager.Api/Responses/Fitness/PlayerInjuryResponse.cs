namespace FootballManager.Api.Responses.Fitness;

public class PlayerInjuryResponse
{
    public string? Description { get; set; }
    public string? Cause { get; set; }
    public string? ReceivedIn { get; set; }
    public string? Date { get; set; }
    public int? ReturnDays { get; set; }
    public string? Return { get; set; }
    public string? NextMatchAdvice { get; set; }
    public bool? IsRecurring { get; set; }
}
