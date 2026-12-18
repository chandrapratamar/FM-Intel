using System.Globalization;

namespace FootballManager.Infrastructure.Constants;

// The user's inbox, on the user's manager with the user's manager and team as contexts. The whole inbox is the
// portal's message list, which takes the tab shown and the text it's searched for (none).
internal static class InboxConstants
{
    public const string Messages = "HumanPortalFilteredMessages";
    public const string UnreadMessages = "HumanPortalUnreadMessages";
    public const string UnreadCount = "NumberUnreadMessages";

    public const string Tab = "PortalMessagesTab";
    public const int AllMessagesTab = 0;
    public const string SearchText = "StringType";

    // On a message.
    public const string Date = "Date";
    public const string Time = "NewsItemTimeSent";
    public const string Sender = "NewsPersonSender.Name";
    public const string Title = "NewsTitleString";
    public const string Subtitle = "HeadlineSubTitle";
    public const string Body = "NewsBodyString";
    public const string IsRead = "NewsItemHasBeenRead";
    public const string IsImportant = "NewsItemIsImportant";
    public const string IsPriority = "NewsItemIsPriority";
    public const string CanReply = "CanRespond";
    public const string HasReplied = "NewsHasResponded";
    public const string IsForwarded = "IsForwarded";
    public const string Source = "NewsMediaSource.Name";

    // A forwarded message attaches the article; any other attaches itself.
    public const string Article = "AttachmentsNewsItem.NewsBodyString";

    // What the game says came of the answer given.
    public const string Reply = "LatestResponseString";

    // A message's answers are the buttons of its conversation with the sender (its SpeakTo record). The game won't
    // move on to the next day while one of its messages has a required answer pending.
    public const string Conversation = "SpeakTo";
    public const string ConversationAnswers = "Actions.ActionsForButtonsList";
    public const string ConversationPartner = "Actions.PrimaryNpcWithActions.NPC";
    public const string Answers = Conversation + "." + ConversationAnswers;
    public const string MustReply = Conversation + ".Actions.HasRequiredAction";

    // A click on an answer raises the native event its button names; the ones that reply to the message name this
    // event, on the conversation, with the sender and the button's own response ids and payload as the record below.
    public const string ReplyEvent = "EventFmxNewsResponseAction";
    public const string NativeEvents = "FM.GamePlugin.InteropEventIDs";
    public static readonly string[] ReplyFields = ["ActionResponseId", "ActionResponseValue", "ActionID", "ActionProps", "ActionData"];
    public const string ReplySender = "NPC";

    public static readonly string[] MessageProperties =
    [
        GameConstants.UniqueId, Date, Time, Sender, Title, Subtitle, Body, IsRead, IsImportant, IsPriority, CanReply,
        HasReplied, MustReply, IsForwarded, Source
    ];

    public static readonly string[] AnswerProperties =
    [
        GameConstants.UniqueId, Date, Title, Sender, Body, HasReplied, Reply, MustReply, Answers
    ];

    /// <summary>The message with this id, in the whole inbox.</summary>
    public static string MessageWithId(int id)
    {
        return $"{Messages}[{GameConstants.UniqueId}={id.ToString(CultureInfo.InvariantCulture)}]";
    }
}
