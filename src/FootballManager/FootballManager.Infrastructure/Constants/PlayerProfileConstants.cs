namespace FootballManager.Infrastructure.Constants;

// Paths to a single player's profile beyond ScoutingConstants.PlayerBasics and CompetitionConstants.ContractProperties.
// Every read runs with the user's manager and team as contexts so FM's fog of war applies:
// - OverallInjuryRisk is left out because FM answers it even for unscouted players.
// - FullContract start date, bonuses and clauses are only read separately for the user's own squad.
// - LoanClub.Name stays "pending" when a player isn't on loan, so public loan details use ContractClub.Name and Club.Name.
internal static class PlayerProfileConstants
{
    public const string DateOfBirth = "DateOfBirth";
    public const string Height = "Height";
    public const string Footedness = "Footedness";
    public const string Nationalities = "NationalitiesText";
    public const string HomeGrown = "HomeGrownNationsText";
    public const string MediaDescription = "MediaDescription";
    public const string MediaHandling = "MediaHandling";
    public const string Traits = "PlayerTraits";
    public const string ClubId = "Club.UniqueId";
    public const string NaturalPosition = "NaturalPositionShortString";

    public const string InternationalCaps = "PlayerNationalTeamAppearances";
    public const string InternationalGoals = "PlayerNationalTeamGoals";
    public const string CareerAppearances = "TotalCareerAppearances";
    public const string CareerGoals = "TotalCareerGoals";
    public const string CareerLeagueAppearances = "TotalCareerLeagueAppearances";
    public const string CareerLeagueGoals = "TotalCareerLeagueGoals";

    public const string LoanStatus = "LoanStatusDetails";
    public const string InterestedClubsCount = "ActiveInterestedClubsCount";
    public const string ActiveTransferOffersCount = "ActiveTransferOffersCount";

    // FM encodes PreferredFoot as 0-4 (left only, left, right only, right, either) and 5 when masked by scouting.
    public const int PreferredFootUnknown = 5;

    public static readonly string[] ProfileProperties =
    [
        .. ScoutingConstants.PlayerBasics,
        GameConstants.Personality,
        GameConstants.IsInjured,
        GameConstants.AverageRating,
        GameConstants.TrialIsValid,
        GameConstants.TrialEndDate,
        DateOfBirth,
        Height,
        Footedness,
        Nationalities,
        HomeGrown,
        MediaDescription,
        MediaHandling,
        Traits,
        ClubId,
        NaturalPosition,
        InternationalCaps,
        InternationalGoals,
        CareerAppearances,
        CareerGoals,
        CareerLeagueAppearances,
        CareerLeagueGoals,
        LoanStatus,
        ContractConstants.LoanIsValid,
        ContractConstants.LoanEndDate,
        ContractConstants.ContractClub,
        InterestedClubsCount,
        ActiveTransferOffersCount,
        PreparationConstants.CurrentInjury,
        PreparationConstants.InjuryIsRecurring,
        .. CompetitionConstants.ContractProperties
    ];
}
