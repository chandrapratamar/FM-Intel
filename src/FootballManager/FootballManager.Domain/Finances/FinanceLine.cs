namespace FootballManager.Domain.Finances;

/// <summary>One line of the income or expenditure breakdown, e.g. "Season tickets" or "Player wages".</summary>
public class FinanceLine
{
    /// <summary>As the game names it, in its display language.</summary>
    public required string Name { get; set; }

    /// <summary>In pounds.</summary>
    public long Amount { get; set; }

    /// <summary>The game's text for it, in the screens' currency, e.g. "15,19K €".</summary>
    public string? Display { get; set; }

    /// <summary>Its share of the total, in percent.</summary>
    public double? Percentage { get; set; }

    /// <summary>The game's change on the previous month, in percent.</summary>
    public int? MonthOnMonthChange { get; set; }
}
