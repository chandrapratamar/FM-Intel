namespace FootballManager.Api.Responses.Finances;

/// <summary>A loan the club repays; amounts as the game writes them, in the screens' currency.</summary>
public class ClubLoanResponse
{
    public required string Title { get; set; }

    /// <summary>The amount borrowed, in pounds.</summary>
    public long? Amount { get; set; }

    public string? Borrowed { get; set; }
    public string? Remaining { get; set; }
    public string? MonthlyRepayment { get; set; }
    public string? Interest { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
}
