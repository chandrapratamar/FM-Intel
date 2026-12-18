using McpServer;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace FootballManager.Tests;

// The user's setting decides whether a change reaches the game, never the agent: asking fails closed.
public class WritePermissionTests
{
    private readonly IUserConfirmation _user = Substitute.For<IUserConfirmation>();

    [Fact]
    public async Task Auto_lets_changes_through_without_asking()
    {
        Assert.Null(await new WritePermission(WriteMode.Auto).RefusalAsync(_user, "Answer?", CancellationToken.None));
        await _user.DidNotReceiveWithAnyArgs().ConfirmAsync(default!, default);
    }

    [Fact]
    public async Task Off_refuses_every_change_without_asking()
    {
        Assert.NotNull(await new WritePermission(WriteMode.Off).RefusalAsync(_user, "Answer?", CancellationToken.None));
        await _user.DidNotReceiveWithAnyArgs().ConfirmAsync(default!, default);
    }

    [Fact]
    public async Task Asking_refuses_when_the_client_cant_ask_the_user()
    {
        _user.CanAsk.Returns(false);

        Assert.NotNull(await new WritePermission(WriteMode.Ask).RefusalAsync(_user, "Answer?", CancellationToken.None));
        await _user.DidNotReceiveWithAnyArgs().ConfirmAsync(default!, default);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task Asking_goes_by_the_users_answer(bool yes, bool refused)
    {
        _user.CanAsk.Returns(true);
        _user.ConfirmAsync("Answer?", Arg.Any<CancellationToken>()).Returns(yes);

        var refusal = await new WritePermission(WriteMode.Ask).RefusalAsync(_user, "Answer?", CancellationToken.None);

        Assert.Equal(refused, refusal is not null);
    }

    [Theory]
    [InlineData("auto", WriteMode.Auto)]
    [InlineData("AUTO", WriteMode.Auto)]
    [InlineData("off", WriteMode.Off)]
    [InlineData("ask", WriteMode.Ask)]
    [InlineData("yes please", WriteMode.Ask)]
    [InlineData("7", WriteMode.Ask)]
    [InlineData(null, WriteMode.Ask)]
    public void The_mode_comes_from_the_configuration_and_anything_else_asks(string? setting, WriteMode mode)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [WritePermission.Setting] = setting })
            .Build();

        Assert.Equal(mode, WritePermission.From(configuration).Mode);
    }
}
