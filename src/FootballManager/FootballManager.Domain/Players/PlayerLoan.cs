namespace FootballManager.Domain.Players;

/// <summary>A loan the player is on, in either direction, as its contract shows it. Text is in the game's display language.</summary>
public class PlayerLoan
{
    /// <summary>The club that holds his contract.</summary>
    public string? FromClub { get; set; }

    /// <summary>The club he's on loan at.</summary>
    public string? ToClub { get; set; }

    /// <summary>Whether the player is loaned away from the managed squad's club, if the direction is known.</summary>
    public bool? IsOutgoing { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? StartDate { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? EndDate { get; set; }

    /// <summary>His wage during the loan, with its period.</summary>
    public string? Wage { get; set; }

    /// <summary>What the club he's on loan at pays of it, e.g. "6,5K € p/m for the duration of the loan".</summary>
    public string? WageContribution { get; set; }

    /// <summary>The fee the club he's on loan at pays each month he plays.</summary>
    public string? MonthlyFee { get; set; }

    /// <summary>The fee it pays each month he isn't used, when the game sets one.</summary>
    public string? UnusedMonthlyFee { get; set; }

    /// <summary>The loan's clauses: whether he can be recalled, play in cups or against his club, ...</summary>
    public List<ContractTerm> Terms { get; set; } = [];

    /// <summary>Its options: an option or obligation to buy, his preferred position and role, ...</summary>
    public List<ContractTerm> Options { get; set; } = [];
}
