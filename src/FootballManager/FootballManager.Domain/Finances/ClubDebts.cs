namespace FootballManager.Domain.Finances;

/// <summary>What the club owes, in pounds: the total counts an overdrawn balance with the loans.</summary>
public class ClubDebts
{
    public long? Total { get; set; }
    public long? Net { get; set; }

    /// <summary>
    /// Transfer fees the club still has to pay other clubs, less what they still owe it: below zero when it's owed more
    /// than it owes.
    /// </summary>
    public long? TransferDebt { get; set; }

    public List<ClubLoan> Loans { get; set; } = [];

    /// <summary>Transfer fees paid in instalments, by the club or to it, with the payments left.</summary>
    public List<TransferClause> Instalments { get; set; } = [];
}
