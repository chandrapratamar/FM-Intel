namespace FootballManager.Api.Responses.Matches;

public class LiveMatchSubstituteResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>0-100.</summary>
    public int? Condition { get; set; }
}
