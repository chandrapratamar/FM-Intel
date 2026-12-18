namespace FootballManager.Domain.Teams;

/// <summary>One shape in one phase, most used first.</summary>
public class FormationUsage
{
    /// <summary>The game's shape name, e.g. "4-2-3-1 DM AM Wide".</summary>
    public string Formation { get; set; } = string.Empty;

    public int Minutes { get; set; }

    /// <summary>Share of the team's minutes in this phase, in percent.</summary>
    public double MinutesPercentage { get; set; }

    /// <summary>Matches started in this shape.</summary>
    public int Starts { get; set; }

    /// <summary>Chances for in possession, chances against out of possession.</summary>
    public int Chances { get; set; }

    /// <summary>Minutes per chance; null when there was no chance.</summary>
    public int? MinutesPerChance { get; set; }
}
