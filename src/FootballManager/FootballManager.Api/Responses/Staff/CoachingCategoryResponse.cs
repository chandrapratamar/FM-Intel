namespace FootballManager.Api.Responses.Staff;

/// <summary>A training coaching category with its best star rating (0-20 scale), workload and assigned coaches.</summary>
public class CoachingCategoryResponse
{
    public required string Category { get; set; }

    /// <summary>0-20, the game's stars (20 = five), from the best coach assigned to this category.</summary>
    public string? Rating { get; set; }

    public required string Workload { get; set; }
    public List<CategoryCoachResponse>? Coaches { get; set; }
}
