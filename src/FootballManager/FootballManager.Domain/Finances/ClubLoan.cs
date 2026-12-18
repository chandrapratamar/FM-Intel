namespace FootballManager.Domain.Finances;

/// <summary>A loan the club repays, as the debts screen shows it: amounts as the game writes them, in the screens' currency.</summary>
public class ClubLoan
{
    /// <summary>As the game names it, e.g. "Bank loan".</summary>
    public required string Title { get; set; }

    /// <summary>The amount borrowed, in pounds.</summary>
    public long? Amount { get; set; }

    public string? Borrowed { get; set; }
    public string? Remaining { get; set; }
    public string? MonthlyRepayment { get; set; }
    public string? Interest { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? StartDate { get; set; }

    /// <summary>yyyy-MM-dd: when the last repayment is due.</summary>
    public string? EndDate { get; set; }
}
