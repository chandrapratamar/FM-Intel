namespace FootballManager.Domain.Messages;

/// <summary>An answer picked for a message: checked in a dry run, sent to the game once applied.</summary>
public class AnsweredMessage
{
    public bool Applied { get; set; }
    public int MessageId { get; set; }

    /// <summary>The message's date, "2026-11-21".</summary>
    public string? Date { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Sender { get; set; }
    public string? Body { get; set; }
    public MessageAnswer Answer { get; set; } = new();

    /// <summary>Read back once sent: the game took the answer.</summary>
    public bool HasReplied { get; set; }

    /// <summary>What the game says came of it.</summary>
    public string? Reply { get; set; }
}
