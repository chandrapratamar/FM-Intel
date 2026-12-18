namespace FootballManager.Domain.Tactics;

/// <summary>A player instruction a lineup slot holds in one phase, e.g. PassingRisk: TakeMoreRisks.</summary>
public class PlayerInstruction
{
    /// <summary>The group's key (e.g. "PassingRisk"), as tactic edits take it.</summary>
    public required string Group { get; set; }

    /// <summary>The option's key (e.g. "TakeMoreRisks"), as tactic edits take it.</summary>
    public required string Key { get; set; }

    /// <summary>The option's label, in the game's display language.</summary>
    public string? Label { get; set; }

    /// <summary>Set by the slot's role or position (a playmaker takes more risks): only a role change changes it.</summary>
    public bool Locked { get; set; }
}
