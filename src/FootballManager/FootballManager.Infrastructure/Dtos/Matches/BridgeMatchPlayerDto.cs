using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>One of the players named for the match being played, either side's, on the pitch or on the bench.</summary>
internal sealed class BridgeMatchPlayerDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(LiveMatchConstants.MatchPlayerName)]
    public string? Name { get; set; }

    /// <summary>The club he plays for, which tells the sides apart.</summary>
    [JsonPropertyName(LiveMatchConstants.MatchPlayerClubId)]
    public int? ClubId { get; set; }

    /// <summary>Named among the substitutes.</summary>
    [JsonPropertyName(LiveMatchConstants.MatchPlayerIsSub)]
    public bool? IsSub { get; set; }

    /// <summary>His condition as the match goes, 0-100.</summary>
    [JsonPropertyName(LiveMatchConstants.MatchPlayerCondition)]
    public int? Condition { get; set; }

    /// <summary>The minute he came on, 0 for a starter or a substitute still on the bench.</summary>
    [JsonPropertyName(LiveMatchConstants.MatchPlayerCameOn)]
    public int? CameOnMinute { get; set; }

    /// <summary>The minute he went off, 0 while he's on the pitch.</summary>
    [JsonPropertyName(LiveMatchConstants.MatchPlayerCameOff)]
    public int? CameOffMinute { get; set; }
}
