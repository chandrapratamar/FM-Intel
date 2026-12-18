using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>A team's manager, read through the team.</summary>
internal sealed class BridgeManagerDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    [JsonPropertyName(PreparationConstants.CoachingStyle)]
    public string? CoachingStyle { get; set; }

    [JsonPropertyName(PreparationConstants.LikelyStyle)]
    public string? LikelyStyle { get; set; }

    [JsonPropertyName(PreparationConstants.PreferredFormation)]
    public string? PreferredFormation { get; set; }

    [JsonPropertyName(PreparationConstants.SecondaryFormation)]
    public string? SecondaryFormation { get; set; }

    [JsonPropertyName(PreparationConstants.PreferredOutOfPossessionFormation)]
    public string? PreferredOutOfPossessionFormation { get; set; }

    [JsonPropertyName(PreparationConstants.SecondaryOutOfPossessionFormation)]
    public string? SecondaryOutOfPossessionFormation { get; set; }

    [JsonPropertyName(PreparationConstants.PreferredAttackingFormation)]
    public string? PreferredAttackingFormation { get; set; }

    [JsonPropertyName(PreparationConstants.PreferredDefensiveFormation)]
    public string? PreferredDefensiveFormation { get; set; }

    [JsonPropertyName(PreparationConstants.PreferredMentality)]
    public string? PreferredMentality { get; set; }

    [JsonPropertyName(PreparationConstants.Personality)]
    public string? Personality { get; set; }

    [JsonPropertyName(PreparationConstants.TendsTo)]
    public List<BridgeTendencyDto>? TendsTo { get; set; }

    [JsonPropertyName(PreparationConstants.TendsNotTo)]
    public List<BridgeTendencyDto>? TendsNotTo { get; set; }
}
