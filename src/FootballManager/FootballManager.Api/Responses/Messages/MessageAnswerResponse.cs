using FootballManager.Domain.Messages;

namespace FootballManager.Api.Responses.Messages;

public class MessageAnswerResponse
{
    public int Number { get; set; }
    public required string Text { get; set; }
    public string? Description { get; set; }

    /// <summary>Reply: answer_message sends it. OpensScreen: it opens one of the game's screens. Other: not sent from here.</summary>
    public AnswerKind Kind { get; set; }

    /// <summary>The question the game asks before sending it.</summary>
    public string? Confirmation { get; set; }

    /// <summary>Only sent when true.</summary>
    public bool? IsDisabled { get; set; }
    public bool? IsRecommended { get; set; }
}
