namespace FootballManager.Domain.Teams;

public class KeyFinding
{
    /// <summary>The game's graph name, e.g. "Defending - Defenders".</summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>Names the player or group, e.g. "Nikola Milenković is performing well above average...".</summary>
    public string? Summary { get; set; }

    public List<DataHubStat> Stats { get; set; } = [];
}
