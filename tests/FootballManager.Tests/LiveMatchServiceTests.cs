using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Matches;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class LiveMatchServiceTests
{
    private readonly ILiveMatchGameClient _live = Substitute.For<ILiveMatchGameClient>();
    private readonly MatchesService _matches;

    public LiveMatchServiceTests()
    {
        _matches = new MatchesService(Substitute.For<IMatchesGameClient>(), _live);
    }

    [Fact]
    public async Task No_match_being_played_is_not_found()
    {
        _live.GetLiveMatchAsync(Arg.Any<CancellationToken>()).Returns((LiveMatch?)null);

        Assert.True((await _matches.GetLiveMatchAsync()).HasError<EntityDoesNotExistError>());
    }

    [Fact]
    public async Task The_match_being_played_comes_as_it_stands()
    {
        _live.GetLiveMatchAsync(Arg.Any<CancellationToken>()).Returns(new LiveMatch { Opponent = "Llanelli Town", Clock = "49:25", GoalsFor = 2 });

        var result = await _matches.GetLiveMatchAsync();

        Assert.True(result.Value is { Opponent: "Llanelli Town", Clock: "49:25", GoalsFor: 2 });
    }

    [Fact]
    public async Task A_game_that_doesnt_answer_is_said_as_such()
    {
        _live.GetLiveMatchAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("closed"));

        Assert.True((await _matches.GetLiveMatchAsync()).HasError<GameUnavailableError>());
    }
}
