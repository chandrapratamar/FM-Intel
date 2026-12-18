namespace FootballManager.Domain.Staff;

/// <summary>One member of the club's staff: role, department, contract, coaching assignments and attributes.</summary>
public class StaffMember
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Nationality { get; set; }
    public string? Job { get; set; }
    public string? Team { get; set; }
    public StaffDepartment? Department { get; set; }
    public string? CoachingBadge { get; set; }
    public string? CoachingStyle { get; set; }
    public string? BestCoachingCategory { get; set; }
    public StaffContract? Contract { get; set; }
    public List<StaffCategoryRating> CoachingAssignments { get; set; } = [];
    public StaffAttributes Attributes { get; set; } = new();
}
