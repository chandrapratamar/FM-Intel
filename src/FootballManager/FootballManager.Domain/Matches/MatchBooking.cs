namespace FootballManager.Domain.Matches;

/// <summary>A yellow card.</summary>
public class MatchBooking
{
    /// <summary>As the game writes it, e.g. "21'" or "90+2'".</summary>
    public required string Minute { get; set; }

    /// <summary>True when it was one of the user's players.</summary>
    public bool IsOurs { get; set; }

    public string? Player { get; set; }
}
