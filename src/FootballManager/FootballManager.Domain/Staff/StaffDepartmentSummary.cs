namespace FootballManager.Domain.Staff;

/// <summary>Headcount, board limit and vacancies for one staff department.</summary>
public class StaffDepartmentSummary
{
    public StaffDepartment Department { get; set; }
    public int Count { get; set; }
    public int? MaxAllowed { get; set; }
    public string? Vacancies { get; set; }
    public string? BoardFeedback { get; set; }
}
