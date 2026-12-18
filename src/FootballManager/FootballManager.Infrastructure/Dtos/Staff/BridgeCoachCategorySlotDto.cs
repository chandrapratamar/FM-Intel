using FootballManager.Infrastructure.Dtos.Tactics;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeCoachCategorySlotDto
{
    public bool? IsAssigned { get; set; }
    public BridgeRatingDto? StarRange { get; set; }
}
