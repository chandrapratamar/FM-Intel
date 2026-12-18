namespace FootballManager.Api.Responses.Finances;

/// <summary>A season's income and spending, in pounds.</summary>
public class FinancePeriodResponse
{
    public long? Income { get; set; }
    public long? Expenditure { get; set; }
    public long? ProfitLoss { get; set; }

    /// <summary>Largest first; left out when there are none.</summary>
    public List<FinanceLineResponse>? IncomeLines { get; set; }

    public List<FinanceLineResponse>? ExpenditureLines { get; set; }
}
