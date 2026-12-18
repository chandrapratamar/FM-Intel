namespace FootballManager.Api.Responses.Messages;

public class AnsweredMessageResponse
{
    /// <summary>False for a dry run: nothing was sent.</summary>
    public bool Applied { get; set; }

    public int MessageId { get; set; }
    public string? Date { get; set; }
    public required string Title { get; set; }
    public string? Sender { get; set; }
    public string? Body { get; set; }
    public required MessageAnswerResponse Answer { get; set; }

    /// <summary>Read back once sent: the game took the answer.</summary>
    public bool? HasReplied { get; set; }

    /// <summary>What the game says came of it.</summary>
    public string? Reply { get; set; }
}
