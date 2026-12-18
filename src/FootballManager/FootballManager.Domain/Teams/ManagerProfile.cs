namespace FootballManager.Domain.Teams;

public class ManagerProfile
{
    public int? PersonId { get; set; }
    public string? Name { get; set; }
    public int? Age { get; set; }

    /// <summary>E.g. "Tactical".</summary>
    public string? CoachingStyle { get; set; }

    /// <summary>The style the manager most likely picks, e.g. "Control Possession".</summary>
    public string? LikelyStyle { get; set; }

    /// <summary>Preferred shapes, in the game's names (e.g. "5-2-2-1 DM AM").</summary>
    public string? PreferredFormation { get; set; }

    public string? SecondaryFormation { get; set; }
    public string? PreferredOutOfPossessionFormation { get; set; }
    public string? SecondaryOutOfPossessionFormation { get; set; }
    public string? PreferredAttackingFormation { get; set; }
    public string? PreferredDefensiveFormation { get; set; }

    /// <summary>E.g. "Balanced".</summary>
    public string? PreferredMentality { get; set; }

    /// <summary>E.g. "Spirited".</summary>
    public string? Personality { get; set; }

    /// <summary>The profile's "Tends to" list, e.g. "Use counter-attacks", "Delegates to a Set Piece Coach".</summary>
    public List<string> TendsTo { get; set; } = [];

    /// <summary>The profile's "Tends not to" list.</summary>
    public List<string> TendsNotTo { get; set; } = [];
}
