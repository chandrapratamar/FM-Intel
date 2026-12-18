namespace FootballManager.Domain.Players;

public class PlayerFitness
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>Condition in percent, and the game's word for it (e.g. "Peak").</summary>
    public int? Condition { get; set; }

    public string? ConditionLabel { get; set; }

    /// <summary>Match sharpness in percent, and the game's word for it (e.g. "Sharp").</summary>
    public int? Sharpness { get; set; }

    public string? SharpnessLabel { get; set; }

    /// <summary>The game's fatigue number: the higher, the more tired. It runs below zero (e.g. -500 to -167).</summary>
    public int? Fatigue { get; set; }

    /// <summary>Recent matches and minutes, e.g. "3 matches (237/270 minutes) in last 14 days".</summary>
    public string? MatchLoad { get; set; }

    /// <summary>The Medical Centre's overall injury risk number: the higher, the riskier.</summary>
    public int? InjuryRisk { get; set; }

    /// <summary>The main factor behind the risk, e.g. "Match fatigue", "Recent injury".</summary>
    public string? InjuryRiskReason { get; set; }

    /// <summary>The Medical Centre's one-line assessment.</summary>
    public string? InjuryRiskNote { get; set; }

    /// <summary>The current injury; null when the player is fit.</summary>
    public PlayerInjury? Injury { get; set; }
}
