namespace FootballManager.Api.Responses.Matches;

public class LiveMatchPlayerResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>His lineup slot (0-10); left out once he has left the pitch.</summary>
    public int? Slot { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? HasLeft { get; set; }

    public int? MinuteOn { get; set; }
    public int? MinuteOff { get; set; }

    /// <summary>His condition as the match goes, 0-100.</summary>
    public int? Condition { get; set; }

    public bool? YellowCard { get; set; }
    public bool? RedCard { get; set; }

    public double? Rating { get; set; }
    public PlayerMatchStatsResponse? Stats { get; set; }
}
