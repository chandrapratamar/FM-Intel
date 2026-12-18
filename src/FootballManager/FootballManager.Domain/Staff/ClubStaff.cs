namespace FootballManager.Domain.Staff;

/// <summary>The user's club staff: headcount by department, training category coverage and each member.</summary>
public class ClubStaff
{
    public List<StaffDepartmentSummary> Departments { get; set; } = [];
    public List<CoachingCategory> CoachingCategories { get; set; } = [];
    public List<StaffMember> Staff { get; set; } = [];
}
