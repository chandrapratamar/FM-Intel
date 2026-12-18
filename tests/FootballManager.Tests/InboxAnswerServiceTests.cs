using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Messages;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class InboxAnswerServiceTests
{
    private const int MessageId = 2808595;

    private readonly IInboxGameClient _game = Substitute.For<IInboxGameClient>();
    private readonly InboxService _inbox;

    public InboxAnswerServiceTests()
    {
        _inbox = new InboxService(_game);
    }

    [Fact]
    public async Task A_dry_run_checks_the_answer_and_sends_nothing()
    {
        Holds(Message(Answer(1, AnswerKind.Reply)));

        var result = await _inbox.AnswerAsync(MessageId, 1, apply: false);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.Applied);
        await _game.DidNotReceiveWithAnyArgs().SendAnswerAsync(default, default);
    }

    [Fact]
    public async Task An_answer_that_opens_a_screen_is_not_sent()
    {
        Holds(Message(Answer(1, AnswerKind.Reply), Answer(2, AnswerKind.OpensScreen)));

        var result = await _inbox.AnswerAsync(MessageId, 2, apply: true);

        Assert.True(result.HasError<ValidationError>());
        await _game.DidNotReceiveWithAnyArgs().SendAnswerAsync(default, default);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public async Task Only_an_answer_the_message_offers_can_be_picked(int answer)
    {
        Holds(Message(Answer(1, AnswerKind.Reply)));

        Assert.True((await _inbox.AnswerAsync(MessageId, answer, apply: true)).HasError<ValidationError>());
        await _game.DidNotReceiveWithAnyArgs().SendAnswerAsync(default, default);
    }

    [Fact]
    public async Task A_message_answered_already_says_what_came_of_it()
    {
        var answered = Message();
        answered.HasReplied = true;
        answered.Reply = "Les dirigeants ont confirmé leur liste de joueurs.";
        Holds(answered);

        var result = await _inbox.AnswerAsync(MessageId, 1, apply: true);

        var error = Assert.Single(result.Errors.OfType<ValidationError>());
        Assert.Contains(answered.Reply, error.ErrorMessages.Single());
    }

    [Fact]
    public async Task Applying_sends_the_answer_and_reads_back_what_came_of_it()
    {
        var after = Message();
        after.HasReplied = true;
        after.Reply = "Les dirigeants ont confirmé leur liste de joueurs.";
        _game.GetAnswersAsync(MessageId, Arg.Any<CancellationToken>()).Returns(Message(Answer(1, AnswerKind.Reply)), after);

        var result = await _inbox.AnswerAsync(MessageId, 1, apply: true);

        await _game.Received(1).SendAnswerAsync(MessageId, 1, Arg.Any<CancellationToken>());
        Assert.True(result.Value is { Applied: true, HasReplied: true });
        Assert.Equal(after.Reply, result.Value.Reply);
    }

    [Fact]
    public async Task An_answer_sent_stays_sent_when_the_game_is_too_busy_to_read_back()
    {
        _game.GetAnswersAsync(MessageId, Arg.Any<CancellationToken>()).Returns(
            _ => Message(Answer(1, AnswerKind.Reply)),
            _ => throw new GameUnavailableException("The game didn't answer in time; try again."));

        var result = await _inbox.AnswerAsync(MessageId, 1, apply: true);

        await _game.Received(1).SendAnswerAsync(MessageId, 1, Arg.Any<CancellationToken>());
        Assert.True(result.Value is { Applied: true, HasReplied: false });
    }

    [Fact]
    public async Task A_message_the_inbox_doesnt_hold_is_not_found()
    {
        _game.GetAnswersAsync(MessageId, Arg.Any<CancellationToken>()).Returns((MessageAnswers?)null);

        Assert.True((await _inbox.AnswerAsync(MessageId, 1, apply: false)).HasError<EntityDoesNotExistError>());
    }

    [Fact]
    public async Task The_game_refusing_the_answer_is_said_as_such()
    {
        Holds(Message(Answer(1, AnswerKind.Reply)));
        _game.SendAnswerAsync(MessageId, 1, Arg.Any<CancellationToken>())
            .ThrowsAsync(new GameRejectedException("A match is being played; writes are refused until it's over."));

        var result = await _inbox.AnswerAsync(MessageId, 1, apply: true);

        Assert.Contains("match is being played", Assert.Single(result.Errors.OfType<ValidationError>()).ErrorMessages.Single());
    }

    private void Holds(MessageAnswers message)
    {
        _game.GetAnswersAsync(MessageId, Arg.Any<CancellationToken>()).Returns(message);
    }

    private static MessageAnswers Message(params MessageAnswer[] answers)
    {
        return new MessageAnswers { MessageId = MessageId, Title = "Fin des transferts", Sender = "Jack Bathers", Answers = [.. answers] };
    }

    private static MessageAnswer Answer(int number, AnswerKind kind)
    {
        return new MessageAnswer { Number = number, Text = $"Réponse {number}", Kind = kind };
    }
}
