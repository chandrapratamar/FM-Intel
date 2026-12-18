namespace FootballManager.Domain.Finances;

/// <summary>
/// A clause of a transfer the club made, as its transfer clauses screen shows it: a fee still paid in instalments, a
/// sell-on percentage, a fee due after so many appearances, a bonus, a buy-back. Text is in the game's language, the
/// amounts in the screens' currency.
/// </summary>
public class TransferClause
{
    public int? PlayerId { get; set; }

    /// <summary>The player the transfer was for, who may have left the club since.</summary>
    public required string Player { get; set; }

    /// <summary>As the game names it, e.g. "Instalments", "Sell-on clause", "Appearance fee".</summary>
    public required string Kind { get; set; }

    /// <summary>E.g. "8,87M € (every 6 months)", "10 %", "300K €".</summary>
    public string? Value { get; set; }

    /// <summary>For instalments: the payments still to make.</summary>
    public int? PaymentsLeft { get; set; }

    /// <summary>For instalments: the months until the last one.</summary>
    public int? MonthsLeft { get; set; }

    /// <summary>The club pays it (it bought the player); otherwise it's paid to the club.</summary>
    public bool IsPaidByClub { get; set; }

    /// <summary>The game's sentence on who owes what, and when, e.g. "Next payment: January 2031".</summary>
    public string? Details { get; set; }
}
