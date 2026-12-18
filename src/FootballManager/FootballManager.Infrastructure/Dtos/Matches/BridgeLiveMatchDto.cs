using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>The match being played, as the match screen holds it.</summary>
internal sealed class BridgeLiveMatchDto
{
    /// <summary>"49:25".</summary>
    [JsonPropertyName(LiveMatchConstants.Clock)]
    public string? Clock { get; set; }

    /// <summary>The game's key, e.g. "SecondHalf".</summary>
    [JsonPropertyName(LiveMatchConstants.Period)]
    public string? Period { get; set; }

    [JsonPropertyName(LiveMatchConstants.HomeScore)]
    public int? HomeScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.AwayScore)]
    public int? AwayScore { get; set; }

    [JsonPropertyName(LiveMatchConstants.Momentum)]
    public BridgeMomentumDto? Momentum { get; set; }

    [JsonPropertyName(LiveMatchConstants.Feedback)]
    public List<BridgeMatchFeedbackDto>? Feedback { get; set; }
}
