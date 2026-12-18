using FootballManager.Domain.Players;
using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Competitions;

/// <summary>A player of one of a competition's teams, with his contract as the game shows it to the user.</summary>
public class ContractedPlayer
{
    /// <summary>FM's unique id for the player.</summary>
    public int Id { get; set; }

    public required string Name { get; set; }
    public int? Age { get; set; }

    /// <summary>Every position he can play.</summary>
    public List<PitchPosition> Positions { get; set; } = [];

    public required PlayerContract Contract { get; set; }
}
