namespace FootballManager.Infrastructure.Constants;

// What the game's opposition report and Data Hub read on a team, and the game's state.
internal static class PreparationConstants
{
    // The team's formation analysis (Data Hub): FormationsUsed and FormationsFaced, each with InPossessionFormations
    // and OutPossessionFormations. Needs no context.
    public const string ExpectedFormations = "ExpectedFormations";

    // The line-up the opposition report expects (context TeamRequestingReport, the user's team; InPossession picks
    // the phase the roles are for). Not ExpectedTactic, which ignores InPossession and always gives the roles in
    // possession.
    public const string ExpectedTactic = "TeamReportExpectedTactic";
    public const string ExpectedPlayers = ExpectedTactic + ".Players";
    public const string ExpectedPlayer = "player";
    public const string TeamRequestingReport = "TeamRequestingReport";

    // On the game root.
    public const string CurrentGameDate = "CurrentGameDate";
    public const string GameProcessing = "GameProcessing";

    // On the user's manager: the club they manage, missing when no save is open.
    public const string ClubName = "Club.Name";
    public const string ClubId = "Club.UniqueId";

    // The team report's goal analysis (context human, which the plugin passes by default).
    public const string GoalsScored = "GoalAnalysisScoring";
    public const string GoalsConceded = "GoalAnalysisConceding";
    public const string AssistsScored = "AssistAnalysisScoring";
    public const string AssistsConceded = "AssistAnalysisConceding";
    public const string ScorerPositions = "AnalysisScoringPositions";
    public const string ConcederPositions = "AnalysisConcedingPositions";

    // The team report's set-piece analysis (contexts human and team; Boolean false words it about the team, not "we").
    public const string SetPieceAnalysis = "SetPieceAnalysis";
    public const string SetPieceAboutUs = "Boolean";

    // A player's Medical Centre figures.
    public const string Condition = "Condition";
    public const string ConditionLabel = "ConditionString";
    public const string Sharpness = "Sharpness";
    public const string SharpnessLabel = "SharpnessStatusDescription";
    public const string Fatigue = "Fatigue";
    public const string MatchLoad = "MatchLoadDescription";
    public const string InjuryRisk = "OverallInjuryRisk";
    public const string InjuryRiskReason = "InjuryRiskFactorReason";
    public const string InjuryRiskNote = "InjuryRiskOverview";
    public const string IsInjured = "IsInjured";
    public const string CurrentInjury = "CurrentInjury";
    public const string InjuryIsRecurring = "CurrentInjuryIsRecurring";

    public static readonly string[] FitnessPaths =
    [
        GameConstants.UniqueId, GameConstants.Name, Condition, ConditionLabel, Sharpness, SharpnessLabel, Fatigue, MatchLoad,
        InjuryRisk, InjuryRiskReason, InjuryRiskNote, IsInjured, CurrentInjury, InjuryIsRecurring
    ];

    // The opposition report's overview. Strengths and weaknesses are filled only once the user's scouts have
    // reported on the team.
    public const string Strengths = "ScoutReportStrengths";
    public const string Weaknesses = "ScoutReportWeaknesses";
    public const string Assessment = "NextOppositionThreatLevelAssessment";
    public const string KeyPlayerId = "KeyPlayer.UniqueId";
    public const string KeyPlayerName = "KeyPlayer.Name";
    public const string ReportScout = "TeamReportProvider.Name";

    // Team news: the injured (a list of people), who is due back, and bans in every competition.
    public const string InjuryList = "CurrentInjuryList";
    public const string ReturnsNote = "InjuryExpectedReturnsNextFixtureString";
    public const string Bans = "AllCompsActiveBans";
    public const string BannedPlayer = "player";
    public const string InjuryDescription = "CurrentInjury.InjuryDescription";
    public const string InjuryReturn = "CurrentInjury.InjuryDurationLong";
    public const string InjuryReturnDays = "CurrentInjury.InjuryReturnDays";

    public static readonly string[] ReportPaths =
        [Strengths, Weaknesses, Assessment, KeyPlayerId, KeyPlayerName, ReportScout, ReturnsNote, Bans];

    public static readonly string[] InjuredPaths =
        [GameConstants.UniqueId, GameConstants.Name, GameConstants.Positions, InjuryDescription, InjuryReturn, InjuryReturnDays];

    // The opposition report's tactics tab (context TeamRequestingReport): the style, and instruction ids per phase
    // that the plugin's /names turns into keys.
    public const string TacticalStyle = "ExpectedTacticalStyle";

    // The Data Hub's key findings on a team: performance graphs against the league and the analyst's notes on its
    // players (context TeamRequestingReport, the user's team).
    public const string KeyFindings = "KeyFindingsVisuals";

    // The team's manager and the preferences the manager profile shows.
    public const string Manager = "Manager";
    public const string CoachingStyle = "CoachingStyleString";
    public const string LikelyStyle = "MostLikelyTacticalStyle";
    public const string PreferredFormation = "PreferredFormationString";
    public const string SecondaryFormation = "SecondaryPreferredFormationString";
    public const string PreferredOutOfPossessionFormation = "PreferredOutOfPossessionFormationString";
    public const string SecondaryOutOfPossessionFormation = "SecondaryPreferredOutOfPossessionFormationString";
    public const string PreferredAttackingFormation = "PreferredAttackingFormationString";
    public const string PreferredDefensiveFormation = "PreferredDefensiveFormationString";
    public const string PreferredMentality = "PreferredMentality";

    // The manager profile's personality and tendencies ("Tends to", "Tends not to"); no context needed.
    public const string Personality = "Personality";
    public const string TendsTo = "TendenciesTendsTo";
    public const string TendsNotTo = "TendenciesTendsNotTo";

    public static readonly string[] ManagerPaths =
    [
        GameConstants.UniqueId, GameConstants.Name, GameConstants.Age, CoachingStyle, LikelyStyle, PreferredFormation,
        SecondaryFormation, PreferredOutOfPossessionFormation, SecondaryOutOfPossessionFormation,
        PreferredAttackingFormation, PreferredDefensiveFormation, PreferredMentality, Personality, TendsTo, TendsNotTo
    ];
}
