namespace FootballManager.Domain.Matches;

/// <summary>Touchline feedback from the user's staff during a match, in the game's display language.</summary>
public class MatchFeedback
{
    public int? Minute { get; set; }

    /// <summary>What they say, e.g. that a player of the other side is dangerous.</summary>
    public required string Text { get; set; }

    /// <summary>The change they suggest, when they do, e.g. a player instruction to add.</summary>
    public string? Suggestion { get; set; }
}
