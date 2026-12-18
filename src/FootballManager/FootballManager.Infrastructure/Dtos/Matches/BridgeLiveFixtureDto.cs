using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>The user's next fixture, which is the match being played while it's live.</summary>
internal sealed class BridgeLiveFixtureDto
{
    [JsonPropertyName(MatchConstants.Date)]
    public string? Date { get; set; }

    [JsonPropertyName(MatchConstants.Competition)]
    public string? Competition { get; set; }

    [JsonPropertyName(MatchConstants.HomeTeamId)]
    public int? HomeTeamId { get; set; }

    [JsonPropertyName(MatchConstants.HomeTeamName)]
    public string? HomeTeamName { get; set; }

    [JsonPropertyName(MatchConstants.AwayTeamId)]
    public int? AwayTeamId { get; set; }

    [JsonPropertyName(MatchConstants.AwayTeamName)]
    public string? AwayTeamName { get; set; }

    [JsonPropertyName(LiveMatchConstants.IsLive)]
    public bool? IsLive { get; set; }
}
