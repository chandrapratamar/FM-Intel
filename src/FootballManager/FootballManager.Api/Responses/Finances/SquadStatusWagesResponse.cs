namespace FootballManager.Api.Responses.Finances;

/// <summary>One squad status's basic wages, with the most the game advises paying a player of that status.</summary>
public class SquadStatusWagesResponse
{
    public required string SquadStatus { get; set; }
    public int Players { get; set; }
    public long? WeeklyTotal { get; set; }
    public string? Total { get; set; }
    public string? Average { get; set; }
    public string? Highest { get; set; }
    public string? AdvisedMaximum { get; set; }

    /// <summary>Only when the game flags these wages; left out otherwise.</summary>
    public bool? IsOverWages { get; set; }
}
