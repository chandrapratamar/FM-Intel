using FootballManager.Api.Responses.Fitness;
using FootballManager.Api.Responses.Scouting;

namespace FootballManager.Api.Responses.Players;

/// <summary>
/// A single player's profile, respecting FM's fog of war: unscouted players omit masked attributes, footedness,
/// traits and scout report while keeping public bio, career totals, season stats and contract summary.
/// </summary>
public class PlayerProfileResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? DateOfBirth { get; set; }
    public int? HeightCm { get; set; }
    public string? Club { get; set; }
    public int? ClubId { get; set; }

    /// <summary>Only sent when the player belongs to the user's first-team squad (including trialists).</summary>
    public bool? IsOwnClub { get; set; }

    public string? Nation { get; set; }
    public string? Nationalities { get; set; }
    public string? HomeGrown { get; set; }
    public string? Positions { get; set; }
    public string? NaturalPosition { get; set; }
    public PlayerFootednessResponse? Footedness { get; set; }
    public string? Personality { get; set; }
    public string? MediaDescription { get; set; }
    public string? MediaHandling { get; set; }
    public List<PlayerTraitResponse>? Traits { get; set; }

    public int? InternationalCaps { get; set; }
    public int? InternationalGoals { get; set; }
    public int? CareerAppearances { get; set; }
    public int? CareerGoals { get; set; }
    public int? CareerLeagueAppearances { get; set; }
    public int? CareerLeagueGoals { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsInjured { get; set; }
    public double? AverageRating { get; set; }
    public PlayerInjuryResponse? Injury { get; set; }
    public string? LoanStatus { get; set; }
    public int? InterestedClubsCount { get; set; }
    public int? ActiveTransferOffersCount { get; set; }
    public string? TrialUntil { get; set; }
    public List<PlayerStatusResponse>? Statuses { get; set; }

    /// <summary>A position code, e.g. "DC".</summary>
    public string? BestPosition { get; set; }

    /// <summary>The game's English role keys.</summary>
    public string? BestRole { get; set; }
    public string? BestOutOfPossessionRole { get; set; }

    public int? Grade { get; set; }
    public string? GradeLabel { get; set; }
    public string? Recommendation { get; set; }
    public string? AbilityStars { get; set; }
    public string? PotentialStars { get; set; }

    /// <summary>"5/5", with the game's name for it.</summary>
    public string? KnowledgeLevel { get; set; }
    public string? Knowledge { get; set; }

    public string? ScoutedValue { get; set; }
    public string? ScoutedWage { get; set; }
    public string? StrongestArea { get; set; }
    public string? WeakestArea { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsShortlisted { get; set; }
    public bool? IsBeingScouted { get; set; }
    public int? DaysSinceLastScouted { get; set; }

    public PlayerSeasonStatsResponse? SeasonStats { get; set; }
    public PlayerContractResponse? Contract { get; set; }
    public SquadStatusResponse? SquadStatus { get; set; }
    public PlayerLoanResponse? Loan { get; set; }
    public List<PlayerPromiseResponse>? Promises { get; set; }

    /// <summary>Category ("technical", "mental", ...) to attribute name to value: "12", "11-14" or null if masked.</summary>
    public Dictionary<string, Dictionary<string, string?>>? Attributes { get; set; }

    public ScoutReportResponse? Report { get; set; }
    public int? CurrentAbility { get; set; }
    public int? PotentialAbility { get; set; }

    /// <summary>Only sent when true: hidden data was requested without the In-Game Editor.</summary>
    public bool? HiddenDataMasked { get; set; }
}
