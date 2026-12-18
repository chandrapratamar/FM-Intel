using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Competitions;

/// <summary>A player of a team's squad and his contract, read in one go, keyed by the game's property paths.</summary>
internal sealed class BridgeContractedPlayerDto : BridgePlayerContractDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    /// <summary>Every position he can play, as a mask of position bits (no side bits).</summary>
    [JsonPropertyName(CompetitionConstants.PlayerPositions)]
    public ulong? Positions { get; set; }
}
