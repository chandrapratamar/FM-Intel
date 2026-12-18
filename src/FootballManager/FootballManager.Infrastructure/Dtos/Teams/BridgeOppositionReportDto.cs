using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Scouting;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>A team's opposition report overview and bans, as the team report reads them.</summary>
internal sealed class BridgeOppositionReportDto
{
    [JsonPropertyName(PreparationConstants.Strengths)]
    public List<BridgeProConDto>? Strengths { get; set; }

    [JsonPropertyName(PreparationConstants.Weaknesses)]
    public List<BridgeProConDto>? Weaknesses { get; set; }

    [JsonPropertyName(PreparationConstants.Assessment)]
    public string? Assessment { get; set; }

    [JsonPropertyName(PreparationConstants.KeyPlayerId)]
    public int? KeyPlayerId { get; set; }

    [JsonPropertyName(PreparationConstants.KeyPlayerName)]
    public string? KeyPlayerName { get; set; }

    [JsonPropertyName(PreparationConstants.ReportScout)]
    public string? Scout { get; set; }

    [JsonPropertyName(PreparationConstants.ReturnsNote)]
    public string? ReturnsNote { get; set; }

    [JsonPropertyName(PreparationConstants.Bans)]
    public List<BridgeBanDto>? Bans { get; set; }
}
