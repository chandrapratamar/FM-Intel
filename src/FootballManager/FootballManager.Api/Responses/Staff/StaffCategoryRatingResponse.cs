namespace FootballManager.Api.Responses.Staff;

/// <summary>A coach's star rating (0-20 scale) in one assigned training category.</summary>
public class StaffCategoryRatingResponse
{
    public required string Category { get; set; }

    /// <summary>0-20, the game's stars (20 = five).</summary>
    public string? Rating { get; set; }
}
