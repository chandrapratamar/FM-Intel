namespace FootballManager.Domain.Tactics;

/// <summary>The position, role and best-rated candidates for one lineup slot in one phase.</summary>
public class PhaseDepth
{
    public TacticalPosition? Position { get; set; }

    /// <summary>The role's key, the game's English identifier (e.g. "CentreForward"), when known.</summary>
    public string? RoleKey { get; set; }

    public string? Role { get; set; }
    public string? RoleShortName { get; set; }
    public List<DepthCandidate> Candidates { get; set; } = [];
}
