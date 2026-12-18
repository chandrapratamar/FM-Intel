namespace FootballManager.Api.Responses.Finances;

/// <summary>A clause of one of the club's transfers; text in the game's language, amounts in the screens' currency.</summary>
public class TransferClauseResponse
{
    public int? PlayerId { get; set; }
    public required string Player { get; set; }

    /// <summary>As the game names it, e.g. "Instalments", "Sell-on clause".</summary>
    public required string Kind { get; set; }

    public string? Value { get; set; }

    /// <summary>For instalments: the payments still to make.</summary>
    public int? PaymentsLeft { get; set; }

    public int? MonthsLeft { get; set; }

    /// <summary>True when the club pays it, false when it's paid to the club.</summary>
    public bool IsPaidByClub { get; set; }

    /// <summary>Who owes what, and when the next payment is due.</summary>
    public string? Details { get; set; }
}
