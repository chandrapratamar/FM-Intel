using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeStaffSubGroupsDto
{
    [JsonPropertyName(StaffConstants.CoachingCount)]
    public int? CoachingCount { get; set; }

    [JsonPropertyName(StaffConstants.CoachingMax)]
    public int? CoachingMax { get; set; }

    [JsonPropertyName(StaffConstants.CoachingVacancies)]
    public string? CoachingVacancies { get; set; }

    [JsonPropertyName(StaffConstants.CoachingFeedback)]
    public string? CoachingFeedback { get; set; }

    [JsonPropertyName(StaffConstants.CoachingJobs)]
    public List<BridgeStaffSubGroupJobDto>? CoachingJobs { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentCount)]
    public int? RecruitmentCount { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentMax)]
    public int? RecruitmentMax { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentVacancies)]
    public string? RecruitmentVacancies { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentFeedback)]
    public string? RecruitmentFeedback { get; set; }

    [JsonPropertyName(StaffConstants.RecruitmentJobs)]
    public List<BridgeStaffSubGroupJobDto>? RecruitmentJobs { get; set; }

    [JsonPropertyName(StaffConstants.MedicalCount)]
    public int? MedicalCount { get; set; }

    [JsonPropertyName(StaffConstants.MedicalMax)]
    public int? MedicalMax { get; set; }

    [JsonPropertyName(StaffConstants.MedicalVacancies)]
    public string? MedicalVacancies { get; set; }

    [JsonPropertyName(StaffConstants.MedicalFeedback)]
    public string? MedicalFeedback { get; set; }

    [JsonPropertyName(StaffConstants.MedicalJobs)]
    public List<BridgeStaffSubGroupJobDto>? MedicalJobs { get; set; }
}
