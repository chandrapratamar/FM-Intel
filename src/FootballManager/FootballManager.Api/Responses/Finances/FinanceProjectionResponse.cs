namespace FootballManager.Api.Responses.Finances;

/// <summary>The game's projection for the end of one season, in pounds.</summary>
public class FinanceProjectionResponse
{
    public required string Season { get; set; }
    public long? Balance { get; set; }
    public long? ProfitLoss { get; set; }
    public long? Turnover { get; set; }
    public long? TransferBudget { get; set; }
}
