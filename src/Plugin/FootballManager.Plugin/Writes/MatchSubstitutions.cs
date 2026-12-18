using FM.GamePlugin;
using FM.Match;
using FootballManager.Plugin.Data;
using FootballManager.Plugin.Inspection;
using SI.Core;

namespace FootballManager.Plugin.Writes;

internal static class MatchSubstitutions
{
    private const string Positions = "TacticalPositions";
    private const string Subs = "SubsRemaining";
    private const string Stoppages = "StoppagesRemaining";
    private const string TotalStoppages = "TotalStoppagesAllowed";
    private const string Editing = "IsMakingSubstitutions";
    private const string ValidSelection = "IsTeamSelectionValid";
    private const string Period = "MatchStatePeriod";
    private const string Pending = "MatchTeamHasPendingChanges";
    private const string CameOn = "CameOnMinute";
    private const string CameOff = "CameOffMinute";
    private const string IsSub = "IsSub";
    private const string Red = "RedCardedInMatch";
    private const string PlayerName = "Player.Name";
    private static readonly ContextLiteral[] InPossession = [new("InPossession", true)];
    private static readonly string[] TacticPaths = [Positions, Subs, Stoppages, TotalStoppages, Editing, ValidSelection];

    public static async Task<string> MakeAsync(int outId, int inId, bool dryRun, bool confirmed, string? matchKey, TimeSpan timeout)
    {
        if (outId <= 0 || inId <= 0 || outId == inId)
        {
            throw new ArgumentException("Supply two different positive player identifiers from the live match.");
        }

        if (!dryRun)
        {
            WriteGuard.EnsureConfirmed(confirmed);
        }

        await MatchControlState.Changes.WaitAsync(MainThreadDispatcher.RequestExpiry.Value);
        try
        {
            // Reads are repeated on apply, including selection, named bench and the competition's stoppage limit.
            var state = await MatchControlState.ReadAsync(TacticPaths, timeout, InPossession)
                        ?? throw new ArgumentException("There is no active match you can change.");
            if (!dryRun)
            {
                state.EnsureSameMatch(matchKey);
            }

            var (period, pending) = await MatchStatusAsync(timeout);
            ValidateLimits(state, period, pending);
            var outgoing = await PlayerAsync(outId, timeout);
            var incoming = await PlayerAsync(inId, timeout);
            if (Value(outgoing, Red) is not false || Int(outgoing, CameOff) != 0
                || Value(incoming, IsSub) is not true || Int(incoming, CameOn) != 0 || Int(incoming, CameOff) != 0
                || Value(incoming, Red) is not false)
            {
                throw new ArgumentException("The outgoing player must be on the pitch and the incoming player must be an unused eligible substitute.");
            }

            var label = $"{Value(outgoing, PlayerName)} off, {Value(incoming, PlayerName)} on";
            var expected = await MainThreadDispatcher.RunAsync(() =>
            {
                var rows = PositionRows(state);
                var payload = BuildSwap(rows, incoming.Single(binding => binding.Path == "Player").CapturedValue, outId, inId);
                var expectedPositions = SelectedPositions(rows);
                expectedPositions.Add(inId, expectedPositions[outId]);
                expectedPositions.Remove(outId);
                if (!dryRun)
                {
                    state.Send(InteropEventIDs.EventFmxMakingTacticalChanges, null);
                    state.Send(InteropEventIDs.EventFmxSwapPlayers, payload);
                }

                return expectedPositions;
            });

            var outcome = dryRun ? "Planned" : await ConfirmAsync(state.Key, outId, inId, expected, timeout);
            return Json.Serialize(new { matchActive = true, matchKey = state.Key, playerOutId = outId, playerInId = inId, label, dryRun, outcome });
        }
        finally
        {
            MatchControlState.Changes.Release();
        }
    }

    private static async Task<string> ConfirmAsync(string key, int outId, int inId, Dictionary<int, int> expected, TimeSpan timeout)
    {
        try
        {
            var state = await MatchControlState.ReadAsync([Positions, Editing, ValidSelection], timeout, InPossession);
            if (state is null || state.Key != key)
            {
                return "Unverified";
            }

            var (_, pending) = await MatchStatusAsync(timeout);
            var confirmed = await MainThreadDispatcher.RunAsync(() =>
            {
                // The draft pitch changes first. MatchTeamHasPendingChanges only becomes true after confirmation.
                var positions = SelectedPositions(PositionRows(state));
                if (pending != false || state.Property(Editing).Value is not true || state.Property(ValidSelection).Value is not true
                    || positions.Count != expected.Count || expected.Any(pair => positions.GetValueOrDefault(pair.Key) != pair.Value))
                {
                    return false;
                }

                state.EnsureCurrentFixture();
                // Confirm through the match controller so it closes the tactical panel as well as sending the
                // native confirmation. The native events alone left the Confirm Changes button visible in FM.
                Subsystems.Get<EventSubsystem>().SendEvent(new MatchCloseTacticalPanelEvent
                {
                    _ConfirmTacticalChanges_k__BackingField = true,
                    _HasPendingTacticalChanges_k__BackingField = true
                });
                return true;
            });

            if (!confirmed)
            {
                return "Unverified";
            }

            var incoming = await PlayerAsync(inId, timeout);
            var outgoing = await PlayerAsync(outId, timeout);
            var (_, queued) = await MatchStatusAsync(timeout);
            if (Int(incoming, CameOn) > 0 && Int(outgoing, CameOff) > 0)
            {
                return "Completed";
            }

            return queued == true ? "Queued" : "Dispatched";
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return "Unverified";
        }
    }

    private static void ValidateLimits(MatchControlState state, string? period, bool? pending)
    {
        if (pending != false || state.Property(Editing).Value is not false)
        {
            throw new ArgumentException("Resolve any pending match changes before asking for a substitution.");
        }

        if (period is not ("FirstHalf" or "HalfTime" or "SecondHalf"))
        {
            throw new ArgumentException("This match period has not been verified for substitutions.");
        }

        if (Int(state.Bindings, Subs) is not > 0)
        {
            throw new ArgumentException("There are no confirmed substitutions remaining.");
        }

        if (period != "HalfTime" && Int(state.Bindings, Stoppages) is not > 0 && Int(state.Bindings, TotalStoppages) != 0)
        {
            throw new ArgumentException("There is no confirmed substitution window remaining in this half.");
        }
    }

    private static TypedValue BuildSwap(TypedValue[] rows, TypedValue? person, int outId, int inId)
    {
        var from = Array.FindIndex(rows, row => IdOfPlayer(row) == outId && Number(row, "Position") > 0);
        var to = Array.FindIndex(rows, row => IdOfPlayer(row) == inId && Number(row, "Position") == 0);
        if (from < 0 || to < 11 || Number(rows[from], "TeamSelectionIndex") is not >= 0)
        {
            throw new ArgumentException("The requested players are not in the controlled lineup and unused bench.");
        }

        if (TypedValueReader.DatabaseIndexOf(person) is null or < 0)
        {
            throw new ArgumentException("The game did not expose the substitute's person reference.");
        }

        var drag = new Record();
        drag.Add(Id("DragData"), TypedValue.Create((uint)Number(rows[from], "Position")!.Value));
        drag.Add(Id("DragDropExtraData1"), TypedValue.Create(true));
        drag.Add(Id("DragDropExtraData3"), TypedValue.Create(1u));
        drag.Add(Id("DragDropExtraData2"), TypedValue.Create(Number(rows[from], "TeamSelectionIndex")!.Value));
        var drop = new Record();
        drop.Add(Id("DropData"), TypedValue.CreateCopyFrom(person!));
        drop.Add(Id("DragDropExtraData1"), TypedValue.Create(true));
        drop.Add(Id("DragDropExtraData3"), TypedValue.Create(true));
        drop.Add(Id("DragDropExtraData2"), TypedValue.Create(to));
        var swap = new Record();
        swap.Add(Id("DragData"), TypedValue.Create<Record>(drag));
        swap.Add(Id("DropData"), TypedValue.Create<Record>(drop));
        return TypedValue.Create<Record>(swap);
    }

    private static async Task<(string? Period, bool? Pending)> MatchStatusAsync(TimeSpan timeout)
    {
        var home = await MatchControlState.ReadPropertiesAsync(new DataQuery("Match", ["IsHomeTeamHuman"], WithHumanAndTeam: true), timeout);
        if (home[0].Value is not bool isHome)
        {
            throw new ArgumentException("The game did not identify which side the human controls.");
        }

        var status = await MatchControlState.ReadPropertiesAsync(new DataQuery("Match", [Period, Pending],
            WithHumanAndTeam: true, Contexts: [new ContextLiteral("isHomeTeam", isHome)]), timeout);
        return (Value(status, Period) as string, Value(status, Pending) as bool?);
    }

    private static Task<IReadOnlyList<PropertyBinding>> PlayerAsync(int id, TimeSpan timeout) =>
        MatchControlState.ReadPropertiesAsync(new DataQuery("Match", [CameOn, CameOff, IsSub, Red, PlayerName, "Player"],
            BasePath: $"MatchPlayers[UniqueId={id}].player", WithHumanAndTeam: true), timeout);

    private static Dictionary<int, int> SelectedPositions(IEnumerable<TypedValue> rows) => rows
        .Select(row => (Id: IdOfPlayer(row), Mask: Number(row, "Position")))
        .Where(row => row.Id is > 0 && row.Mask is > 0).ToDictionary(row => row.Id!.Value, row => row.Mask!.Value);

    private static TypedValue[] PositionRows(MatchControlState state) => TypedValueReader.AsList(state.Property(Positions).CapturedValue)?.ToArray()
        ?? throw new InvalidOperationException("The game did not expose its live tactical positions.");

    private static int? IdOfPlayer(TypedValue row)
    {
        var matchPlayer = TypedValueReader.AsReference(TypedValueReader.Field(row, "MatchPlayer"));
        return matchPlayer is not null && TypedValueReader.ReadReference(matchPlayer).GetValueOrDefault("ids") is Dictionary<string, int> ids
            ? ids.GetValueOrDefault("UniqueId") : null;
    }

    private static int? Number(TypedValue row, string name) => TypedValueReader.Read(TypedValueReader.Field(row, name)) is { } value ? Convert.ToInt32(value) : null;
    private static int? Int(IReadOnlyList<PropertyBinding> values, string path) => Value(values, path) is { } v ? Convert.ToInt32(v) : null;
    private static object? Value(IReadOnlyList<PropertyBinding> values, string path) => values.Single(value => value.Path == path).Value;
    private static uint Id(string key) => IdentifierCatalog.TryIdOf(key) ?? throw new InvalidOperationException($"The game has no property named {key}.");
}
