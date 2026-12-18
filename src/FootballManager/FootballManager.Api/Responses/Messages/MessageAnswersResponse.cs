namespace FootballManager.Api.Responses.Messages;

public class MessageAnswersResponse
{
    public int MessageId { get; set; }
    public string? Date { get; set; }
    public required string Title { get; set; }
    public string? Sender { get; set; }
    public string? Body { get; set; }

    /// <summary>The game waits for an answer before it moves on to the next day. Only sent when true.</summary>
    public bool? MustReply { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? HasReplied { get; set; }

    /// <summary>What the game says came of the answer given.</summary>
    public string? Reply { get; set; }

    public List<MessageAnswerResponse> Answers { get; set; } = [];
}
