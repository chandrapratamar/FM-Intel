using FootballManager.Api.Responses.Players;

namespace FootballManager.Api.Responses.Competitions;

public class ContractedPlayerResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }

    /// <summary>Every position he can play, as FM's English codes.</summary>
    public List<string> PositionCodes { get; set; } = [];

    public required PlayerContractResponse Contract { get; set; }
}
