namespace FootballManager.Domain.Teams;

public class InjuredPlayer
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public string? Positions { get; set; }
    public string? Injury { get; set; }

    /// <summary>The game's text, e.g. "Expected to return in 2 - 3 weeks", and the days it counts.</summary>
    public string? Return { get; set; }

    public int? ReturnDays { get; set; }
}
