using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Staff;

/// <summary>A coach's star rating (0-20 scale) in one assigned training category.</summary>
public class StaffCategoryRating
{
    public required string Category { get; set; }
    public Rating? Rating { get; set; }
}
