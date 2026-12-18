namespace FootballManager.Domain.Messages;

/// <summary>One of the answers a message offers, as the game labels it (in its display language).</summary>
public class MessageAnswer
{
    /// <summary>Its place among the message's answers, from 1, in the game's order.</summary>
    public int Number { get; set; }

    public string Text { get; set; } = string.Empty;

    /// <summary>What the game adds under it, when it does.</summary>
    public string? Description { get; set; }

    public AnswerKind Kind { get; set; }

    /// <summary>The question the game asks before sending it, e.g. before handing a duty over to a member of staff.</summary>
    public string? Confirmation { get; set; }

    public bool IsDisabled { get; set; }

    /// <summary>The game recommends it.</summary>
    public bool IsRecommended { get; set; }
}
