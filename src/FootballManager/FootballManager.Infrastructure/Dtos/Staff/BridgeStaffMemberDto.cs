using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Scouting;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeStaffMemberDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    [JsonPropertyName(StaffConstants.Nationality)]
    public string? Nationality { get; set; }

    [JsonPropertyName(StaffConstants.Job)]
    public string? Job { get; set; }

    [JsonPropertyName(StaffConstants.ContextJob)]
    public BridgeStaffJobDto? ContextJob { get; set; }

    [JsonPropertyName(StaffConstants.TeamType)]
    public string? Team { get; set; }

    [JsonPropertyName(StaffConstants.CoachingBadges)]
    public BridgeCoachingBadgesDto? CoachingBadges { get; set; }

    [JsonPropertyName(StaffConstants.CoachingStyle)]
    public string? CoachingStyle { get; set; }

    [JsonPropertyName(StaffConstants.BestCategory)]
    public string? BestCoachingCategory { get; set; }

    [JsonPropertyName(CompetitionConstants.Wage)]
    public BridgeOptionDto? Wage { get; set; }

    [JsonPropertyName(ContractConstants.StartDate)]
    public string? StartDate { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractEndDate)]
    public string? EndDate { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractHasEndDate)]
    public bool? HasEndDate { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractStatus)]
    public BridgeSortedValueDto? ContractStatus { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractType)]
    public BridgeSortedValueDto? ContractType { get; set; }

    [JsonPropertyName(StaffConstants.Attacking)]
    public int? Attacking { get; set; }

    [JsonPropertyName(StaffConstants.Defending)]
    public int? Defending { get; set; }

    [JsonPropertyName(StaffConstants.Tactical)]
    public int? Tactical { get; set; }

    [JsonPropertyName(StaffConstants.Technical)]
    public int? Technical { get; set; }

    [JsonPropertyName(StaffConstants.Fitness)]
    public int? Fitness { get; set; }

    [JsonPropertyName(StaffConstants.Goalkeeping)]
    public int? Goalkeeping { get; set; }

    [JsonPropertyName(StaffConstants.SetPieces)]
    public int? SetPieces { get; set; }

    [JsonPropertyName(StaffConstants.WorkingWithYoungsters)]
    public int? WorkingWithYoungsters { get; set; }

    [JsonPropertyName(StaffConstants.Adaptability)]
    public int? Adaptability { get; set; }

    [JsonPropertyName(StaffConstants.Determination)]
    public int? Determination { get; set; }

    [JsonPropertyName(StaffConstants.Motivating)]
    public int? Motivating { get; set; }

    [JsonPropertyName(StaffConstants.PeopleManagement)]
    public int? PeopleManagement { get; set; }

    [JsonPropertyName(StaffConstants.TacticalKnowledge)]
    public int? TacticalKnowledge { get; set; }

    [JsonPropertyName(StaffConstants.JudgingPlayerAbility)]
    public int? JudgingPlayerAbility { get; set; }

    [JsonPropertyName(StaffConstants.JudgingPlayerPotential)]
    public int? JudgingPlayerPotential { get; set; }

    [JsonPropertyName(StaffConstants.JudgingStaffAbility)]
    public int? JudgingStaffAbility { get; set; }

    [JsonPropertyName(StaffConstants.Negotiating)]
    public int? Negotiating { get; set; }

    [JsonPropertyName(StaffConstants.AnalysingData)]
    public int? AnalysingData { get; set; }

    [JsonPropertyName(StaffConstants.Physiotherapy)]
    public int? Physiotherapy { get; set; }

    [JsonPropertyName(StaffConstants.SportsScience)]
    public int? SportsScience { get; set; }
}
