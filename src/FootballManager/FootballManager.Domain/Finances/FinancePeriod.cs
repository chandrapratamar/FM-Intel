namespace FootballManager.Domain.Finances;

/// <summary>A season's income and spending in pounds, with the lines the finance screen breaks them into.</summary>
public class FinancePeriod
{
    public long? Income { get; set; }
    public long? Expenditure { get; set; }

    /// <summary>Income minus expenditure.</summary>
    public long? ProfitLoss => Income - Expenditure;

    /// <summary>The lines with money in them, largest first.</summary>
    public List<FinanceLine> IncomeLines { get; set; } = [];

    public List<FinanceLine> ExpenditureLines { get; set; } = [];
}
