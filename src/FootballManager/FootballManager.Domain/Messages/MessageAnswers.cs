namespace FootballManager.Domain.Messages;

/// <summary>A message of the user's inbox with the answers the game offers in it. Once answered, it offers none.</summary>
public class MessageAnswers
{
    public int MessageId { get; set; }

    /// <summary>"2026-11-21".</summary>
    public string? Date { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Sender { get; set; }
    public string? Body { get; set; }

    /// <summary>The game waits for an answer to it before it moves on to the next day.</summary>
    public bool MustReply { get; set; }

    public bool HasReplied { get; set; }

    /// <summary>What the game says came of the answer given, once there is one.</summary>
    public string? Reply { get; set; }

    public List<MessageAnswer> Answers { get; set; } = [];
}
