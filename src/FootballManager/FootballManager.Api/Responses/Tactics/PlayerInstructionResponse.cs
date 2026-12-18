namespace FootballManager.Api.Responses.Tactics;

public class PlayerInstructionResponse
{
    /// <summary>The group's key (e.g. "PassingRisk"), as set_tactic takes it.</summary>
    public required string Group { get; set; }

    /// <summary>The option's key (e.g. "TakeMoreRisks"), as set_tactic takes it.</summary>
    public required string Key { get; set; }

    public string? Label { get; set; }

    /// <summary>Set by the role or position: only a role change changes it.</summary>
    public bool Locked { get; set; }
}
