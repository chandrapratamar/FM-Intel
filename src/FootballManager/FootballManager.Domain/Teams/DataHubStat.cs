namespace FootballManager.Domain.Teams;

public class DataHubStat
{
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public double? Value { get; set; }

    /// <summary>The value the game compares against: the league average.</summary>
    public double? Average { get; set; }

    /// <summary>The lowest and highest values in the comparison.</summary>
    public double? Min { get; set; }

    public double? Max { get; set; }

    /// <summary>True when a lower value is better, e.g. goals conceded.</summary>
    public bool LowerIsBetter { get; set; }
}
