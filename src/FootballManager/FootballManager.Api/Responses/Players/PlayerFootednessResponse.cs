namespace FootballManager.Api.Responses.Players;

/// <summary>A player's foot preference and strength on each foot (1-20).</summary>
public class PlayerFootednessResponse
{
    public string? Preferred { get; set; }

    /// <summary>Preferred foot description in the game's display language.</summary>
    public string? Label { get; set; }

    /// <summary>Left-foot strength (1-20).</summary>
    public int? Left { get; set; }

    /// <summary>Right-foot strength (1-20).</summary>
    public int? Right { get; set; }
}
