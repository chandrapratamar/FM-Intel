namespace FootballManager.Api.Responses.Tactics;

/// <summary>Position, role and top-rated squad candidates for one slot in one phase.</summary>
public class PhaseDepthResponse
{
    public string? Position { get; set; }

    /// <summary>The role's key, the game's English identifier (e.g. "CentreForward"), when known.</summary>
    public string? RoleKey { get; set; }

    public string? Role { get; set; }
    public string? RoleShortName { get; set; }
    public List<DepthCandidateResponse> Candidates { get; set; } = [];
}
