using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>Something that happened in the match being played (LiveMatchConstants: goals and bookings).</summary>
internal sealed class BridgeLiveIncidentDto
{
    [JsonPropertyName(MatchConstants.IncidentType)]
    public int? IncidentType { get; set; }

    /// <summary>0 the home team, 1 the away team. An own goal's is the side it counts for.</summary>
    [JsonPropertyName(MatchConstants.IncidentSide)]
    public int? Side { get; set; }

    /// <summary>"21'" or "90+2'".</summary>
    [JsonPropertyName(MatchConstants.IncidentMinute)]
    public string? Minute { get; set; }

    [JsonPropertyName(MatchConstants.IncidentPlayerName)]
    public string? PlayerName { get; set; }

    /// <summary>A goal's assister; left unanswered when there's none.</summary>
    [JsonPropertyName(MatchConstants.IncidentSecondPlayerName)]
    public string? SecondPlayerName { get; set; }
}
