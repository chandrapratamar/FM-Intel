namespace FootballManager.Api.Responses.Players;

/// <summary>A loan the player is on, in either direction.</summary>
public class PlayerLoanResponse
{
    /// <summary>The club that holds his contract.</summary>
    public string? FromClub { get; set; }

    /// <summary>The club he's on loan at.</summary>
    public string? ToClub { get; set; }

    /// <summary>True for a player loaned out, false for a player loaned in. Present when the squad read resolves the direction.</summary>
    public bool? IsOutgoing { get; set; }

    public string? StartDate { get; set; }
    public string? EndDate { get; set; }

    /// <summary>His wage during the loan.</summary>
    public string? Wage { get; set; }

    /// <summary>What the club he's on loan at pays of it.</summary>
    public string? WageContribution { get; set; }

    /// <summary>The fee paid each month he plays.</summary>
    public string? MonthlyFee { get; set; }

    /// <summary>The fee paid each month he isn't used.</summary>
    public string? UnusedMonthlyFee { get; set; }

    /// <summary>Recall, cup and other conditions; left out when there are none.</summary>
    public List<ContractTermResponse>? Terms { get; set; }

    /// <summary>An option or obligation to buy, his preferred position and role, ...; left out when there are none.</summary>
    public List<ContractTermResponse>? Options { get; set; }
}
