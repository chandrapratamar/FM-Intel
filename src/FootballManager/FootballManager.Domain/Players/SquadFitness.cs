namespace FootballManager.Domain.Players;

/// <summary>The user's first team as the Medical Centre sees it.</summary>
public class SquadFitness
{
    public string TeamName { get; set; } = string.Empty;
    public List<PlayerFitness> Players { get; set; } = [];
}
