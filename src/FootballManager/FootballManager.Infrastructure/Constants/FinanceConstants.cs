namespace FootballManager.Infrastructure.Constants;

// The user's club's finance screens, read on the club (FromHuman, base Club). Amounts are in pounds, wages per week;
// the lists and the wages block carry the game's own text in the screens' currency. The first read of a session
// often comes back pending; a second one answers.
internal static class FinanceConstants
{
    public const string Club = "Club";

    // What the game lets the user's manager see, one flag per finance screen.
    public const string CanViewReport = "CanViewFinancesReport";
    public const string CanViewIncome = "CanViewFinancesIncome";
    public const string CanViewExpenditure = "CanViewFinancesExpenditure";
    public const string CanViewWages = "CanViewFinancesWages";
    public const string CanViewDebts = "CanViewFinancesDebtLoans";
    public const string CanViewProjections = "CanViewFinancesProjections";
    public const string CanViewBudgets = "CanViewRecruitmentBudgets";
    public const string CanViewClauses = "CanViewTransferClauses";

    public const string Balance = "OverallBalance";
    public const string TransferBudget = "TransferBudget";
    public const string TransferSpending = "TransferExpenditureThisSeason";

    // Per week. WagesData is the wages screen: the same figures as the game writes them, and the wages per squad
    // status with the most it advises paying.
    public const string WageBudget = "WageBudget";
    public const string WageSpending = "CurrentWageSpending";
    public const string WageCommitted = "CommittedWageSpending";
    public const string WageRemaining = "RemainingWageBudget";
    public const string WagesScreen = "WagesData";

    public const string IncomeThisSeason = "TotalIncomeThisSeason";
    public const string ExpenditureThisSeason = "TotalExpenditureThisSeason";
    public const string IncomeLines = "IncomeBreakdownThisSeason";
    public const string ExpenditureLines = "ExpenditureBreakdownThisSeason";
    public const string IncomeLastSeason = "TotalIncomeLastSeason";
    public const string ExpenditureLastSeason = "TotalExpenditureLastSeason";

    // The debts screen lists each loan, then a summary row of them all without dates.
    public const string TotalDebt = "TotalDebt";
    public const string NetDebt = "NetDebt";
    public const string TransferDebt = "TransferDebt";
    public const string Loans = "DebtsAndLoansData";

    // Each for the end of this season and the next two (ProjectionEndOfSeasonOne to Three).
    public const string BalanceProjection = "ProjectionBalance";
    public const string ProfitLossProjection = "ProjectionProfitLoss";
    public const string TurnoverProjection = "ProjectionTurnover";
    public const string TransferBudgetProjection = "ProjectionTransferBudget";

    // The transfer clauses screen: a row per player with clauses, each holding his clauses. Instalments are the
    // clauses with payments left (the game's type ids have no name the plugin can find).
    public const string ClausePlayers = Club + ".TransferClauses.TransferClausesAll";
    public const string ClausePlayerId = "Person." + GameConstants.UniqueId;
    public const string ClausePlayerName = "Person." + GameConstants.Name;
    public const string PlayerClauses = "TransferPersonClauses";

    public static readonly string[] ClauseProperties = [ClausePlayerId, ClausePlayerName, PlayerClauses];

    public static readonly string[] Properties =
    [
        GameConstants.Name,
        CanViewReport, CanViewIncome, CanViewExpenditure, CanViewWages, CanViewDebts, CanViewProjections, CanViewBudgets,
        CanViewClauses,
        Balance, TransferBudget, TransferSpending,
        WageBudget, WageSpending, WageCommitted, WageRemaining, WagesScreen,
        IncomeThisSeason, ExpenditureThisSeason, IncomeLines, ExpenditureLines, IncomeLastSeason, ExpenditureLastSeason,
        TotalDebt, NetDebt, TransferDebt, Loans,
        BalanceProjection, ProfitLossProjection, TurnoverProjection, TransferBudgetProjection
    ];
}
