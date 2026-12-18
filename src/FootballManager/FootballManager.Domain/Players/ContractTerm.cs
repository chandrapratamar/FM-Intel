namespace FootballManager.Domain.Players;

/// <summary>
/// A line of a contract's bonuses or clauses, or of a loan's terms, as the contract screen lists it. Text is in the
/// game's display language, e.g. "Release clause fee" with "156M €", or "Season goals bonus" with "2,5K €" and
/// "2,500 € after 5 league goals in the season".
/// </summary>
public class ContractTerm
{
    public required string Name { get; set; }

    /// <summary>Its amount or setting ("30 %", "BT (C)"); null for a term that is only a condition ("Can be recalled").</summary>
    public string? Value { get; set; }

    /// <summary>What triggers it, when the game says.</summary>
    public string? Details { get; set; }

    /// <summary>False when the game shows it greyed out: it no longer applies.</summary>
    public bool IsActive { get; set; } = true;
}
