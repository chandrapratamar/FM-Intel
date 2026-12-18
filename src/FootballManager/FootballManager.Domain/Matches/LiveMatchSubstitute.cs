namespace FootballManager.Domain.Matches;

/// <summary>One of the user's substitutes still on the bench in the match being played.</summary>
public class LiveMatchSubstitute
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>0-100.</summary>
    public int? Condition { get; set; }
}
