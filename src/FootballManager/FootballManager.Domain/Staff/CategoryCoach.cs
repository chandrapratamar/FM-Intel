using FootballManager.Domain.Tactics;

namespace FootballManager.Domain.Staff;

/// <summary>One coach assigned to a training coaching category with their rating in it.</summary>
public class CategoryCoach
{
    public int StaffId { get; set; }
    public required string Name { get; set; }

    /// <summary>0-20, the game's stars (20 = five).</summary>
    public Rating? Rating { get; set; }
}
