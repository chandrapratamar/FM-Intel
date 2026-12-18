using FootballManager.Domain.Scouting;
using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Players;

/// <summary>
/// A single player's profile as the user's club sees him: always respecting FM's fog of war so unscouted players keep
/// masked attributes, footedness, traits and scout report hidden while public bio, career totals, season stats and
/// contract summary remain visible. Own-club players also include full contract details, squad status and promises.
/// </summary>
public class PlayerProfile
{
    /// <summary>FM's unique id for the person, stable for the lifetime of the save.</summary>
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? DateOfBirth { get; set; }

    /// <summary>Height in centimetres.</summary>
    public int? HeightCm { get; set; }

    public string? Club { get; set; }
    public int? ClubId { get; set; }
    public bool IsOwnClub { get; set; }
    public string? Nation { get; set; }
    public string? Nationalities { get; set; }
    public string? HomeGrown { get; set; }

    /// <summary>Positions as FM abbreviates them, e.g. "D (C)".</summary>
    public string? Positions { get; set; }

    /// <summary>His natural position code in the game's display language.</summary>
    public string? NaturalPosition { get; set; }

    /// <summary>Known foot preference and 1-20 foot strengths; null when masked by scouting.</summary>
    public PlayerFootedness? Footedness { get; set; }

    public string? Personality { get; set; }
    public string? MediaDescription { get; set; }
    public string? MediaHandling { get; set; }

    /// <summary>Known player traits (preferred moves); empty when none or masked.</summary>
    public List<PlayerTrait> Traits { get; set; } = [];

    public int? InternationalCaps { get; set; }
    public int? InternationalGoals { get; set; }
    public int? CareerAppearances { get; set; }
    public int? CareerGoals { get; set; }
    public int? CareerLeagueAppearances { get; set; }
    public int? CareerLeagueGoals { get; set; }

    public bool IsInjured { get; set; }

    /// <summary>Average match rating this season; null without appearances.</summary>
    public double? AverageRating { get; set; }

    public PlayerInjury? Injury { get; set; }
    public string? LoanStatus { get; set; }
    public int? InterestedClubsCount { get; set; }
    public int? ActiveTransferOffersCount { get; set; }

    /// <summary>For a player on trial at the club: yyyy-MM-dd when his trial ends.</summary>
    public string? TrialUntil { get; set; }

    public List<PlayerStatus> Statuses { get; set; } = [];

    /// <summary>The position the club's staff or scouts rate him best in.</summary>
    public TacticalPosition? BestPosition { get; set; }

    /// <summary>Best role key with the ball (e.g. "BallPlayingCentreBack").</summary>
    public string? BestRole { get; set; }

    /// <summary>Best role key without the ball.</summary>
    public string? BestOutOfPossessionRole { get; set; }

    /// <summary>The scouts' grade, 0 ("needs watching") to 12 ("priority").</summary>
    public int? Grade { get; set; }
    public string? GradeLabel { get; set; }
    public string? Recommendation { get; set; }
    public Rating? AbilityStars { get; set; }
    public Rating? PotentialStars { get; set; }
    public int? KnowledgeLevel { get; set; }
    public int? KnowledgeMax { get; set; }
    public string? Knowledge { get; set; }
    public string? ScoutedValue { get; set; }
    public string? ScoutedWage { get; set; }
    public string? StrongestArea { get; set; }
    public string? WeakestArea { get; set; }
    public bool IsShortlisted { get; set; }
    public bool IsBeingScouted { get; set; }
    public int? DaysSinceLastScouted { get; set; }

    public PlayerSeasonStats? SeasonStats { get; set; }
    public PlayerContract? Contract { get; set; }
    public SquadStatus? SquadStatus { get; set; }
    public PlayerLoan? Loan { get; set; }
    public List<PlayerPromise> Promises { get; set; } = [];
    public List<PlayerAttribute> Attributes { get; set; } = [];
    public ScoutReport? Report { get; set; }

    /// <summary>Hidden. Only requested when the user agreed to see hidden data; null when masked.</summary>
    public int? CurrentAbility { get; set; }

    /// <summary>Hidden. Only requested when the user agreed to see hidden data; null when masked.</summary>
    public int? PotentialAbility { get; set; }

    public bool HiddenDataMasked { get; set; }

    public bool HasHiddenValues => CurrentAbility is not null
        || PotentialAbility is not null
        || Attributes.Any(a => a.Category == AttributeCategory.Hidden && a.IsKnown);
}
