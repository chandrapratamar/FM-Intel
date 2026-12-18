namespace FootballManager.Domain.Finances;

/// <summary>The game's projection for the end of one season, in pounds, as its finance screen draws it.</summary>
public class FinanceProjection
{
    /// <summary>E.g. "2030/31".</summary>
    public required string Season { get; set; }

    public long? Balance { get; set; }
    public long? ProfitLoss { get; set; }
    public long? Turnover { get; set; }
    public long? TransferBudget { get; set; }
}
