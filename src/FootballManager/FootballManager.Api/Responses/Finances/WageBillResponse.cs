namespace FootballManager.Api.Responses.Finances;

/// <summary>Wages against the budget: per week in pounds, and as the game writes them in the screens' currency.</summary>
public class WageBillResponse
{
    public long? WeeklyBudget { get; set; }
    public long? WeeklySpending { get; set; }
    public long? WeeklyCommitted { get; set; }
    public long? WeeklyRemaining { get; set; }
    public double? BudgetUsedPercentage { get; set; }
    public string? Budget { get; set; }
    public string? Spending { get; set; }
    public string? Committed { get; set; }
    public string? NextSeasonBudget { get; set; }

    /// <summary>Left out when no squad status has a player.</summary>
    public List<SquadStatusWagesResponse>? BySquadStatus { get; set; }
}
