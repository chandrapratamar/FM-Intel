namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>One clause of a transfer, as the transfer clauses screen shows it. Text in the game's language.</summary>
internal sealed class BridgeTransferClauseDto
{
    /// <summary>The clause's kind, e.g. "Versements" (instalments), "Clause de revente" (sell-on).</summary>
    public string? ClauseDescriptionTitle { get; set; }

    /// <summary>Who owes what and when, over several lines.</summary>
    public string? ClauseDescriptionString { get; set; }

    /// <summary>E.g. "8,87M € (tous les 6 mois)", "10 %".</summary>
    public string? ClauseValueString { get; set; }

    /// <summary>Above 0 only for instalments still to pay.</summary>
    public int? ClauseNumberPaymentsLeft { get; set; }

    public int? ClauseNumberMonthsLeft { get; set; }

    /// <summary>The club whose clauses these are bought the player: it pays the clause.</summary>
    public bool? HumanIsBuying { get; set; }
}
