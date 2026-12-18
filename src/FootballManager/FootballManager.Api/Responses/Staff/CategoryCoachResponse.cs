namespace FootballManager.Api.Responses.Staff;

/// <summary>One coach assigned to a training coaching category.</summary>
public class CategoryCoachResponse
{
    public int StaffId { get; set; }
    public required string Name { get; set; }

    /// <summary>0-20, the game's stars (20 = five).</summary>
    public string? Rating { get; set; }
}
