using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeDataHubValuesDto
{
    [JsonPropertyName(PreparationConstants.KeyFindings)]
    public BridgeDataHubDto? KeyFindings { get; set; }
}
