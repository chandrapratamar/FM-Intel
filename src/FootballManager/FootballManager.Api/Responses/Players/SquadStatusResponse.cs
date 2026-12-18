namespace FootballManager.Api.Responses.Players;

/// <summary>A player's squad status, in the game's language.</summary>
public class SquadStatusResponse
{
    /// <summary>The playing time his contract agrees.</summary>
    public string? Agreed { get; set; }

    /// <summary>The playing time agreed for a later season, when the contract sets one.</summary>
    public string? Future { get; set; }

    /// <summary>The playing time he's getting.</summary>
    public string? Actual { get; set; }

    /// <summary>The game's comparison of the two.</summary>
    public string? ComparedWithAgreed { get; set; }
}
