using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Tactics;
using FootballManager.Infrastructure.Serialization;

namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A single player's profile as the game answers for the user's club, keyed by property paths.</summary>
internal sealed class BridgePlayerProfileDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(GameConstants.Name)]
    public string? Name { get; set; }

    [JsonPropertyName(GameConstants.Age)]
    public int? Age { get; set; }

    [JsonPropertyName(PlayerProfileConstants.DateOfBirth)]
    public string? DateOfBirth { get; set; }

    [JsonPropertyName(PlayerProfileConstants.Height)]
    public int? Height { get; set; }

    [JsonPropertyName(ScoutingConstants.ClubName)]
    public string? Club { get; set; }

    [JsonPropertyName(PlayerProfileConstants.ClubId)]
    public int? ClubId { get; set; }

    [JsonPropertyName(ScoutingConstants.NationName)]
    public string? Nation { get; set; }

    [JsonPropertyName(PlayerProfileConstants.Nationalities)]
    public string? Nationalities { get; set; }

    [JsonPropertyName(PlayerProfileConstants.HomeGrown)]
    public string? HomeGrown { get; set; }

    [JsonPropertyName(GameConstants.Positions)]
    public string? Positions { get; set; }

    [JsonPropertyName(PlayerProfileConstants.NaturalPosition)]
    public string? NaturalPosition { get; set; }

    [JsonPropertyName(PlayerProfileConstants.Footedness)]
    public BridgeFootednessDto? Footedness { get; set; }

    [JsonPropertyName(GameConstants.Personality)]
    public string? Personality { get; set; }

    [JsonPropertyName(PlayerProfileConstants.MediaDescription)]
    public string? MediaDescription { get; set; }

    [JsonPropertyName(PlayerProfileConstants.MediaHandling)]
    public string? MediaHandling { get; set; }

    [JsonPropertyName(PlayerProfileConstants.Traits)]
    public List<BridgePlayerTraitDto>? Traits { get; set; }

    [JsonPropertyName(PlayerProfileConstants.InternationalCaps)]
    public int? InternationalCaps { get; set; }

    [JsonPropertyName(PlayerProfileConstants.InternationalGoals)]
    public int? InternationalGoals { get; set; }

    [JsonPropertyName(PlayerProfileConstants.CareerAppearances)]
    public int? CareerAppearances { get; set; }

    [JsonPropertyName(PlayerProfileConstants.CareerGoals)]
    public int? CareerGoals { get; set; }

    [JsonPropertyName(PlayerProfileConstants.CareerLeagueAppearances)]
    public int? CareerLeagueAppearances { get; set; }

    [JsonPropertyName(PlayerProfileConstants.CareerLeagueGoals)]
    public int? CareerLeagueGoals { get; set; }

    [JsonPropertyName(GameConstants.IsInjured)]
    public bool? IsInjured { get; set; }

    [JsonPropertyName(GameConstants.AverageRating)]
    public double? AverageRating { get; set; }

    [JsonPropertyName(PreparationConstants.CurrentInjury)]
    public BridgeInjuryDto? CurrentInjury { get; set; }

    [JsonPropertyName(PreparationConstants.InjuryIsRecurring)]
    public bool? CurrentInjuryIsRecurring { get; set; }

    [JsonPropertyName(GameConstants.TrialIsValid)]
    public bool? TrialIsValid { get; set; }

    [JsonPropertyName(GameConstants.TrialEndDate)]
    public string? TrialEndDate { get; set; }

    [JsonPropertyName(GameConstants.Statuses)]
    [JsonConverter(typeof(CappedListJsonConverter<BridgePlayerStatusDto>))]
    public List<BridgePlayerStatusDto>? Statuses { get; set; }

    [JsonPropertyName(GameConstants.TeamStatuses)]
    [JsonConverter(typeof(CappedListJsonConverter<BridgePlayerStatusDto>))]
    public List<BridgePlayerStatusDto>? TeamStatuses { get; set; }

    [JsonPropertyName(ScoutingConstants.BestPosition)]
    public ulong? BestPosition { get; set; }

    [JsonPropertyName(ScoutingConstants.BestRole)]
    public ulong? BestRole { get; set; }

    [JsonPropertyName(ScoutingConstants.BestOutOfPossessionRole)]
    public ulong? BestOutOfPossessionRole { get; set; }

    [JsonPropertyName(ScoutingConstants.Grade)]
    public int? Grade { get; set; }

    [JsonPropertyName(ScoutingConstants.GradeLabel)]
    public string? GradeLabel { get; set; }

    [JsonPropertyName(ScoutingConstants.Recommendation)]
    public string? Recommendation { get; set; }

    [JsonPropertyName(ScoutingConstants.AbilityStars)]
    public BridgeRatingDto? AbilityStars { get; set; }

    [JsonPropertyName(ScoutingConstants.PotentialStars)]
    public BridgeRatingDto? PotentialStars { get; set; }

    [JsonPropertyName(ScoutingConstants.Knowledge)]
    public BridgeKnowledgeDto? Knowledge { get; set; }

    [JsonPropertyName(ScoutingConstants.MinValue)]
    public string? MinValue { get; set; }

    [JsonPropertyName(ScoutingConstants.MaxValue)]
    public string? MaxValue { get; set; }

    [JsonPropertyName(ScoutingConstants.MinWage)]
    public BridgeSortedValueDto? MinWage { get; set; }

    [JsonPropertyName(ScoutingConstants.MaxWage)]
    public BridgeSortedValueDto? MaxWage { get; set; }

    [JsonPropertyName(ScoutingConstants.StrongestArea)]
    public string? StrongestArea { get; set; }

    [JsonPropertyName(ScoutingConstants.WeakestArea)]
    public string? WeakestArea { get; set; }

    [JsonPropertyName(ScoutingConstants.IsShortlisted)]
    public bool? IsShortlisted { get; set; }

    [JsonPropertyName(ScoutingConstants.IsBeingScouted)]
    public bool? IsBeingScouted { get; set; }

    [JsonPropertyName(ScoutingConstants.DaysSinceLastScouted)]
    public BridgeSortedValueDto? DaysSinceLastScouted { get; set; }

    // Contract summary (public/scouted level; full bonuses & clauses come via BridgeSquadContractDto for own club).
    [JsonPropertyName(CompetitionConstants.ContractEndDate)]
    public string? ContractEndDate { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractHasEndDate)]
    public bool? ContractHasEndDate { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractType)]
    public BridgeSortedValueDto? ContractType { get; set; }

    [JsonPropertyName(CompetitionConstants.ContractStatus)]
    public BridgeSortedValueDto? ContractStatus { get; set; }

    [JsonPropertyName(CompetitionConstants.Wage)]
    public BridgeOptionDto? Wage { get; set; }

    [JsonPropertyName(CompetitionConstants.TransferValue)]
    public BridgeTransferValueDto? TransferValue { get; set; }

    [JsonPropertyName(CompetitionConstants.TransferStatus)]
    public BridgeTransferStatusDto? TransferStatus { get; set; }

    [JsonPropertyName(PlayerProfileConstants.LoanStatus)]
    public BridgeTransferStatusDto? LoanStatus { get; set; }

    [JsonPropertyName(ContractConstants.LoanIsValid)]
    public bool? LoanIsValid { get; set; }

    [JsonPropertyName(ContractConstants.LoanEndDate)]
    public string? LoanEndDate { get; set; }

    [JsonPropertyName(ContractConstants.ContractClub)]
    public string? ContractClub { get; set; }

    [JsonPropertyName(PlayerProfileConstants.InterestedClubsCount)]
    public int? InterestedClubsCount { get; set; }

    [JsonPropertyName(PlayerProfileConstants.ActiveTransferOffersCount)]
    public int? ActiveTransferOffersCount { get; set; }

    // Season stats, only present when requested.
    [JsonPropertyName(GameConstants.Appearances), JsonConverter(typeof(StatValueJsonConverter))]
    public double? Appearances { get; set; }

    [JsonPropertyName(GameConstants.Minutes), JsonConverter(typeof(StatValueJsonConverter))]
    public double? Minutes { get; set; }

    [JsonPropertyName(GameConstants.Goals), JsonConverter(typeof(StatValueJsonConverter))]
    public double? Goals { get; set; }

    [JsonPropertyName(GameConstants.Assists), JsonConverter(typeof(StatValueJsonConverter))]
    public double? Assists { get; set; }

    [JsonPropertyName(GameConstants.ExpectedGoals), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ExpectedGoals { get; set; }

    [JsonPropertyName(GameConstants.NonPenaltyExpectedGoals), JsonConverter(typeof(StatValueJsonConverter))]
    public double? NonPenaltyExpectedGoals { get; set; }

    [JsonPropertyName(GameConstants.ExpectedGoalsOverperformance), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ExpectedGoalsOverperformance { get; set; }

    [JsonPropertyName(GameConstants.ExpectedGoalsPerShot), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ExpectedGoalsPerShot { get; set; }

    [JsonPropertyName(GameConstants.ExpectedAssists), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ExpectedAssists { get; set; }

    [JsonPropertyName(GameConstants.ShotsPer90), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ShotsPer90 { get; set; }

    [JsonPropertyName(GameConstants.ShotsOnTarget), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ShotsOnTarget { get; set; }

    [JsonPropertyName(GameConstants.KeyPasses), JsonConverter(typeof(StatValueJsonConverter))]
    public double? KeyPasses { get; set; }

    [JsonPropertyName(GameConstants.ChancesCreated), JsonConverter(typeof(StatValueJsonConverter))]
    public double? ChancesCreated { get; set; }

    [JsonPropertyName(GameConstants.PassCompletionPercentage), JsonConverter(typeof(StatValueJsonConverter))]
    public double? PassCompletionPercentage { get; set; }

    // Latest scout or coach report, only present when requested.
    [JsonPropertyName(ScoutingConstants.ReportDate)]
    public string? ReportDate { get; set; }

    [JsonPropertyName(ScoutingConstants.ReportScout)]
    public string? ReportScout { get; set; }

    [JsonPropertyName(ScoutingConstants.ReportAbility)]
    public string? ReportAbility { get; set; }

    [JsonPropertyName(ScoutingConstants.ReportPotential)]
    public string? ReportPotential { get; set; }

    [JsonPropertyName(ScoutingConstants.ReportProsCons)]
    public BridgeProsConsDto? ReportProsCons { get; set; }

    [JsonPropertyName(ScoutingConstants.ReportTransfer)]
    public BridgeTransferInfoDto? ReportTransfer { get; set; }

    [JsonPropertyName(GameConstants.CurrentAbility)]
    public int? CurrentAbility { get; set; }

    [JsonPropertyName(GameConstants.PotentialAbility)]
    public int? PotentialAbility { get; set; }

    /// <summary>Attribute range bounds keyed like "AttributeFinishing.AttributeMinValue".</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AttributeBounds { get; set; } = [];
}
