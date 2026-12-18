using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Competitions;

/// <summary>The game's date, yyyy-MM-dd.</summary>
internal sealed class BridgeGameDateDto
{
    [JsonPropertyName(CompetitionConstants.Today)]
    public string? Today { get; set; }
}
