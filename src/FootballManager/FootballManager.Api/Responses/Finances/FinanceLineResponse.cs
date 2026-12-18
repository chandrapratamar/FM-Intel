namespace FootballManager.Api.Responses.Finances;

/// <summary>A line of the income or expenditure breakdown.</summary>
public class FinanceLineResponse
{
    public required string Name { get; set; }

    /// <summary>In pounds.</summary>
    public long Amount { get; set; }

    /// <summary>As the game writes it, in the screens' currency.</summary>
    public string? Display { get; set; }

    public double? Percentage { get; set; }
    public int? MonthOnMonthChange { get; set; }
}
