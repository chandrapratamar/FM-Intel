using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeTacticalStyleValuesDto
{
    [JsonPropertyName(PreparationConstants.TacticalStyle)]
    public BridgeTacticalStyleDto? Style { get; set; }
}
