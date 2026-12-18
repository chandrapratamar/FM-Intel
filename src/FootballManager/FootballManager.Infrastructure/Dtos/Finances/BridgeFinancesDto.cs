using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The club's finance screens, keyed by the game's property paths. Amounts in pounds, wages per week.</summary>
internal sealed class BridgeFinancesDto
{
    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewReport)]
    public bool? CanViewReport { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewIncome)]
    public bool? CanViewIncome { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewExpenditure)]
    public bool? CanViewExpenditure { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewWages)]
    public bool? CanViewWages { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewDebts)]
    public bool? CanViewDebts { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewProjections)]
    public bool? CanViewProjections { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewBudgets)]
    public bool? CanViewBudgets { get; set; }

    [JsonPropertyName(FinanceConstants.CanViewClauses)]
    public bool? CanViewClauses { get; set; }

    [JsonPropertyName(FinanceConstants.Balance)]
    public long? Balance { get; set; }

    [JsonPropertyName(FinanceConstants.TransferBudget)]
    public long? TransferBudget { get; set; }

    [JsonPropertyName(FinanceConstants.TransferSpending)]
    public long? TransferSpending { get; set; }

    [JsonPropertyName(FinanceConstants.WageBudget)]
    public long? WageBudget { get; set; }

    /// <summary>The only one the game sends as a decimal.</summary>
    [JsonPropertyName(FinanceConstants.WageSpending)]
    public double? WageSpending { get; set; }

    [JsonPropertyName(FinanceConstants.WageCommitted)]
    public long? WageCommitted { get; set; }

    [JsonPropertyName(FinanceConstants.WageRemaining)]
    public long? WageRemaining { get; set; }

    [JsonPropertyName(FinanceConstants.WagesScreen)]
    public BridgeWagesScreenDto? WagesScreen { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeThisSeason)]
    public long? IncomeThisSeason { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureThisSeason)]
    public long? ExpenditureThisSeason { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLines)]
    public List<BridgeFinanceLineDto>? IncomeLines { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLines)]
    public List<BridgeFinanceLineDto>? ExpenditureLines { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLastSeason)]
    public long? IncomeLastSeason { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLastSeason)]
    public long? ExpenditureLastSeason { get; set; }

    [JsonPropertyName(FinanceConstants.TotalDebt)]
    public long? TotalDebt { get; set; }

    [JsonPropertyName(FinanceConstants.NetDebt)]
    public long? NetDebt { get; set; }

    [JsonPropertyName(FinanceConstants.TransferDebt)]
    public long? TransferDebt { get; set; }

    [JsonPropertyName(FinanceConstants.Loans)]
    public List<BridgeLoanDto>? Loans { get; set; }

    [JsonPropertyName(FinanceConstants.BalanceProjection)]
    public BridgeProjectionDto? BalanceProjection { get; set; }

    [JsonPropertyName(FinanceConstants.ProfitLossProjection)]
    public BridgeProjectionDto? ProfitLossProjection { get; set; }

    [JsonPropertyName(FinanceConstants.TurnoverProjection)]
    public BridgeProjectionDto? TurnoverProjection { get; set; }

    [JsonPropertyName(FinanceConstants.TransferBudgetProjection)]
    public BridgeProjectionDto? TransferBudgetProjection { get; set; }
}
