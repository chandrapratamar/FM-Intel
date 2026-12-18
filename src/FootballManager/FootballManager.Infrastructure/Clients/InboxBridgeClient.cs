using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Messages;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Messages;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's inbox through the plugin, a page at a time, as the portal lists it, and answers its messages as a
// click on one of their buttons does.
internal sealed class InboxBridgeClient(GameBridge bridge, GameVocabulary vocabulary) : IInboxGameClient
{
    public async Task<Inbox> GetInboxAsync(
        bool unreadOnly, int skip, int take, bool includeArticles, CancellationToken cancellationToken = default)
    {
        var list = unreadOnly
            ? BridgeQuery.FromHuman().List(InboxConstants.UnreadMessages)
            : BridgeQuery.FromHuman()
                .List(InboxConstants.Messages)
                .Context(InboxConstants.Tab, InboxConstants.AllMessagesTab)
                .Context(InboxConstants.SearchText, string.Empty);

        var paths = includeArticles ? [.. InboxConstants.MessageProperties, InboxConstants.Article] : InboxConstants.MessageProperties;

        // A message without a sender (a news round-up) or a source (one not forwarded) leaves those out.
        var messages = bridge.GetListAsync<BridgeInboxMessageDto>(
            list.WithHumanAndTeam().Skip(skip).Take(take).Props(paths), cancellationToken, gapsExpected: true);
        var unread = bridge.GetRecordAsync<BridgeUnreadCountDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props([InboxConstants.UnreadCount]), cancellationToken);

        await Task.WhenAll(messages, unread);

        var page = await messages;

        return new Inbox
        {
            Total = page.Total ?? page.Count,
            Unread = (await unread).Values.Unread,
            Messages = page.Items.Select(message => message.Values).ToList().Adapt<List<InboxMessage>>()
        };
    }

    public async Task<MessageAnswers?> GetAnswersAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var replyEvent = vocabulary.NativeEventAsync(InboxConstants.ReplyEvent, cancellationToken);
        BridgeRecordDto<BridgeMessageAnswersDto> message;

        try
        {
            message = await ReadMessageAsync(messageId, cancellationToken);

            // A busy game can leave a read pending; read once more before giving up.
            if (message.Pending is { Count: > 0 })
            {
                message = await ReadMessageAsync(messageId, cancellationToken);
            }
        }
        catch (GameRejectedException)
        {
            // The plugin refuses a path through a list item it doesn't find: the inbox has no message with that id.
            return null;
        }

        // Never taken for a message without answers: the answers are read again just before one is sent.
        if (message.Pending is { Count: > 0 })
        {
            throw new GameUnavailableException("The game didn't answer in time; try again.");
        }

        return message.Values.BuildAdapter()
            .AddParameters(MappingConfig.ReplyEventParameter, await replyEvent ?? 0)
            .AdaptToType<MessageAnswers>();
    }

    // The game's own values go in, read from the message's conversation when the event is built: the sender and the
    // response ids and payload of the button, as a click sends them.
    public async Task SendAnswerAsync(int messageId, int answerNumber, CancellationToken cancellationToken = default)
    {
        var button = $"@{InboxConstants.ConversationAnswers}[{(answerNumber - 1).ToString(CultureInfo.InvariantCulture)}]";
        var reply = new Dictionary<string, string>
        {
            ["$type"] = "Record",
            [InboxConstants.ReplySender] = $"@{InboxConstants.ConversationPartner}"
        };

        foreach (var field in InboxConstants.ReplyFields)
        {
            reply[field] = $"{button}.{field}";
        }

        await bridge.WriteAsync<JsonElement>(
            OnMessage(messageId, InboxConstants.Conversation).ToWrite("/native",
                ("event", InboxConstants.ReplyEvent), ("data", JsonSerializer.Serialize(reply)), ("template", "none")),
            cancellationToken);
    }

    private Task<BridgeRecordDto<BridgeMessageAnswersDto>> ReadMessageAsync(int messageId, CancellationToken cancellationToken)
    {
        return bridge.GetRecordAsync<BridgeMessageAnswersDto>(
            OnMessage(messageId).Props(InboxConstants.AnswerProperties), cancellationToken, rejectionThrows: true);
    }

    // A message by its id in the whole inbox, or a record under it.
    private static BridgeQuery OnMessage(int messageId, string? under = null)
    {
        var path = InboxConstants.MessageWithId(messageId) + (under is null ? string.Empty : $".{under}");

        return BridgeQuery.FromHuman()
            .Base(path)
            .Context(InboxConstants.Tab, InboxConstants.AllMessagesTab)
            .Context(InboxConstants.SearchText, string.Empty)
            .WithHumanAndTeam();
    }
}
