using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Messages;

/// <summary>A message with the buttons it shows to answer it.</summary>
internal sealed class BridgeMessageAnswersDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    [JsonPropertyName(InboxConstants.Date)]
    public string? Date { get; set; }

    [JsonPropertyName(InboxConstants.Title)]
    public string? Title { get; set; }

    [JsonPropertyName(InboxConstants.Sender)]
    public string? Sender { get; set; }

    [JsonPropertyName(InboxConstants.Body)]
    public string? Body { get; set; }

    [JsonPropertyName(InboxConstants.HasReplied)]
    public bool? HasReplied { get; set; }

    [JsonPropertyName(InboxConstants.Reply)]
    public string? Reply { get; set; }

    [JsonPropertyName(InboxConstants.MustReply)]
    public bool? MustReply { get; set; }

    [JsonPropertyName(InboxConstants.Answers)]
    public List<BridgeAnswerDto>? Answers { get; set; }
}
