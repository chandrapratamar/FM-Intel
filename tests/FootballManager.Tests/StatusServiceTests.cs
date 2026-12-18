using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Status;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class StatusServiceTests
{
    private readonly IStatusGameClient _client = Substitute.For<IStatusGameClient>();

    [Fact]
    public async Task A_game_that_does_not_answer_is_reported_as_not_running()
    {
        _client.GetStatusAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("not running"));

        var status = (await new StatusService(_client).GetStatusAsync()).Value;

        Assert.False(status.IsGameRunning);
        Assert.False(status.IsSaveLoaded);
    }

    [Fact]
    public async Task A_running_game_is_passed_on()
    {
        _client.GetStatusAsync(Arg.Any<CancellationToken>())
            .Returns(new GameStatus { IsGameRunning = true, IsSaveLoaded = true, Club = "Chelsea" });

        var status = (await new StatusService(_client).GetStatusAsync()).Value;

        Assert.Equal("Chelsea", status.Club);
    }
}
