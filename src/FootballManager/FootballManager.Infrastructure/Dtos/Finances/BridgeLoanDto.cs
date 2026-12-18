namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A row of the debts screen: a loan, or the summary of them all (which has no dates).</summary>
internal sealed class BridgeLoanDto
{
    /// <summary>In the game's display language, e.g. "Bank loan".</summary>
    public string? Title { get; set; }

    /// <summary>The amount borrowed, in pounds.</summary>
    public long? PropertyValue { get; set; }

    // As written in the screens' currency.
    public string? OriginalDebt { get; set; }
    public string? RemainingDebt { get; set; }
    public string? PayablePerMonth { get; set; }
    public string? Interest { get; set; }

    /// <summary>yyyy-MM-dd; 1900 when <see cref="HasStartDate"/> is false.</summary>
    public string? StartDate { get; set; }

    public string? EndDate { get; set; }
    public bool? HasStartDate { get; set; }
    public bool? HasEndDate { get; set; }
}
