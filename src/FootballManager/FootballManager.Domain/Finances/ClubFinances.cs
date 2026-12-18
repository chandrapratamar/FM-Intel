namespace FootballManager.Domain.Finances;

/// <summary>
/// The user's club's finances as its finance screens show them. Amounts are in pounds sterling, the unit the game keeps
/// money in whatever currency its screens show, and wages are per week as the game counts them; the game's own text
/// for an amount, in the screens' currency, comes next to it where the game gives one. A section the game doesn't let
/// the user's manager see is null.
/// </summary>
public class ClubFinances
{
    public const string Currency = "GBP";

    public required string ClubName { get; set; }

    /// <summary>The club's bank balance; below zero when it's overdrawn.</summary>
    public long? Balance { get; set; }

    /// <summary>What's left of the transfer budget.</summary>
    public long? TransferBudget { get; set; }

    /// <summary>The transfer budget the board set at the start of the season.</summary>
    public long? TransferBudgetAtSeasonStart { get; set; }

    public long? TransferSpendingThisSeason { get; set; }

    public WageBill? Wages { get; set; }

    public FinancePeriod? ThisSeason { get; set; }

    /// <summary>Last season's totals.</summary>
    public FinancePeriod? LastSeason { get; set; }

    public ClubDebts? Debts { get; set; }

    /// <summary>The other clauses of the club's transfers, due to it or by it: sell-ons, appearance fees, bonuses, ...</summary>
    public List<TransferClause> TransferClauses { get; set; } = [];

    /// <summary>The game's projections for the end of this season and the next two.</summary>
    public List<FinanceProjection> Projections { get; set; } = [];
}
