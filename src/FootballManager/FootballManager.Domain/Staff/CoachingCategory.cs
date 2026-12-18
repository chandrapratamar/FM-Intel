using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Staff;

/// <summary>A training coaching category with its best star rating (0-20 scale), workload and assigned coaches.</summary>
public class CoachingCategory
{
    public required string Category { get; set; }

    /// <summary>0-20, the game's stars (20 = five), from the best coach assigned to this category.</summary>
    public Rating? Rating { get; set; }

    public CoachingWorkload Workload { get; set; }
    public List<CategoryCoach> Coaches { get; set; } = [];
}
