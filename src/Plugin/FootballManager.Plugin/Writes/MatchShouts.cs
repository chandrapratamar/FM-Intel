using FM.GamePlugin;
using FootballManager.Plugin.Data;
using FootballManager.Plugin.Inspection;
using SI.Core;

namespace FootballManager.Plugin.Writes;

internal static class MatchShouts
{
    private const string Enabled = "TouchlineShoutsEnabled";
    private const string Pending = "HavePendingTouchlineShout";
    private const string PendingShout = "PendingTeamTouchlineShout";
    private const string Recent = "RecentTouchlineShout";
    private const string Dropdown = "TouchlineShoutsDropdown";
    private const string Players = "TouchlineShoutAvailablePlayers";
    private const string SpeakTo = "TouchlineShoutsSpeakTo";
    private const string Actions = "Actions.ActionsForDropdown";
    private const string ActionId = "TouchlineShoutAction";
    private const string Response = "ActionResponseValue";
    private static readonly string[] Paths = [Enabled, Pending, PendingShout, Recent, Dropdown, Players, SpeakTo];

    public static async Task<string> ReadAsync(TimeSpan timeout)
    {
        var state = await MatchControlState.ReadAsync(Paths, timeout);
        if (state is null)
        {
            return Json.Serialize(new { matchActive = false });
        }

        var actions = await IndividualActionsAsync(state, timeout);
        return await MainThreadDispatcher.RunAsync(() => Json.Serialize(new
        {
            matchActive = true,
            enabled = CanShout(state),
            pending = state.Property(Pending).Value as bool?,
            shouts = ShoutOptions(state, actions),
            targets = Items(state.Property(Players).CapturedValue).Select(row => new
            {
                playerId = PlayerId(row),
                position = Text(row, "Position"),
                eligible = CanShout(state) && Flag(row, "Disabled") == false
            }).Where(target => target.playerId > 0).ToArray()
        }));
    }

    public static async Task<string> ApplyAsync(int id, int? playerId, bool dryRun, bool confirmed, string? matchKey, TimeSpan timeout)
    {
        if (id <= 0 || playerId is <= 0)
        {
            throw new ArgumentException("Use the shout and player identifiers from get_available_shouts.");
        }

        if (!dryRun)
        {
            WriteGuard.EnsureConfirmed(confirmed);
        }

        await MatchControlState.Changes.WaitAsync(MainThreadDispatcher.RequestExpiry.Value);
        try
        {
            var state = await MatchControlState.ReadAsync(Paths, timeout)
                        ?? throw new ArgumentException("There is no active match you can change.");
            if (!dryRun)
            {
                state.EnsureSameMatch(matchKey);
            }

            var actions = playerId.HasValue ? await IndividualActionsAsync(state, timeout) : null;
            var (label, selection) = await MainThreadDispatcher.RunAsync(() => Validate(state, actions, id, playerId, !dryRun));
            if (!dryRun && selection is not null)
            {
                await SendIndividualAsync(state, selection, id, playerId!.Value, timeout);
            }

            var outcome = dryRun ? "Planned" : await ObserveAsync(state.Key, id, playerId, timeout);
            return Json.Serialize(new { matchActive = true, matchKey = state.Key, shoutId = id, playerId, label, dryRun, outcome });
        }
        finally
        {
            MatchControlState.Changes.Release();
        }
    }

    private static (string Label, TypedValue? TargetRow) Validate(MatchControlState state, TypedValue? actions,
        int id, int? playerId, bool send)
    {
        if (!CanShout(state))
        {
            throw new ArgumentException("Shouts are currently disabled or a shout is already queued.");
        }

        if (playerId is { } player)
        {
            var target = TargetRow(state, player);
            var option = IndividualOption(actions, id);
            return (Text(TypedValueReader.Field(option, Response), "Title"), target);
        }

        var row = Items(state.Property(Dropdown).CapturedValue).SingleOrDefault(option => Number(TeamAction(option), ActionId) == id);
        if (row is null || Flag(row, "Disabled") != false || TeamAction(row) is not { } shout)
        {
            throw new ArgumentException("That team shout is unavailable in this match state.");
        }

        if (send)
        {
            state.Send(InteropEventIDs.EventFmxChangeTeamTouchlineTalk, shout);
        }

        return (Text(shout, "Title"), null);
    }

    private static async Task SendIndividualAsync(MatchControlState before, TypedValue targetRow, int id, int playerId, TimeSpan timeout)
    {
        await MainThreadDispatcher.RunAsync(() =>
        {
            var selected = new Il2CppSystem.Collections.Generic.List<TypedValue>();
            selected.Add(TypedValue.CreateCopyFrom(targetRow));
            before.Send(InteropEventIDs.EventFmxSelectTouchlineTalkPlayer, TypedValue.Create(selected));
            return true;
        });

        var state = await MatchControlState.ReadAsync(Paths, timeout)
                    ?? throw new ArgumentException("The match ended before the individual shout could be sent.");
        state.EnsureSameMatch(before.Key);
        var actions = await IndividualActionsAsync(state, timeout);
        var person = await MatchControlState.ReadPropertiesAsync(new DataQuery("Match", ["Player"],
            BasePath: $"MatchPlayers[UniqueId={playerId}].player", WithHumanAndTeam: true), timeout);

        await MainThreadDispatcher.RunAsync(() =>
        {
            _ = Validate(state, actions, id, playerId, false);
            var option = IndividualOption(actions, id);
            var response = TypedValueReader.Field(option, Response);
            var recipients = Items(TypedValueReader.Field(response, "player")).ToArray();
            var targetIndex = TypedValueReader.DatabaseIndexOf(person[0].CapturedValue);
            if (targetIndex is null || recipients.Length != 1 || TypedValueReader.DatabaseIndexOf(recipients[0]) != targetIndex)
            {
                throw new ArgumentException("FM did not expose an individual shout for the requested player. Open the Individuals shout menu and select only that player, then try again.");
            }

            var human = GameBindings.ValueOf(GameBindings.FindRoot(DataQueries.HumanRoot))
                        ?? throw new InvalidOperationException("The human manager record disappeared.");
            var payload = new Record();
            payload.Add(Id("NPC"), TypedValue.CreateCopyFrom(human));
            foreach (var field in new[] { "ActionResponseId", Response, "ActionID", "ActionProps", "ActionData" })
            {
                var value = TypedValueReader.Field(option, field)
                            ?? throw new InvalidOperationException($"The individual shout has no '{field}' value.");
                payload.Add(Id(field), TypedValue.CreateCopyFrom(value));
            }

            var speakTo = state.Property(SpeakTo).CapturedValue ?? throw new InvalidOperationException("The individual shout target disappeared.");
            state.Send(InteropEventIDs.EventFmxChangeTeamTouchlineTalk, TypedValue.Create<Record>(payload), speakTo);
            return true;
        });
    }

    private static async Task<string> ObserveAsync(string key, int id, int? playerId, TimeSpan timeout)
    {
        try
        {
            var state = await MatchControlState.ReadAsync(Paths, timeout);
            if (state is null || state.Key != key)
            {
                return "Unverified";
            }

            return await MainThreadDispatcher.RunAsync(() =>
            {
                if (!playerId.HasValue && state.Property(Pending).Value is true
                    && Number(state.Property(PendingShout).CapturedValue, ActionId) == id)
                {
                    return "Queued";
                }

                var targetDisabled = playerId is { } player && Items(state.Property(Players).CapturedValue)
                    .Any(row => PlayerId(row) == player && Flag(row, "Disabled") is true);
                if (targetDisabled && Number(state.Property(Recent).CapturedValue, ActionId) == id)
                {
                    return "Completed";
                }

                return "Dispatched";
            });
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return "Unverified";
        }
    }

    private static async Task<TypedValue?> IndividualActionsAsync(MatchControlState state, TimeSpan timeout)
    {
        if (state.Property(SpeakTo).CapturedValue is null)
        {
            return null;
        }

        var actions = await MatchControlState.ReadPropertiesAsync(new DataQuery("Match", [Actions],
            BasePath: "Tactic.TouchlineShoutsSpeakTo", WithHumanAndTeam: true), timeout);
        return actions[0].CapturedValue;
    }

    private static object[] ShoutOptions(MatchControlState state, TypedValue? actions)
    {
        var team = Items(state.Property(Dropdown).CapturedValue).Select(row => (Action: TeamAction(row),
            Available: CanShout(state) && Flag(row, "Disabled") == false, Scope: "Team"));
        var individual = IndividualRows(actions).Select(row => (Action: TypedValueReader.Field(row, Response),
            Available: CanShout(state) && Flag(row, "IsDisabled") == false, Scope: "Individual"));

        return team.Concat(individual).Where(option => Number(option.Action, ActionId) > 0).Select(option => (object)new
        {
            shoutId = Number(option.Action, ActionId),
            label = Text(option.Action, "Title"),
            description = Text(option.Action, "Description"),
            scope = option.Scope,
            available = option.Available,
            considerations = TypedValueReader.Read(TypedValueReader.Field(option.Action, "TouchlineShoutConsiderations"))
        }).ToArray();
    }

    private static bool CanShout(MatchControlState state) => state.Property(Enabled).Value is true && state.Property(Pending).Value is false;

    private static TypedValue TargetRow(MatchControlState state, int id) => Items(state.Property(Players).CapturedValue)
        .SingleOrDefault(row => PlayerId(row) == id && Flag(row, "Disabled") == false)
        ?? throw new ArgumentException("That player is not currently eligible for an individual shout.");

    private static TypedValue IndividualOption(TypedValue? actions, int id) => IndividualRows(actions)
        .SingleOrDefault(row => Number(TypedValueReader.Field(row, Response), ActionId) == id
            && Number(row, "Event") == (int)InteropEventIDs.EventFmxChangeTeamTouchlineTalk && Flag(row, "IsDisabled") == false)
        ?? throw new ArgumentException("That individual shout is unavailable. Open Shouts → Individuals to expose the game's individual options.");

    private static IEnumerable<TypedValue> IndividualRows(TypedValue? actions) => Items(actions)
        .Select(row => TypedValueReader.Field(row, "RowData")).OfType<TypedValue>();

    private static TypedValue? TeamAction(TypedValue row) => TypedValueReader.Field(TypedValueReader.Field(row, "RowData"), "PropertyValue");

    private static int? PlayerId(TypedValue row)
    {
        var player = TypedValueReader.AsReference(TypedValueReader.Field(row, "player"));
        return player is not null && TypedValueReader.ReadReference(player).GetValueOrDefault("ids") is Dictionary<string, int> ids
            ? ids.GetValueOrDefault("UniqueId") : null;
    }

    private static IEnumerable<TypedValue> Items(TypedValue? value)
    {
        var list = TypedValueReader.AsList(value);
        for (var index = 0; list is not null && index < list.Count; index++)
        {
            yield return list[index];
        }
    }

    private static int? Number(TypedValue? row, string name) => TypedValueReader.Read(TypedValueReader.Field(row, name)) is { } value ? Convert.ToInt32(value) : null;
    private static bool? Flag(TypedValue row, string name) => TypedValueReader.Read(TypedValueReader.Field(row, name)) as bool?;
    private static string Text(TypedValue? row, string name) => TypedValueReader.Read(TypedValueReader.Field(row, name)) as string ?? "";
    private static uint Id(string name) => IdentifierCatalog.TryIdOf(name) ?? throw new InvalidOperationException($"The game has no property named {name}.");
}
