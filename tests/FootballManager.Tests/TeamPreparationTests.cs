using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Teams;
using NSubstitute;

namespace FootballManager.Tests;

public class TeamPreparationTests
{
    private readonly ITeamsGameClient _client = Substitute.For<ITeamsGameClient>();
    private readonly TeamsService _service;

    public TeamPreparationTests()
    {
        _client.GetTeamsAsync(Arg.Any<CancellationToken>()).Returns([new KnownTeam(630, "Chelsea", "Premier League")]);
        _service = new TeamsService(_client);
    }

    [Fact]
    public async Task An_unknown_team_reads_no_formation_analysis()
    {
        var result = await _service.GetFormationAnalysisAsync("Nobody FC");

        Assert.True(result.IsFailed);
        await _client.DidNotReceiveWithAnyArgs().GetFormationAnalysisAsync(default);
    }

    [Fact]
    public async Task A_known_team_is_read_by_its_id()
    {
        _client.GetFormationAnalysisAsync(630, Arg.Any<CancellationToken>()).Returns(new FormationAnalysis { TeamId = 630 });

        var result = await _service.GetFormationAnalysisAsync("chelsea");

        Assert.Equal(630, result.Value.TeamId);
    }

    [Fact]
    public async Task The_expected_lineup_is_read_by_the_team_id()
    {
        _client.GetExpectedLineupAsync(630, Arg.Any<CancellationToken>()).Returns(new ExpectedLineup { TeamId = 630 });

        var result = await _service.GetExpectedLineupAsync("630");

        Assert.Equal(630, result.Value.TeamId);
    }
}
