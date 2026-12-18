using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Matches;
using NSubstitute;

namespace FootballManager.Tests;

public sealed class MatchControlsServiceTests
{
    private readonly IMatchControlsGameClient _game = Substitute.For<IMatchControlsGameClient>();
    private MatchControlsService Service => new(_game);

    [Fact]
    public async Task No_live_match_is_not_found_for_both_reads()
    {
        _game.GetTweaksAsync(false, default).Returns(Task.FromResult<IReadOnlyList<MatchTweak>?>(null));
        _game.GetShoutsAsync(default).Returns(Task.FromResult<MatchShoutOptions?>(null));

        Assert.True((await Service.GetTweaksAsync(false, default)).HasError<EntityDoesNotExistError>());
        Assert.True((await Service.GetShoutsAsync(default)).HasError<EntityDoesNotExistError>());
    }

    [Theory]
    [InlineData(0, 123)]
    [InlineData(123, 0)]
    [InlineData(123, 123)]
    public async Task Invalid_substitution_ids_are_rejected_before_reading_the_game(int outgoing, int incoming)
    {
        var result = await Service.SubstituteAsync(outgoing, incoming, false, null, default);

        Assert.True(result.HasError<ValidationError>());
        Assert.Empty(_game.ReceivedCalls());
    }

    [Fact]
    public async Task An_apply_requires_the_match_key_from_the_dry_run()
    {
        var result = await Service.ChangeTweakAsync("GoLong", false, true, null, default);

        Assert.True(result.HasError<ValidationError>());
        Assert.Empty(_game.ReceivedCalls());
    }

    [Fact]
    public async Task Dry_run_requests_validation_and_preserves_the_game_plan()
    {
        _game.ApplyShoutAsync(8, null, false, null, default)
            .Returns(new MatchAction { MatchKey = "match", ShoutId = 8, DryRun = true, Outcome = "Planned" });

        var result = await Service.ApplyShoutAsync(8, null, false, null, default);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.DryRun);
        Assert.Equal("Planned", result.Value.Outcome);
        await _game.DidNotReceive().ApplyShoutAsync(8, null, true, Arg.Any<string?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("The active match changed.")]
    [InlineData("This Tactical Tweak is already active.")]
    [InlineData("This Tactical Tweak is unavailable.")]
    [InlineData("Use an identifier returned by the game.")]
    public async Task Native_validation_rejections_are_returned_to_the_client(string reason)
    {
        _game.ChangeTweakAsync("GoLong", false, true, "match", default)
            .Returns(Task.FromException<MatchAction>(new GameRejectedException(reason)));

        var result = await Service.ChangeTweakAsync("GoLong", false, true, "match", default);

        Assert.True(result.HasError<ValidationError>(error => error.ErrorMessages.Contains(reason)));
    }

    [Theory]
    [InlineData("Queued")]
    [InlineData("Completed")]
    [InlineData("Dispatched")]
    [InlineData("Unverified")]
    public async Task Substitution_keeps_the_observed_dispatch_outcome(string outcome)
    {
        _game.SubstituteAsync(123, 456, true, "match", default)
            .Returns(new MatchAction { MatchKey = "match", PlayerOutId = 123, PlayerInId = 456, Outcome = outcome });

        var result = await Service.SubstituteAsync(123, 456, true, "match", default);

        Assert.True(result.IsSuccess);
        Assert.Equal(outcome, result.Value.Outcome);
    }

    [Fact]
    public async Task Plugin_unavailability_is_not_a_completed_action()
    {
        _game.SubstituteAsync(123, 456, true, "match", default)
            .Returns(Task.FromException<MatchAction>(new GameUnavailableException("The dispatcher did not answer.")));

        var result = await Service.SubstituteAsync(123, 456, true, "match", default);

        Assert.True(result.HasError<GameUnavailableError>());
    }
}
