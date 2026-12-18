using FootballManager.Domain.Messages;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's inbox in the running game, and answers its messages. Throws
/// <see cref="Exceptions.GameUnavailableException"/> when the game can't be reached.
/// </summary>
public interface IInboxGameClient
{
    /// <summary>
    /// The messages from <paramref name="skip"/> on, at most <paramref name="take"/>: the whole inbox, or only the
    /// unread messages. A forwarded article's text comes only with <paramref name="includeArticles"/>.
    /// </summary>
    Task<Inbox> GetInboxAsync(bool unreadOnly, int skip, int take, bool includeArticles, CancellationToken cancellationToken = default);

    /// <summary>The message with the answers the game offers in it, or null when the inbox has no message with that id.</summary>
    Task<MessageAnswers?> GetAnswersAsync(int messageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends one of the message's answers, by its number, as a click on it would. Throws
    /// <see cref="Exceptions.GameRejectedException"/> when the game refuses it, e.g. while a match is being played.
    /// </summary>
    Task SendAnswerAsync(int messageId, int answerNumber, CancellationToken cancellationToken = default);
}
