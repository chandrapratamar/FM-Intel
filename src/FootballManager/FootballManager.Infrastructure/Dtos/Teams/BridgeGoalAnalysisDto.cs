using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>A team's goal analysis, as its team report reads it.</summary>
internal sealed class BridgeGoalAnalysisDto
{
    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(PreparationConstants.GoalsScored)]
    public BridgeGoalDataDto? GoalsScored { get; set; }

    [JsonPropertyName(PreparationConstants.GoalsConceded)]
    public BridgeGoalDataDto? GoalsConceded { get; set; }

    [JsonPropertyName(PreparationConstants.AssistsScored)]
    public BridgeAssistDataDto? AssistsScored { get; set; }

    [JsonPropertyName(PreparationConstants.AssistsConceded)]
    public BridgeAssistDataDto? AssistsConceded { get; set; }

    [JsonPropertyName(PreparationConstants.ScorerPositions)]
    public Dictionary<string, double>? ScorerPositions { get; set; }

    [JsonPropertyName(PreparationConstants.ConcederPositions)]
    public Dictionary<string, double>? ConcederPositions { get; set; }
}
