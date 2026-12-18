namespace FootballManager.Api.Responses.Players;

/// <summary>A bonus, clause or loan term, as the contract screen lists it, in the game's language.</summary>
public class ContractTermResponse
{
    public required string Name { get; set; }

    /// <summary>Left out for a term that is only a condition.</summary>
    public string? Value { get; set; }

    /// <summary>What triggers it, when the game says.</summary>
    public string? Details { get; set; }

    /// <summary>True when it no longer applies (the game greys it out); left out otherwise.</summary>
    public bool? Inactive { get; set; }
}
