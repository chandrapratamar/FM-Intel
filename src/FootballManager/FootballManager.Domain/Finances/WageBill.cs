namespace FootballManager.Domain.Finances;

/// <summary>
/// The club's wages against the board's budget: per week in pounds, and as the game writes them in the screens'
/// currency (per month in a game showing euros).
/// </summary>
public class WageBill
{
    public long? WeeklyBudget { get; set; }

    /// <summary>What the club pays now, bonuses included.</summary>
    public long? WeeklySpending { get; set; }

    /// <summary>What it has agreed to pay, contracts not yet started included.</summary>
    public long? WeeklyCommitted { get; set; }

    /// <summary>Budget left; below zero when the wages are over it.</summary>
    public long? WeeklyRemaining { get; set; }

    /// <summary>The share of the budget the wages take, in percent (over 100 when over budget).</summary>
    public double? BudgetUsedPercentage { get; set; }

    /// <summary>The game's text for the budget, e.g. "18 744 € p/m".</summary>
    public string? Budget { get; set; }

    public string? Spending { get; set; }
    public string? Committed { get; set; }

    /// <summary>Next season's wage budget as the game writes it, e.g. "Not yet announced".</summary>
    public string? NextSeasonBudget { get; set; }

    /// <summary>The wages paid per squad status, with the most the game advises paying a player of that status.</summary>
    public List<SquadStatusWages> BySquadStatus { get; set; } = [];
}
