namespace FootballManager.Domain.Players;

public class PlayerInjury
{
    /// <summary>E.g. "A tight groin".</summary>
    public string? Description { get; set; }

    /// <summary>How it happened, e.g. "Injured turning sharply".</summary>
    public string? Cause { get; set; }

    /// <summary>Where it happened, e.g. "Received in a training incident".</summary>
    public string? ReceivedIn { get; set; }

    public string? Date { get; set; }

    /// <summary>Days until the expected return, and the game's text, e.g. "Expected to return in 1 day".</summary>
    public int? ReturnDays { get; set; }

    public string? Return { get; set; }

    /// <summary>The Medical Centre's advice on minutes for the next match.</summary>
    public string? NextMatchAdvice { get; set; }

    public bool? IsRecurring { get; set; }
}
