namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>The match's momentum graph; only its summary is read.</summary>
internal sealed class BridgeMomentumDto
{
    /// <summary>Who has been on top, in the game's display language.</summary>
    public string? PerformanceSummary { get; set; }
}
