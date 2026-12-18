namespace FootballManager.Api.Responses.Finances;

/// <summary>The user's club's finances. Amounts in pounds, wages per week; the game's own text in the screens' currency.</summary>
public class ClubFinancesResponse
{
    public required string ClubName { get; set; }

    /// <summary>"GBP": the unit the game keeps money in, whatever currency its screens show.</summary>
    public required string Currency { get; set; }

    public long? Balance { get; set; }
    public long? TransferBudget { get; set; }
    public long? TransferSpendingThisSeason { get; set; }
    public WageBillResponse? Wages { get; set; }
    public FinancePeriodResponse? ThisSeason { get; set; }
    public FinancePeriodResponse? LastSeason { get; set; }
    public ClubDebtsResponse? Debts { get; set; }

    /// <summary>The other clauses of the club's transfers (sell-ons, appearance fees, ...); left out when there are none.</summary>
    public List<TransferClauseResponse>? TransferClauses { get; set; }

    /// <summary>Left out when the game shows none.</summary>
    public List<FinanceProjectionResponse>? Projections { get; set; }
}
