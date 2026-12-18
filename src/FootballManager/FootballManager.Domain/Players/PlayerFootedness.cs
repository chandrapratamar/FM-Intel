namespace FootballManager.Domain.Players;

/// <summary>A player's foot preference and strength on each foot (1-20), when known by scouting.</summary>
public class PlayerFootedness
{
    public PreferredFoot? Preferred { get; set; }

    /// <summary>The game's label for his preferred foot, in the display language.</summary>
    public string? Label { get; set; }

    /// <summary>Left-foot strength (1-20).</summary>
    public int? Left { get; set; }

    /// <summary>Right-foot strength (1-20).</summary>
    public int? Right { get; set; }
}
