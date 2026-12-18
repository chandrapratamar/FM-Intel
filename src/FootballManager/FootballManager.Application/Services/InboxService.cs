using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Messages;

namespace FootballManager.Application.Services;

public interface IInboxService
{
    /// <summary>A page of the user's inbox, newest first.</summary>
    Task<Result<Inbox>> GetInboxAsync(
        bool unreadOnly = false, int? limit = null, int skip = 0, bool includeArticles = false, CancellationToken cancellationToken = default);

    /// <summary>A message with the answers the game offers in it.</summary>
    Task<Result<MessageAnswers>> GetAnswersAsync(int messageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Picks one of a message's answers, by its number: checks it can be sent, and sends it to the game only when
    /// <paramref name="apply"/> is set.
    /// </summary>
    Task<Result<AnsweredMessage>> AnswerAsync(int messageId, int answer, bool apply, CancellationToken cancellationToken = default);
}

public class InboxService(IInboxGameClient gameClient) : IInboxService
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 100;

    // The message shows the answer as given a frame or more after it's sent.
    private const int ReplyChecks = 5;
    private static readonly TimeSpan ReplyPoll = TimeSpan.FromMilliseconds(300);

    public async Task<Result<Inbox>> GetInboxAsync(
        bool unreadOnly = false, int? limit = null, int skip = 0, bool includeArticles = false, CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > MaxLimit)
        {
            return Result.Fail<Inbox>(new ValidationError("limit", [$"The limit runs 1 to {MaxLimit}."]));
        }

        if (skip < 0)
        {
            return Result.Fail<Inbox>(new ValidationError("skip", ["Skip can't be negative."]));
        }

        try
        {
            return Result.Ok(await gameClient.GetInboxAsync(unreadOnly, skip, limit ?? DefaultLimit, includeArticles, cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<Inbox>(new GameUnavailableError(exception.Message));
        }
    }

    public async Task<Result<MessageAnswers>> GetAnswersAsync(int messageId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await gameClient.GetAnswersAsync(messageId, cancellationToken) is { } message
                ? Result.Ok(message)
                : Result.Fail<MessageAnswers>(new EntityDoesNotExistError());
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<MessageAnswers>(new GameUnavailableError(exception.Message));
        }
    }

    // Only an answer the game sends as the message's reply goes from here: one that opens a screen needs the user there.
    public async Task<Result<AnsweredMessage>> AnswerAsync(
        int messageId, int answer, bool apply, CancellationToken cancellationToken = default)
    {
        try
        {
            if (await gameClient.GetAnswersAsync(messageId, cancellationToken) is not { } message)
            {
                return Result.Fail<AnsweredMessage>(new EntityDoesNotExistError());
            }

            if (Refusal(message, answer) is { } refusal)
            {
                return Result.Fail<AnsweredMessage>(new ValidationError("answer", [refusal]));
            }

            var answered = new AnsweredMessage
            {
                Applied = apply,
                MessageId = message.MessageId,
                Date = message.Date,
                Title = message.Title,
                Sender = message.Sender,
                Body = message.Body,
                Answer = message.Answers.Single(offered => offered.Number == answer)
            };

            if (!apply)
            {
                return Result.Ok(answered);
            }

            await gameClient.SendAnswerAsync(messageId, answer, cancellationToken);

            for (var check = 0; check < ReplyChecks && !answered.HasReplied; check++)
            {
                await Task.Delay(ReplyPoll, cancellationToken);

                // Sent is sent: a read the game is too busy to answer only leaves the reply unread.
                try
                {
                    if (await gameClient.GetAnswersAsync(messageId, cancellationToken) is { HasReplied: true } after)
                    {
                        answered.HasReplied = true;
                        answered.Reply = after.Reply;
                    }
                }
                catch (GameUnavailableException)
                {
                }
            }

            return Result.Ok(answered);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<AnsweredMessage>(new GameUnavailableError(exception.Message));
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<AnsweredMessage>(new ValidationError("game", [exception.Message]));
        }
    }

    private static string? Refusal(MessageAnswers message, int answer)
    {
        if (message.Answers.Count == 0)
        {
            return message.HasReplied
                ? $"The message has been answered already{(message.Reply is { } reply ? $": {reply}" : ".")}"
                : "The message offers no answers.";
        }

        if (message.Answers.FirstOrDefault(offered => offered.Number == answer) is not { } chosen)
        {
            return $"The message has no answer {answer}; its answers are {string.Join(", ", message.Answers.Select(offered => offered.Number))}.";
        }

        if (chosen.IsDisabled)
        {
            return $"The game doesn't offer answer {answer} right now.";
        }

        return chosen.Kind switch
        {
            AnswerKind.Reply => null,
            AnswerKind.OpensScreen =>
                $"Answer {answer} opens one of the game's screens; it answers nothing from here. The user can open it in the game.",
            _ => $"Answer {answer} raises something in the game that isn't sent from here."
        };
    }
}
