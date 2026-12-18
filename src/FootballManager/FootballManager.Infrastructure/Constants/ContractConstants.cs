namespace FootballManager.Infrastructure.Constants;

// A squad player's contract as the contract screen shows it, beyond what CompetitionConstants.ContractProperties
// reads: the bonuses and clauses as the screen lists them, the playing time it agrees, a loan's own contract, and the
// manager's promises. A list of bonuses or clauses is the game's own (its "add-ons"), so every kind it has comes
// through, release clauses included, without a property per kind.
internal static class ContractConstants
{
    public const string StartDate = "FullContract.StartDate";
    public const string Bonuses = "FullContract.ContractBonuses.List";
    public const string Clauses = "FullContract.ContractClauses.List";

    // The playing time agreed, now and for a later season; the one he's getting; and the game's comparison of the two.
    public const string AgreedPlayingTime = "FullContract.AgreedPlayingTime";
    public const string FutureAgreedPlayingTime = "FullContract.FutureAgreedPlayingTime";
    public const string ActualPlayingTime = "FullContract.ActualPlayingTime";
    public const string ComparedWithAgreed = "ExpectedVsPromisedPlayingTimeText";

    // A loan, in or out: its own contract, the club holding his contract and the one he's at. The clubs are only
    // answered while he's on loan; otherwise they stay pending.
    public const string LoanIsValid = "LoanContract.IsValid";
    public const string LoanStartDate = "LoanContract.StartDate";
    public const string LoanEndDate = "LoanContract.EndDate";
    public const string LoanWage = "LoanContract.Wage";
    public const string LoanWageContribution = "LoanContract.LoanClubWageContribution";
    public const string LoanMonthlyFee = "LoanContract.LoanPlayingMonthlyFee";
    public const string LoanUnusedMonthlyFee = "LoanContract.LoanUnusedMonthlyFee";
    public const string LoanTerms = "LoanContract.LoanClauses.List";
    public const string LoanOptions = "LoanContract.LoanOptions.List";
    public const string ContractClub = "ContractClub.Name";
    public const string LoanClub = "LoanClub.Name";
    public const string ContractClubId = "ContractClub.UniqueId";
    public const string LoanClubId = "LoanClub.UniqueId";

    // The promises the user's manager has made and still has to keep (PromisesMadeByManager also keeps those settled).
    public const string Promises = "ActivePromisesMadeByManager";

    public static readonly string[] SquadProperties =
    [
        GameConstants.UniqueId, .. CompetitionConstants.ContractProperties,
        StartDate, Bonuses, Clauses,
        AgreedPlayingTime, FutureAgreedPlayingTime, ActualPlayingTime, ComparedWithAgreed,
        LoanIsValid, LoanStartDate, LoanEndDate, LoanWage, LoanWageContribution, LoanMonthlyFee, LoanUnusedMonthlyFee,
        LoanTerms, LoanOptions, ContractClub, LoanClub, ContractClubId, LoanClubId,
        Promises
    ];
}
