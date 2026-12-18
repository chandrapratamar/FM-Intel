using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Scouting;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using FootballManager.Application.Exceptions;

namespace FootballManager.Tests;

// Several players added to a shortlist, each through his own menu, as the single-player change does for one.
public class ShortlistPlayersTests
{
    private const string SoonToBeFree = "Soon To Be Free";
    private static readonly Shortlist Default = new() { Name = "(Par défaut)", Players = 14, IsDefault = true };
    private static readonly Shortlist Free = new() { Name = SoonToBeFree, Players = 0 };
    private static readonly string[] Durations = ["Indéfiniment", "1 mois", "3 mois", "6 mois", "1 an"];

    private readonly IScoutingEditorGameClient _editor = Substitute.For<IScoutingEditorGameClient>();
    private readonly IScoutingGameClient _scouting = Substitute.For<IScoutingGameClient>();
    private readonly ScoutingEditingService _editing;

    public ShortlistPlayersTests()
    {
        _editing = new ScoutingEditingService(_editor, _scouting);
        _scouting.GetShortlistsAsync(Arg.Any<CancellationToken>()).Returns([Default, Free]);
        _editor.FindPlayersAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>()).Returns(call =>
            call.Arg<IReadOnlyCollection<int>>()
                .Where(id => id < 100)
                .ToDictionary(id => id, id => new ScoutedPlayer { Id = id, Name = $"Player {id}", IsShortlisted = id == 3 }));
        _editor.GetMenuAsync(Arg.Any<int>(), PlayerMenuAction.AddToShortlist, Arg.Any<CancellationToken>()).Returns(Menu(Default.Name, SoonToBeFree));
    }

    [Fact]
    public async Task The_dry_run_plans_each_player_found_and_says_why_the_others_are_left_out()
    {
        _editor.GetMenuAsync(3, PlayerMenuAction.AddToShortlist, Arg.Any<CancellationToken>()).Returns((List<MenuEntry>?)null);

        var changes = (await _editing.ShortlistPlayersAsync([1, 2, 3, 500], SoonToBeFree, ShortlistDuration.Indefinitely, null, apply: false)).Value;

        Assert.Equal([1, 2], changes.Players.Select(player => player.PlayerId));
        Assert.Equal("Ajouter à la sélection > Soon To Be Free > Indéfiniment", changes.Players[0].Choice);
        Assert.Equal("on a shortlist already", changes.Skipped.Single(skip => skip.PlayerId == 3).Reason);
        Assert.Equal([500], changes.NotFound);
        await _editor.DidNotReceiveWithAnyArgs().RunMenuEntryAsync(default, default, default!);
    }

    [Fact]
    public async Task A_player_whose_menu_leaves_out_the_list_is_skipped_while_the_others_go_ahead()
    {
        _editor.GetMenuAsync(2, PlayerMenuAction.AddToShortlist, Arg.Any<CancellationToken>()).Returns(Menu(Default.Name, "Moneyball"));

        var changes = (await _editing.ShortlistPlayersAsync([1, 2], SoonToBeFree, ShortlistDuration.Indefinitely, null, apply: false)).Value;

        Assert.Equal(1, Assert.Single(changes.Players).PlayerId);
        Assert.Contains("No shortlist called", Assert.Single(changes.Skipped).Reason);
    }

    [Fact]
    public async Task A_shortlist_no_players_menu_offers_is_refused()
    {
        var result = await _editing.ShortlistPlayersAsync([1, 2], "Targets", ShortlistDuration.Indefinitely, null, apply: false);

        Assert.True(result.HasError<ValidationError>(error => error.PropertyName == "shortlist"));
    }

    [Fact]
    public async Task Applying_needs_the_count_the_user_agreed_to()
    {
        var result = await _editing.ShortlistPlayersAsync([1], SoonToBeFree, ShortlistDuration.Indefinitely, expectedPlayers: null, apply: true);

        Assert.True(result.IsFailed);
        await _editor.DidNotReceiveWithAnyArgs().FindPlayersAsync(default!);
    }

    [Fact]
    public async Task More_than_fifty_players_are_refused()
    {
        var ids = Enumerable.Range(1, ScoutingEditingService.MaxPlayersShortlisted + 1).ToList();

        Assert.True((await _editing.ShortlistPlayersAsync(ids, SoonToBeFree, ShortlistDuration.Indefinitely, null, apply: false)).IsFailed);
    }

    [Fact]
    public async Task Nothing_is_sent_when_the_plan_no_longer_has_the_agreed_count()
    {
        var result = await _editing.ShortlistPlayersAsync([1, 2], SoonToBeFree, ShortlistDuration.Indefinitely, expectedPlayers: 3, apply: true);

        Assert.True(result.HasError<ValidationError>(error => error.PropertyName == "expectedPlayers"));
        await _editor.DidNotReceiveWithAnyArgs().RunMenuEntryAsync(default, default, default!);
    }

    [Fact]
    public async Task Applying_adds_each_planned_player_with_the_list_and_duration_asked()
    {
        _editor.RunMenuEntryAsync(Arg.Any<int>(), PlayerMenuAction.AddToShortlist, Arg.Any<IReadOnlyList<int>>(), Arg.Any<CancellationToken>())
            .Returns(call => new ScoutedPlayer { Id = call.ArgAt<int>(0), Name = "after", IsShortlisted = true });

        var changes = (await _editing.ShortlistPlayersAsync([1, 2], SoonToBeFree, ShortlistDuration.SixMonths, expectedPlayers: 2, apply: true)).Value;

        Assert.All(changes.Players, player => Assert.True(player.Applied && player.IsShortlisted == true));
        await _editor.Received(2).RunMenuEntryAsync(
            Arg.Any<int>(), PlayerMenuAction.AddToShortlist, Arg.Is<IReadOnlyList<int>>(path => path.SequenceEqual(new[] { 0, 1, 3 })), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_run_stops_at_the_first_refusal_and_keeps_those_already_added()
    {
        _editor.RunMenuEntryAsync(2, PlayerMenuAction.AddToShortlist, Arg.Any<IReadOnlyList<int>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new GameRejectedException("Not now."));

        var changes = (await _editing.ShortlistPlayersAsync([1, 2, 4], SoonToBeFree, ShortlistDuration.Indefinitely, expectedPlayers: 3, apply: true)).Value;

        Assert.Equal([1], changes.Players.Select(player => player.PlayerId));
        Assert.Contains("2 players weren't shortlisted", Assert.Single(changes.Notes));
        await _editor.DidNotReceive().RunMenuEntryAsync(4, Arg.Any<PlayerMenuAction>(), Arg.Any<IReadOnlyList<int>>(), Arg.Any<CancellationToken>());
    }

    // As the game builds the menu with several shortlists: the entry lists them, each with its durations.
    private static List<MenuEntry> Menu(params string[] lists)
    {
        return
        [
            new MenuEntry
            {
                Label = "Ajouter à la sélection",
                Children = lists.Select(list => new MenuEntry
                {
                    Label = list,
                    Children = Durations.Select(label => new MenuEntry { Label = label, CanRun = true }).ToList()
                }).ToList()
            }
        ];
    }
}
