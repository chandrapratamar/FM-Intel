using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Staff;

internal sealed class BridgeCoachAssignmentsRecordDto
{
    [JsonPropertyName(StaffConstants.CoachAssignments)]
    public BridgeCoachAssignmentsDto? CoachAssignments { get; set; }
}
