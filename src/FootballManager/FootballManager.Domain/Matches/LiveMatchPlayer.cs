namespace FootballManager.Domain.Matches;

/// <summary>One of the user's players in the match being played.</summary>
public class LiveMatchPlayer
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }

    /// <summary>His lineup slot (0-10, as the tactic numbers them); null once he has left the pitch.</summary>
    public int? Slot { get; set; }

    /// <summary>He has left the pitch: substituted, injured or sent off.</summary>
    public bool HasLeft { get; set; }

    /// <summary>When a substitute came on.</summary>
    public int? MinuteOn { get; set; }

    /// <summary>When he was taken off.</summary>
    public int? MinuteOff { get; set; }

    /// <summary>His condition as the match goes, 0-100.</summary>
    public int? Condition { get; set; }

    public bool YellowCard { get; set; }
    public bool RedCard { get; set; }
    public double? Rating { get; set; }
    public PlayerMatchStats? Stats { get; set; }
}
