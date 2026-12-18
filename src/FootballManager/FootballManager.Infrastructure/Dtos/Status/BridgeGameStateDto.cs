using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Status;

internal sealed class BridgeGameStateDto
{
    [JsonPropertyName(PreparationConstants.CurrentGameDate)]
    public string? Date { get; set; }

    [JsonPropertyName(PreparationConstants.GameProcessing)]
    public bool? IsProcessing { get; set; }
}
