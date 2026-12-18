namespace FootballManager.Domain.Teams;

/// <summary>A player of the expected line-up. Roles and duties are the game's keys (e.g. "InsideForward", "Attack").</summary>
public class ExpectedPlayer
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>Position code, e.g. "AMR".</summary>
    public string? Position { get; set; }

    public string? Role { get; set; }
    public string? Duty { get; set; }
    public string? OutOfPossessionPosition { get; set; }
    public string? OutOfPossessionRole { get; set; }
    public string? OutOfPossessionDuty { get; set; }
}
