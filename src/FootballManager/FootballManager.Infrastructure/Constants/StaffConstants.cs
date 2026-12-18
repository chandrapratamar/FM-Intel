namespace FootballManager.Infrastructure.Constants;

// The game's property paths for club staff, departments and training coaching assignments, as its staff and coach
// assignment screens bind them.
internal static class StaffConstants
{
    public const string SeniorStaff = "Team.AllStaffFilteredByTeam";
    public const string AllStaff = "Team.StaffAllList";
    public const string TeamTraining = "Team.TeamTraining";
    public const string CoachAssignments = "CoachAssignments";
    public const string CoachAssignmentsList = TeamTraining + "." + CoachAssignments + ".Assignments";

    public const string CoachingSubGroup = "StaffCoachingSubGroup";
    public const string RecruitmentSubGroup = "StaffRecruitmentSubGroup";
    public const string MedicalSubGroup = "StaffMedicalSubGroup";

    public const string CoachingCount = CoachingSubGroup + ".Count";
    public const string CoachingMax = CoachingSubGroup + ".MaxValue";
    public const string CoachingVacancies = CoachingSubGroup + ".LongString";
    public const string CoachingFeedback = CoachingSubGroup + ".StaffSubGroupCountFeedbackString";
    public const string CoachingJobs = CoachingSubGroup + ".StaffSubGroupJobsData";

    public const string RecruitmentCount = RecruitmentSubGroup + ".Count";
    public const string RecruitmentMax = RecruitmentSubGroup + ".MaxValue";
    public const string RecruitmentVacancies = RecruitmentSubGroup + ".LongString";
    public const string RecruitmentFeedback = RecruitmentSubGroup + ".StaffSubGroupCountFeedbackString";
    public const string RecruitmentJobs = RecruitmentSubGroup + ".StaffSubGroupJobsData";

    public const string MedicalCount = MedicalSubGroup + ".Count";
    public const string MedicalMax = MedicalSubGroup + ".MaxValue";
    public const string MedicalVacancies = MedicalSubGroup + ".LongString";
    public const string MedicalFeedback = MedicalSubGroup + ".StaffSubGroupCountFeedbackString";
    public const string MedicalJobs = MedicalSubGroup + ".StaffSubGroupJobsData";

    public static readonly string[] SubGroupProperties =
    [
        CoachingCount, CoachingMax, CoachingVacancies, CoachingFeedback, CoachingJobs,
        RecruitmentCount, RecruitmentMax, RecruitmentVacancies, RecruitmentFeedback, RecruitmentJobs,
        MedicalCount, MedicalMax, MedicalVacancies, MedicalFeedback, MedicalJobs
    ];

    public const string Nationality = "Nation.Name";
    public const string Job = "JobString";
    public const string ContextJob = "ContextJob";
    public const string TeamType = "ContextJobTeamTypeString";
    public const string CoachingBadges = "CoachingBadges";
    public const string CoachingStyle = "CoachingStyleString";
    public const string BestCategory = "BestTrainingCoachingCategoryName";

    public const string Attacking = "Attacking";
    public const string Defending = "Defending";
    public const string Tactical = "Tactical";
    public const string Technical = "Technical";
    public const string Fitness = "CoachingFitness";
    public const string Goalkeeping = "GoalkeepingCoaching";
    public const string SetPieces = "SetPieces";
    public const string WorkingWithYoungsters = "WorkingWithYoungster";

    public const string Adaptability = "Adaptability";
    public const string Determination = "Determination";
    public const string Motivating = "Motivating";
    public const string PeopleManagement = "PeopleManagement";
    public const string TacticalKnowledge = "TacticalKnowledge";

    public const string JudgingPlayerAbility = "JudgingPlayerAbility";
    public const string JudgingPlayerPotential = "JudgingPlayerPotential";
    public const string JudgingStaffAbility = "JudgingStaffAbility";
    public const string Negotiating = "Negotiating";
    public const string AnalysingData = "AnalysingData";

    public const string Physiotherapy = "Physiotherapy";
    public const string SportsScience = "SportsScience";

    public static readonly string[] StaffProperties =
    [
        GameConstants.UniqueId, GameConstants.Name, GameConstants.Age, Nationality, Job, ContextJob, TeamType,
        CoachingBadges, CoachingStyle, BestCategory,
        CompetitionConstants.Wage, ContractConstants.StartDate, CompetitionConstants.ContractEndDate,
        CompetitionConstants.ContractHasEndDate, CompetitionConstants.ContractStatus, CompetitionConstants.ContractType,
        Attacking, Defending, Tactical, Technical, Fitness, Goalkeeping, SetPieces, WorkingWithYoungsters,
        Adaptability, Determination, Motivating, PeopleManagement, TacticalKnowledge,
        JudgingPlayerAbility, JudgingPlayerPotential, JudgingStaffAbility, Negotiating, AnalysingData,
        Physiotherapy, SportsScience
    ];

    public const string AssignmentCoachId = "Coach." + GameConstants.UniqueId;
    public const string AssignmentCoachName = "Coach." + GameConstants.Name;

    public const string AttackingTactical = "AttackingTacticalCategory";
    public const string AttackingTechnical = "AttackingTechnicalCategory";
    public const string DefendingTactical = "DefendingTacticalCategory";
    public const string DefendingTechnical = "DefendingTechnicalCategory";
    public const string PossessionTactical = "PossessionTacticalCategory";
    public const string PossessionTechnical = "PossessionTechnicalCategory";
    public const string GoalkeepingCategory = "GoalkeepingCategory";
    public const string FitnessCategory = "FitnessCategory";
    public const string SetPiecesCategory = "SetPiecesCategory";

    public static readonly string[] AssignmentProperties =
    [
        AssignmentCoachId, AssignmentCoachName,
        AttackingTactical, AttackingTechnical, DefendingTactical, DefendingTechnical,
        PossessionTactical, PossessionTechnical, GoalkeepingCategory, FitnessCategory, SetPiecesCategory
    ];
}
