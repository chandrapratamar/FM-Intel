using FootballManager.Api.Responses.Matches;
using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Dtos.Matches;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Tests;

// The match being played, as the match screen holds it: its incidents numbered its own way, the user's players as their
// lines stand, and the staff's feedback.
public class LiveMatchMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public LiveMatchMappingTests()
    {
        new Infrastructure.Mappings.MappingConfig().Register(_config);
        new Api.Mappings.MappingConfig().Register(_config);
    }

    // As read during an away win: an own goal by the home side, a goal set up by a team-mate, a home penalty, bookings.
    private static readonly List<BridgeLiveIncidentDto> Incidents =
    [
        new() { IncidentType = 38, Side = 1, Minute = "18'", PlayerName = "Luke Bell" },
        new() { IncidentType = 2, Side = 1, Minute = "35'", PlayerName = "Euan Griffith" },
        new() { IncidentType = 1, Side = 1, Minute = "48'", PlayerName = "Christian Boothe", SecondPlayerName = "Ashton Missin" },
        new() { IncidentType = 3, Side = 0, Minute = "54'", PlayerName = "Brian Jones" }
    ];

    [Fact]
    public void The_live_matchs_own_numbering_tells_goals_own_goals_and_penalties_apart()
    {
        var goals = LiveIncidents.Goals(Incidents, isHome: false, _config);

        Assert.Equal(
            [("35'", true, GoalKind.OwnGoal), ("48'", true, GoalKind.Goal), ("54'", false, GoalKind.Penalty)],
            goals.Select(goal => (goal.Minute, goal.IsOurs, goal.Kind)));
        Assert.Equal("Ashton Missin", goals[1].Assister);
        Assert.Null(goals[2].Assister);
    }

    [Fact]
    public void A_shoot_out_is_read_kick_by_kick_with_the_live_matchs_own_numbering()
    {
        // The last three kicks of an away win on penalties: a home kick scored, a home miss, the winning away kick.
        List<BridgeLiveIncidentDto> kicks =
        [
            new() { IncidentType = 7, Side = 0, Minute = "90+4'", PlayerName = "Enriko Rexhepi" },
            new() { IncidentType = 8, Side = 0, Minute = "90+4'", PlayerName = "Jayden Shephard" },
            new() { IncidentType = 7, Side = 1, Minute = "90+4'", PlayerName = "Paul Wooster-Noon" }
        ];

        var shootout = LiveIncidents.Shootout(kicks, isHome: false, _config);

        Assert.NotNull(shootout);
        Assert.Equal((1, 1), (shootout.Scored, shootout.Conceded));
        Assert.Equal(
            [("Enriko Rexhepi", false, true), ("Jayden Shephard", false, false), ("Paul Wooster-Noon", true, true)],
            shootout.Kicks.Select(kick => (kick.Taker!, kick.IsOurs, kick.Scored)));
        Assert.Empty(LiveIncidents.Goals(kicks, isHome: false, _config));
    }

    [Fact]
    public void Bookings_are_read_with_their_side()
    {
        var booking = Assert.Single(LiveIncidents.Bookings(Incidents, isHome: false, _config));

        Assert.Equal(("18'", true, "Luke Bell"), (booking.Minute, booking.IsOurs, booking.Player));
    }

    [Fact]
    public void A_played_matchs_goal_number_is_no_goal_live()
    {
        Assert.Null(LiveIncidents.KindOf(new BridgeLiveIncidentDto { IncidentType = 0 }));
    }

    [Fact]
    public void A_player_who_has_left_the_pitch_has_no_slot_and_false_flags_are_left_out()
    {
        var lines = new List<BridgePlayerMatchStatsDto>
        {
            new() { PlayerName = "Christian Boothe", PlayerId = 2000561943, PlayerTeamSelectionIndex = 5, TotalRating = 7.519999980926514, Goals = 1 },
            new() { PlayerName = "David Dunne", PlayerId = 2000491189, PlayerTeamSelectionIndex = -1, YellowCardedInMatch = true, TotalRating = 6.55 }
        };

        var players = lines.Adapt<List<LiveMatchPlayer>>(_config).Adapt<List<LiveMatchPlayerResponse>>(_config);

        Assert.Equal((5, (bool?)null, (bool?)null, 7.52, 1), (players[0].Slot, players[0].HasLeft, players[0].YellowCard, players[0].Rating, players[0].Stats!.Goals));
        Assert.Equal(((int?)null, (bool?)true, (bool?)true), (players[1].Slot, players[1].HasLeft, players[1].YellowCard));
    }

    // Both sides' players as the match names them, the home side's first, as read at half time of an away cup tie.
    private const int Ours = 1301344;

    private static readonly List<BridgeMatchPlayerDto> Named =
    [
        new() { Id = 2000308770, Name = "Callum Loades", ClubId = 74057168, IsSub = false, Condition = 94 },
        new() { Id = 29223277, Name = "Nathan Broome", ClubId = 74057168, IsSub = true, Condition = 100 },
        new() { Id = 2000561943, Name = "Christian Boothe", ClubId = Ours, IsSub = false, Condition = 70, CameOffMinute = 65 },
        new() { Id = 2000491189, Name = "David Dunne", ClubId = Ours, IsSub = true, Condition = 92, CameOnMinute = 65 },
        new() { Id = 2000222837, Name = "Archie Whitehall", ClubId = Ours, IsSub = true, Condition = 85 }
    ];

    [Fact]
    public void The_users_players_come_with_their_condition_as_the_match_goes()
    {
        var players = LiveSquad.Players(
            [new BridgePlayerMatchStatsDto { PlayerId = 2000561943, PlayerName = "Christian Boothe", PlayerTeamSelectionIndex = 5 }],
            Named, Ours, _config);

        Assert.Equal(70, Assert.Single(players).Condition);
    }

    [Fact]
    public void The_bench_is_the_users_substitutes_who_havent_come_on()
    {
        // Dunne has come on: he has a line among the players.
        var players = LiveSquad.Players(
            [
                new BridgePlayerMatchStatsDto { PlayerId = 2000561943, PlayerTeamSelectionIndex = 5 },
                new BridgePlayerMatchStatsDto { PlayerId = 2000491189, PlayerTeamSelectionIndex = 9 }
            ],
            Named, Ours, _config);

        var bench = LiveSquad.Bench(players, Named, Ours, _config);

        Assert.Equal([("Archie Whitehall", 85)], bench.Select(sub => (sub.Name, sub.Condition ?? 0)));
        Assert.Equal([((int?)null, (int?)65), (65, null)], players.Select(player => (player.MinuteOn, player.MinuteOff)));
    }

    [Fact]
    public void Feedback_without_a_suggested_change_has_no_suggestion()
    {
        var feedback = new List<BridgeMatchFeedbackDto>
        {
            new() { Text = "Ils mettent la pression sur notre défense.", Description = "", AnalysisFeedbackMinute = 42 },
            new() { Text = "Il se montre très dangereux.", Description = "Toujours presser", AnalysisFeedbackMinute = 48 }
        }.Adapt<List<MatchFeedback>>(_config);

        Assert.Equal([(42, null), (48, "Toujours presser")], feedback.Select(said => (said.Minute, said.Suggestion)));
    }
}
