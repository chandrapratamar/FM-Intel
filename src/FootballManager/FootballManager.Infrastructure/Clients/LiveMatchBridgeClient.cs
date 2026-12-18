using FootballManager.Application.Interfaces;
using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Matches;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's match while it's being played, through the MCPFM plugin, from the match screen's own record: the
// next fixture says whether it's live and who plays at home, and the match gives the clock, the score, both sides'
// numbers, the user's players, the incidents and the staff's feedback.
internal sealed class LiveMatchBridgeClient(GameBridge bridge) : ILiveMatchGameClient
{
    public async Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default)
    {
        var human = bridge.GetRecordAsync<BridgeHumanDto>(
            BridgeQuery.FromHuman().Props([GameConstants.TeamName, GameConstants.TeamId]), cancellationToken);
        var next = bridge.GetRecordAsync<BridgeLiveFixtureDto>(
            BridgeQuery.FromHuman().Base(LiveMatchConstants.NextFixture).WithHumanAndTeam().Props(LiveMatchConstants.FixtureProperties),
            cancellationToken);

        await Task.WhenAll(human, next);

        var fixture = (await next).Values;

        if (fixture.IsLive != true)
        {
            return null;
        }

        var teamId = (await human).Values.TeamId;
        var isHome = fixture.HomeTeamId == teamId;

        // A match whose final whistle goes between these reads has no record left to read: the game is said not to have
        // answered, and asking again finds no match being played.
        var match = MatchAsync(cancellationToken);
        var ours = SideAsync(isHome, cancellationToken);
        var theirs = SideAsync(!isHome, cancellationToken);
        var lines = PlayersAsync(isHome, cancellationToken);
        var named = NamedAsync(cancellationToken);
        var incidents = IncidentsAsync(cancellationToken);

        await Task.WhenAll(match, ours, theirs, lines, named, incidents);

        var live = await match;
        var players = LiveSquad.Players(await lines, await named, teamId);

        return new LiveMatch
        {
            Date = fixture.Date,
            Competition = fixture.Competition,
            Venue = isHome ? Venue.Home : Venue.Away,
            Opponent = (isHome ? fixture.AwayTeamName : fixture.HomeTeamName) ?? string.Empty,
            Period = live.Period,
            Clock = live.Clock,
            GoalsFor = isHome ? live.HomeScore : live.AwayScore,
            GoalsAgainst = isHome ? live.AwayScore : live.HomeScore,
            TeamStats = (await ours).Stats.Adapt<TeamMatchStats?>(),
            OpponentStats = (await theirs).Stats.Adapt<TeamMatchStats?>(),
            Goals = LiveIncidents.Goals(await incidents, isHome),
            PenaltyShootout = LiveIncidents.Shootout(await incidents, isHome),
            Bookings = LiveIncidents.Bookings(await incidents, isHome),
            Players = players,
            Bench = LiveSquad.Bench(players, await named, teamId),
            Momentum = string.IsNullOrWhiteSpace(live.Momentum?.PerformanceSummary) ? null : live.Momentum.PerformanceSummary,
            Feedback = (live.Feedback ?? []).Where(feedback => !string.IsNullOrWhiteSpace(feedback.Text)).ToList().Adapt<List<MatchFeedback>>()
        };
    }

    // A busy game can leave a read pending; it's read once more.
    private async Task<BridgeLiveMatchDto> MatchAsync(CancellationToken cancellationToken)
    {
        var query = BridgeQuery.FromLiveMatch().WithHumanAndTeam().Props(LiveMatchConstants.MatchProperties);
        var match = await bridge.GetRecordAsync<BridgeLiveMatchDto>(query, cancellationToken);

        if (match.Pending is { Count: > 0 })
        {
            match = await bridge.GetRecordAsync<BridgeLiveMatchDto>(query, cancellationToken);
        }

        return match.Values;
    }

    // One side's numbers, as a played match's are read (context isHomeTeam).
    private async Task<BridgeMatchSideDto> SideAsync(bool isHome, CancellationToken cancellationToken)
    {
        var query = BridgeQuery.FromLiveMatch()
            .WithHumanAndTeam()
            .Context(MatchConstants.IsHomeTeam, isHome)
            .Props([MatchConstants.TeamStats]);
        var side = await bridge.GetRecordAsync<BridgeMatchSideDto>(query, cancellationToken);

        if (side.Pending is { Count: > 0 })
        {
            side = await bridge.GetRecordAsync<BridgeMatchSideDto>(query, cancellationToken);
        }

        return side.Values;
    }

    // The user's players who have played, in lineup order.
    private async Task<List<BridgePlayerMatchStatsDto>> PlayersAsync(bool isHome, CancellationToken cancellationToken)
    {
        var players = await bridge.GetListAsync<BridgePlayerMatchStatsDto>(
            BridgeQuery.FromLiveMatch()
                .List(MatchConstants.PlayerStats)
                .WithHumanAndTeam()
                .Context(MatchConstants.IsHomeTeam, isHome)
                .Props(LiveMatchConstants.PlayerProperties),
            cancellationToken);

        return players.Items.Select(item => item.Values).ToList();
    }

    // Both sides' players named for the match, with their condition as it goes.
    private async Task<List<BridgeMatchPlayerDto>> NamedAsync(CancellationToken cancellationToken)
    {
        var named = await bridge.GetListAsync<BridgeMatchPlayerDto>(
            BridgeQuery.FromLiveMatch()
                .List(LiveMatchConstants.MatchPlayers)
                .WithHumanAndTeam()
                .Props(LiveMatchConstants.MatchPlayerProperties),
            cancellationToken);

        return named.Items.Select(item => item.Values).ToList();
    }

    // A goal no one set up leaves its assister's name unanswered, as does a booking.
    private async Task<List<BridgeLiveIncidentDto>> IncidentsAsync(CancellationToken cancellationToken)
    {
        var incidents = await bridge.GetListAsync<BridgeLiveIncidentDto>(
            BridgeQuery.FromLiveMatch()
                .List(MatchConstants.Incidents)
                .WithHumanAndTeam()
                .Context(MatchConstants.ShowAllEventTypes, true)
                .Props(LiveMatchConstants.IncidentProperties),
            cancellationToken,
            gapsExpected: true);

        return incidents.Items.Select(item => item.Values).ToList();
    }
}
