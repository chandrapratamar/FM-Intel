using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeExpectedSlotDto
{
    /// <summary>A position mask (see PositionMasks).</summary>
    public ulong? Position { get; set; }

    /// <summary>A role mask with the duty's flag added.</summary>
    public ulong? Role { get; set; }

    [JsonPropertyName(PreparationConstants.ExpectedPlayer)]
    public BridgeReferenceDto? Player { get; set; }
}
