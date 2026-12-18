namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A row of the income or expenditure breakdown.</summary>
internal sealed class BridgeFinanceLineDto
{
    /// <summary>In the game's display language, e.g. "Season tickets".</summary>
    public string? Name { get; set; }

    /// <summary>As written in the screens' currency, e.g. "15,19K €".</summary>
    public string? DisplayValue { get; set; }

    /// <summary>In pounds.</summary>
    public long? PropertyValue { get; set; }

    /// <summary>The game sends a fractional share in percent, even for rows below one percent.</summary>
    public double? Percentage { get; set; }
    public int? MonthToMonthPercentage { get; set; }
}
