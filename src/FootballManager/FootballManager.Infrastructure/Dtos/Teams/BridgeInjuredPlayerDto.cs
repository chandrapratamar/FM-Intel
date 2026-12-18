using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>An injured player of the team's injury list.</summary>
internal sealed class BridgeInjuredPlayerDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Positions)]
    public string? Positions { get; set; }

    [JsonPropertyName(PreparationConstants.InjuryDescription)]
    public string? Injury { get; set; }

    [JsonPropertyName(PreparationConstants.InjuryReturn)]
    public string? Return { get; set; }

    [JsonPropertyName(PreparationConstants.InjuryReturnDays)]
    public int? ReturnDays { get; set; }
}
