using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Competitions;
using FootballManager.Domain.Players;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

// A league's squads, read team by team, narrowed to the contracts ending within some months of the game's date.
public class ExpiringContractsTests
{
    private const int UserTeam = 1;
    private const int Bangor = 2;
    private const int Flint = 3;

    private static readonly DateOnly Today = new(2030, 6, 24);
    private static readonly CompetitionInfo Premier = new() { Id = 130672, Name = "Novira Cymru Premier", Nation = "Pays de Galles", Reputation = 66, IsUserLeague = true };
    private static readonly CompetitionInfo Scottish = new() { Id = 7, Name = "Scottish League One", Nation = "Écosse", Reputation = 71 };

    private readonly ICompetitionsGameClient _game = Substitute.For<ICompetitionsGameClient>();
    private readonly CompetitionsService _competitions;

    public ExpiringContractsTests()
    {
        _competitions = new CompetitionsService(_game);
        _game.GetUserLeagueAsync(Arg.Any<CancellationToken>()).Returns(Premier);
        _game.GetUserTeamIdAsync(Arg.Any<CancellationToken>()).Returns(UserTeam);
        _game.GetCompetitionsAsync(Arg.Any<CancellationToken>()).Returns([Premier, Scottish]);
        _game.GetTodayAsync(Arg.Any<CancellationToken>()).Returns(Today);
        _game.GetSquadsAsync(Premier.Id, Arg.Any<CancellationToken>()).Returns(
        [
            Squad(UserTeam, "Caernarfon", Player(10, "Own Player", "2030-06-30")),
            Squad(Bangor, "Bangor",
                Player(20, "Late", "2031-06-30"),
                Player(21, "Zed", "2030-06-30"),
                Player(22, "Amateur", null),
                Player(23, "Adam", "2030-06-30"),
                Player(24, "Winter", "2030-12-24")),
            Squad(Flint, "Flint", Player(30, "Long", "2032-06-30"))
        ]);
    }

    [Fact]
    public async Task Contracts_ending_by_the_cutoff_are_listed_soonest_first_without_the_users_team()
    {
        var contracts = (await _competitions.GetExpiringContractsAsync(null, withinMonths: 6)).Value;

        var team = Assert.Single(contracts.Teams);
        Assert.Equal("Bangor", team.TeamName);
        Assert.Equal(["Adam", "Zed", "Winter"], team.Players.Select(player => player.Name));
        Assert.Equal(new DateOnly(2030, 12, 24), contracts.EndingBy);
        Assert.Equal((2, 6), (contracts.TeamsRead, contracts.PlayersRead));
    }

    [Fact]
    public async Task A_contract_without_an_end_date_is_counted_not_listed()
    {
        var contracts = (await _competitions.GetExpiringContractsAsync(null, withinMonths: 24)).Value;

        Assert.Equal(1, contracts.WithoutEndDate);
        Assert.DoesNotContain(contracts.Teams.SelectMany(team => team.Players), player => player.Name == "Amateur");
        Assert.Equal(["Bangor"], contracts.Teams.Select(team => team.TeamName));
    }

    [Fact]
    public async Task Another_league_is_found_by_part_of_its_name()
    {
        _game.GetSquadsAsync(Scottish.Id, Arg.Any<CancellationToken>()).Returns([Squad(4, "Montrose", Player(40, "Scot", "2030-06-30"))]);

        var contracts = (await _competitions.GetExpiringContractsAsync("league one", withinMonths: 6)).Value;

        Assert.Equal(Scottish.Id, contracts.Competition.Id);
        Assert.Equal("Scot", contracts.Teams.Single().Players.Single().Name);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public async Task Months_out_of_range_are_refused_without_asking_the_game(int months)
    {
        var result = await _competitions.GetExpiringContractsAsync(null, months);

        Assert.True(result.HasError<ValidationError>());
        await _game.DidNotReceiveWithAnyArgs().GetSquadsAsync(default);
    }

    [Fact]
    public async Task Without_the_games_date_no_squad_is_read()
    {
        _game.GetTodayAsync(Arg.Any<CancellationToken>()).Returns((DateOnly?)null);

        var result = await _competitions.GetExpiringContractsAsync(null, withinMonths: 6);

        Assert.True(result.HasError<GameUnavailableError>());
        await _game.DidNotReceiveWithAnyArgs().GetSquadsAsync(default);
    }

    [Fact]
    public async Task A_game_that_cant_be_reached_is_reported()
    {
        _game.GetSquadsAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("Football Manager isn't running."));

        var result = await _competitions.GetExpiringContractsAsync(null, withinMonths: 6);

        Assert.True(result.HasError<GameUnavailableError>());
    }

    private static CompetitionSquad Squad(int teamId, string name, params ContractedPlayer[] players)
    {
        return new CompetitionSquad { TeamId = teamId, TeamName = name, Players = players.ToList() };
    }

    private static ContractedPlayer Player(int id, string name, string? endDate)
    {
        return new ContractedPlayer { Id = id, Name = name, Contract = new PlayerContract { EndDate = endDate } };
    }
}
