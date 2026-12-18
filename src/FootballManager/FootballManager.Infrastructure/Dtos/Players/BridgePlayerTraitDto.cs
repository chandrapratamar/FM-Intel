namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A player trait (preferred move) entry.</summary>
internal sealed class BridgePlayerTraitDto
{
    public string? Text { get; set; }
    public string? Hint { get; set; }
    public int? PropertyValue { get; set; }
    public int? TraitCategory { get; set; }
}
