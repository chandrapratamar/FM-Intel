using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Status;

internal sealed class BridgeManagerClubDto
{
    [JsonPropertyName(PreparationConstants.ClubName)]
    public string? Club { get; set; }

    [JsonPropertyName(PreparationConstants.ClubId)]
    public int? ClubId { get; set; }
}
