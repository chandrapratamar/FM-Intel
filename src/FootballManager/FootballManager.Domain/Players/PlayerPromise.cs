namespace FootballManager.Domain.Players;

/// <summary>A promise the user's manager has made to a player and still has to keep. Text is in the game's display language.</summary>
public class PlayerPromise
{
    /// <summary>What was promised, e.g. "Will play him in his favoured position as a left back".</summary>
    public required string Title { get; set; }

    /// <summary>What keeping it takes, e.g. "in at least half of the matches over the promise's period".</summary>
    public string? Details { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? StartDate { get; set; }

    /// <summary>yyyy-MM-dd: by when it must be kept.</summary>
    public string? EndDate { get; set; }

    public int? DaysRemaining { get; set; }

    /// <summary>How the player sees it going, e.g. "Happy he'll soon play in his favoured position and role".</summary>
    public string? Progress { get; set; }
}
