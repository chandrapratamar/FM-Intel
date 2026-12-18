namespace FootballManager.Api.Responses.Players;

/// <summary>A player trait (preferred move) in the game's display language.</summary>
public class PlayerTraitResponse
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
