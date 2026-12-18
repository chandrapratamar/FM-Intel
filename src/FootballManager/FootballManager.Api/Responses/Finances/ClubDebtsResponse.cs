namespace FootballManager.Api.Responses.Finances;

/// <summary>What the club owes, in pounds.</summary>
public class ClubDebtsResponse
{
    public long? Total { get; set; }
    public long? Net { get; set; }
    public long? TransferDebt { get; set; }

    /// <summary>Left out when the club has none.</summary>
    public List<ClubLoanResponse>? Loans { get; set; }

    /// <summary>Transfer fees paid in instalments, by the club or to it; left out when there are none.</summary>
    public List<TransferClauseResponse>? Instalments { get; set; }
}
