namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A wages screen row: one squad status's basic wages, as written in the screens' currency.</summary>
internal sealed class BridgeSquadStatusWagesDto
{
    /// <summary>The squad status, in the game's display language.</summary>
    public string? Name { get; set; }

    /// <summary>How many players have it.</summary>
    public int? Quantity { get; set; }

    public string? TotalBasicWage { get; set; }

    /// <summary>The total per week, in pounds.</summary>
    public long? TotalBasicWageValue { get; set; }

    public string? AverageBasicWage { get; set; }
    public string? HighestBasicWage { get; set; }
    public string? AdvisedMaxBasicWage { get; set; }
    public bool? IsOverWages { get; set; }
}
