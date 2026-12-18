using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class PlayerServiceTests
{
    private readonly IPlayerGameClient _client = Substitute.For<IPlayerGameClient>();
    private readonly PlayerService _service;

    public PlayerServiceTests()
    {
        _service = new PlayerService(_client);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Non_positive_player_id_returns_validation_error(int playerId)
    {
        var result = await _service.GetPlayerAsync(playerId);

        Assert.True(result.IsFailed);
        Assert.IsType<ValidationError>(result.Errors[0]);
        await _client.DidNotReceiveWithAnyArgs().GetPlayerAsync(default, default!, default, default, default, default);
    }

    [Fact]
    public async Task Missing_player_returns_validation_error_hinting_database_search()
    {
        _client.GetPlayerAsync(999, Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), false, true, true, Arg.Any<CancellationToken>())
            .Returns((PlayerProfile?)null);

        var result = await _service.GetPlayerAsync(999);

        Assert.True(result.IsFailed);
        var error = Assert.IsType<ValidationError>(result.Errors[0]);
        Assert.Contains("search_database", error.ErrorMessages.First());
    }

    [Fact]
    public async Task Requests_only_visible_attributes_unless_include_hidden_is_true()
    {
        _client.GetPlayerAsync(
                42,
                Arg.Is<IReadOnlyCollection<AttributeDefinition>>(a => a.All(attr => attr.Category != AttributeCategory.Hidden)),
                false,
                true,
                false,
                Arg.Any<CancellationToken>())
            .Returns(new PlayerProfile { Id = 42, Name = "Test Player" });

        var result = await _service.GetPlayerAsync(42, includeAttributes: true, includeStats: true, includeReport: false, includeHidden: false);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HiddenDataMasked);
    }

    [Fact]
    public async Task Flags_hidden_data_masked_when_game_masks_hidden_values()
    {
        _client.GetPlayerAsync(42, Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), true, false, false, Arg.Any<CancellationToken>())
            .Returns(new PlayerProfile { Id = 42, Name = "Masked Player", CurrentAbility = null, PotentialAbility = null });

        var result = await _service.GetPlayerAsync(42, includeAttributes: false, includeStats: false, includeReport: false, includeHidden: true);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.HiddenDataMasked);
    }

    [Fact]
    public async Task Does_not_flag_hidden_data_masked_when_hidden_ability_is_returned()
    {
        _client.GetPlayerAsync(42, Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), true, false, false, Arg.Any<CancellationToken>())
            .Returns(new PlayerProfile { Id = 42, Name = "Visible Player", CurrentAbility = 145, PotentialAbility = 160 });

        var result = await _service.GetPlayerAsync(42, includeAttributes: false, includeStats: false, includeReport: false, includeHidden: true);

        Assert.True(result.IsSuccess);
        Assert.False(result.Value.HiddenDataMasked);
    }

    [Fact]
    public async Task Game_unavailable_returns_game_unavailable_error()
    {
        _client.GetPlayerAsync(42, Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), false, true, true, Arg.Any<CancellationToken>())
            .ThrowsAsync(new GameUnavailableException("closed"));

        var result = await _service.GetPlayerAsync(42);

        Assert.True(result.IsFailed);
        Assert.IsType<GameUnavailableError>(result.Errors[0]);
    }
}
