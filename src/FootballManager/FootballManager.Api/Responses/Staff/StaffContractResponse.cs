namespace FootballManager.Api.Responses.Staff;

/// <summary>A staff member's contract at the club.</summary>
public class StaffContractResponse
{
    /// <summary>Weekly wage in pounds (GBP), the unit FM stores money in.</summary>
    public long? WeeklyWage { get; set; }

    /// <summary>Weekly wage formatted in the game's display currency.</summary>
    public string? Wage { get; set; }

    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? Type { get; set; }
}
