namespace FootballManager.Domain.Teams;

public class PerformanceArea
{
    /// <summary>The game's graph name, e.g. "General Performance".</summary>
    public string Area { get; set; } = string.Empty;

    /// <summary>The game's text, e.g. "...above average statistically. Concedes far fewer goals...".</summary>
    public string? Summary { get; set; }

    public string? TimeFrame { get; set; }
    public List<DataHubStat> Stats { get; set; } = [];
}
