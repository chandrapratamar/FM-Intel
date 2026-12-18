using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>A team's formation analysis, as the game's Data Hub reads it.</summary>
internal sealed class BridgeFormationAnalysisDto
{
    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(PreparationConstants.ExpectedFormations)]
    public BridgeExpectedFormationsDto? Formations { get; set; }
}
