namespace FootballManager.Domain.Finances;

/// <summary>
/// The basic wages of the players of one squad status ("Key player", "Rotation player", ...), as the wages screen
/// writes them in the screens' currency, with the most the game advises paying a player of that status.
/// </summary>
public class SquadStatusWages
{
    public required string SquadStatus { get; set; }
    public int Players { get; set; }

    /// <summary>Their wages together, per week in pounds.</summary>
    public long? WeeklyTotal { get; set; }

    public string? Total { get; set; }
    public string? Average { get; set; }
    public string? Highest { get; set; }

    /// <summary>The game's advice: the most to pay one player of this status.</summary>
    public string? AdvisedMaximum { get; set; }

    /// <summary>Set when the game flags these wages as over what the club should pay.</summary>
    public bool IsOverWages { get; set; }
}
