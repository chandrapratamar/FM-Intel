using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>The team report's set-piece analysis: one graph per topic, each with the game's written finding.</summary>
internal sealed class BridgeSetPieceAnalysisDto
{
    [JsonPropertyName(PreparationConstants.SetPieceAnalysis)]
    public List<BridgeSetPieceGraphDto>? Graphs { get; set; }
}
