using FootballManager.Infrastructure.Dtos.Tactics;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeCategoryRatingsDto
{
    public BridgeRatingDto? AttackingTacticalCategory { get; set; }
    public BridgeRatingDto? AttackingTechnicalCategory { get; set; }
    public BridgeRatingDto? DefendingTacticalCategory { get; set; }
    public BridgeRatingDto? DefendingTechnicalCategory { get; set; }
    public BridgeRatingDto? PossessionTacticalCategory { get; set; }
    public BridgeRatingDto? PossessionTechnicalCategory { get; set; }
    public BridgeRatingDto? GoalkeepingCategory { get; set; }
    public BridgeRatingDto? FitnessCategory { get; set; }
    public BridgeRatingDto? SetPiecesCategory { get; set; }
}
