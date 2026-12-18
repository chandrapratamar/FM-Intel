using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeCoachAssignmentRowDto
{
    [JsonPropertyName(StaffConstants.AssignmentCoachId)]
    public int? CoachId { get; set; }

    [JsonPropertyName(StaffConstants.AssignmentCoachName)]
    public string? CoachName { get; set; }

    [JsonPropertyName(StaffConstants.AttackingTactical)]
    public BridgeCoachCategorySlotDto? AttackingTacticalCategory { get; set; }

    [JsonPropertyName(StaffConstants.AttackingTechnical)]
    public BridgeCoachCategorySlotDto? AttackingTechnicalCategory { get; set; }

    [JsonPropertyName(StaffConstants.DefendingTactical)]
    public BridgeCoachCategorySlotDto? DefendingTacticalCategory { get; set; }

    [JsonPropertyName(StaffConstants.DefendingTechnical)]
    public BridgeCoachCategorySlotDto? DefendingTechnicalCategory { get; set; }

    [JsonPropertyName(StaffConstants.PossessionTactical)]
    public BridgeCoachCategorySlotDto? PossessionTacticalCategory { get; set; }

    [JsonPropertyName(StaffConstants.PossessionTechnical)]
    public BridgeCoachCategorySlotDto? PossessionTechnicalCategory { get; set; }

    [JsonPropertyName(StaffConstants.GoalkeepingCategory)]
    public BridgeCoachCategorySlotDto? GoalkeepingCategory { get; set; }

    [JsonPropertyName(StaffConstants.FitnessCategory)]
    public BridgeCoachCategorySlotDto? FitnessCategory { get; set; }

    [JsonPropertyName(StaffConstants.SetPiecesCategory)]
    public BridgeCoachCategorySlotDto? SetPiecesCategory { get; set; }
}
