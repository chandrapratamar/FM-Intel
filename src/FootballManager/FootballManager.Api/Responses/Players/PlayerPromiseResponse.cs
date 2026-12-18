namespace FootballManager.Api.Responses.Players;

/// <summary>A promise the user's manager has made a player and still has to keep.</summary>
public class PlayerPromiseResponse
{
    public required string Title { get; set; }

    /// <summary>What keeping it takes.</summary>
    public string? Details { get; set; }

    public string? StartDate { get; set; }

    /// <summary>By when it must be kept.</summary>
    public string? EndDate { get; set; }

    public int? DaysRemaining { get; set; }

    /// <summary>How the player sees it going.</summary>
    public string? Progress { get; set; }
}
