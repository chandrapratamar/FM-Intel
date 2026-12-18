namespace FootballManager.Api.Responses.Staff;

/// <summary>One member of the club's staff: role, contract, coaching assignments and attributes.</summary>
public class StaffMemberResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Nationality { get; set; }
    public string? Job { get; set; }
    public string? Team { get; set; }
    public string? Department { get; set; }
    public string? CoachingBadge { get; set; }
    public string? CoachingStyle { get; set; }
    public string? BestCoachingCategory { get; set; }
    public StaffContractResponse? Contract { get; set; }
    public List<StaffCategoryRatingResponse>? CoachingAssignments { get; set; }
    public required StaffAttributesResponse Attributes { get; set; }
}
