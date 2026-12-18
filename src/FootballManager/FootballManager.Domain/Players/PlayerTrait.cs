namespace FootballManager.Domain.Players;

/// <summary>A player trait (preferred move) shown on his profile, in the game's display language.</summary>
public class PlayerTrait
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
