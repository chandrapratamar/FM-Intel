namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A line of a contract's bonuses or clauses, or of a loan's terms, as the contract screen lists it (an "add-on").</summary>
internal sealed class BridgeContractTermDto
{
    public string? AddOnNameString { get; set; }

    /// <summary>Empty for a term that is only a condition.</summary>
    public string? AddOnValueString { get; set; }

    public string? AddOnAdditionalInfoString { get; set; }

    /// <summary>Shown greyed out: it no longer applies.</summary>
    public bool? IsDisabled { get; set; }
}
