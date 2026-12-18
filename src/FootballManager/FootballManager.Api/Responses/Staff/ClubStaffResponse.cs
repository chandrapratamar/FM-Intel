namespace FootballManager.Api.Responses.Staff;

/// <summary>The user's club staff: department headcounts, training category ratings and staff members.</summary>
public class ClubStaffResponse
{
    public List<StaffDepartmentSummaryResponse> Departments { get; set; } = [];
    public List<CoachingCategoryResponse>? CoachingCategories { get; set; }
    public List<StaffMemberResponse> Staff { get; set; } = [];
}
