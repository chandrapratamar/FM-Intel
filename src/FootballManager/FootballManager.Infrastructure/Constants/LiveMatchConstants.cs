namespace FootballManager.Infrastructure.Constants;

// The match being played, as the match screen holds it: the game puts a "Match" root binding up while the user's match
// is on and takes it down at the final whistle. The next fixture says whether it's live, and gives the competition and
// the teams.
internal static class LiveMatchConstants
{
    public const string Root = "Match";

    public const string NextFixture = "Team.NextFixture";

    // True during the user's match, null otherwise (not false).
    public const string IsLive = "IsLiveMatch";

    public static readonly string[] FixtureProperties =
    [
        MatchConstants.Date, MatchConstants.Competition, MatchConstants.HomeTeamId, MatchConstants.HomeTeamName,
        MatchConstants.AwayTeamId, MatchConstants.AwayTeamName, IsLive
    ];

    // The clock as the match screen shows it ("49:25"), the period as the game's own key ("SecondHalf"), and the score:
    // the fixture's own lags behind during the match.
    public const string Clock = "MatchTime";
    public const string Period = "MatchStatePeriod";
    public const string HomeScore = "MatchHomeScore";
    public const string AwayScore = "MatchAwayScore";

    // The momentum graph, with the game's one-line summary of who's on top.
    public const string Momentum = "MatchMomentum";

    // The touchline feedback the assistant and the analysts give during the match, with the change they suggest.
    public const string Feedback = "MatchDugoutTimelineEvents";

    public static readonly string[] MatchProperties = [Clock, Period, HomeScore, AwayScore, Momentum, Feedback];

    // A side's players, read as a list of the match (context isHomeTeam), named as the match names them.
    public static readonly string[] PlayerProperties =
    [
        MatchConstants.PlayerStatsName, MatchConstants.PlayerStatsId, "PlayerTeamSelectionIndex", "IncidentType",
        "MatchTime", "YellowCardedInMatch", "RedCardedInMatch", "TotalRating", "Goals", "Assists", "ExpectedGoals",
        "ExpectedAssists", "TotalShots", "ShotsOnTarget", "KeyPasses", "ClearCutChances", "ChancesCreated",
        "PassAttempts", "PassCompletionPercentage", "ProgressivePasses", "DribblesMade", "CrossAttempts",
        "CrossesCompleted", "TackleAttempts", "TackleCompleted", "Interceptions", "PossessionWon", "PossessionLost",
        "AerialDuelsAttempted", "AerialDuelsCompleted", "TotalSaves", "DistanceRan"
    ];

    // Both sides' players named for the match, starters and substitutes, each with his match record ("player"): his
    // condition as the match goes, and whether he was named among the substitutes. His club tells the sides apart.
    public const string MatchPlayers = "MatchPlayers";
    public const string MatchPlayerName = "player.Player.Name";
    public const string MatchPlayerClubId = "player.Player.Club.UniqueId";
    public const string MatchPlayerIsSub = "player.IsSub";
    public const string MatchPlayerCondition = "player.Condition";

    public static readonly string[] MatchPlayerProperties =
    [
        GameConstants.UniqueId, MatchPlayerName, MatchPlayerClubId, MatchPlayerIsSub, MatchPlayerCondition,
        MatchPlayerCameOn, MatchPlayerCameOff
    ];

    // His minutes on and off as the match record keeps them, 0 for none.
    public const string MatchPlayerCameOn = "player.CameOnMinute";
    public const string MatchPlayerCameOff = "player.CameOffMinute";

    // The match's incidents (context ShowAllEventTypes). The match numbers them otherwise than its fixture does once
    // played (MatchConstants), and lists bookings too, as seen during live matches: a goal (the assister as the second
    // player), an own goal, a penalty scored, a booking, a shoot-out penalty scored or missed. A red card wasn't seen;
    // the player's line flags it.
    public static readonly string[] IncidentProperties =
    [
        MatchConstants.IncidentType, MatchConstants.IncidentSide, MatchConstants.IncidentMinute,
        MatchConstants.IncidentPlayerName, MatchConstants.IncidentSecondPlayerName
    ];

    public const int GoalIncident = 1;
    public const int OwnGoalIncident = 2;
    public const int PenaltyGoalIncident = 3;
    public const int BookingIncident = 38;
    public const int ShootoutScoredIncident = 7;
    public const int ShootoutMissedIncident = 8;
}
