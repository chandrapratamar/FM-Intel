using FM.GamePlugin;
using FM.UI;
using FootballManager.Plugin.Data;
using SI.Core;

namespace FootballManager.Plugin.Writes;

internal static class MatchTweaks
{
    private const string Active = "TacticActiveTweaks";
    private const string Pending = "TacticPendingTweakOps";
    private const string Instructions = "BaselineTeamInstructions";
    private const string Mentality = "BaselineMentality";
    private const string Team = "Team";
    private const string TweakId = "TacticTweakID";
    private const string TargetIndex = "TacticTweakTargetPlayerIndex";
    private const string PendingKind = "TacticTweakPendingOpKind";
    private static readonly string[] AvailabilityPaths = [Active, Pending, Instructions, Mentality, Team];

    public static async Task<string> ReadAsync(bool activeOnly, TimeSpan timeout)
    {
        var state = await MatchControlState.ReadAsync(activeOnly ? [Active] : AvailabilityPaths, timeout);
        if (state is null)
        {
            return Json.Serialize(new { matchActive = false });
        }

        return await MainThreadDispatcher.RunAsync(() =>
        {
            var active = Rows(state, Active);
            return Json.Serialize(new
            {
                matchActive = true,
                matchKey = state.Key,
                tweaks = activeOnly ? ActiveTweaks(active) : AvailableTweaks(state, active)
            });
        });
    }

    public static async Task<string> ChangeAsync(string key, bool remove, bool dryRun, bool confirmed, string? matchKey, TimeSpan timeout)
    {
        if (!Enum.TryParse<TacticalTweak>(key, out var id) || id == TacticalTweak.Invalid || id.ToString() != key)
        {
            throw new ArgumentException("Use a Tactical Tweak identifier returned by get_available_tactical_tweaks.");
        }

        if (!dryRun)
        {
            WriteGuard.EnsureConfirmed(confirmed);
        }

        await MatchControlState.Changes.WaitAsync(MainThreadDispatcher.RequestExpiry.Value);
        try
        {
            var state = await MatchControlState.ReadAsync(AvailabilityPaths, timeout)
                        ?? throw new ArgumentException("There is no active match you can change.");
            if (!dryRun)
            {
                state.EnsureSameMatch(matchKey);
            }

            var label = await MainThreadDispatcher.RunAsync(() => ValidateAndSend(state, id, remove, !dryRun));
            var outcome = dryRun ? "Planned" : await ObserveAsync(state.Key, id, remove, timeout);
            return Json.Serialize(new { matchActive = true, matchKey = state.Key, tweakId = key, label, dryRun, outcome });
        }
        finally
        {
            MatchControlState.Changes.Release();
        }
    }

    private static string ValidateAndSend(MatchControlState state, TacticalTweak id, bool remove, bool send)
    {
        var entries = StaticDataRequestHandler.GetTeamTweakEntries();
        var entry = entries.ToArray().SingleOrDefault(option => option.TweakID == id)
                    ?? throw new ArgumentException("This operation requires a team Tactical Tweak.");
        var active = Rows(state, Active);
        var pending = Rows(state, Pending);
        if (HasTeamTweak(pending, id))
        {
            throw new ArgumentException("This Tactical Tweak already has a pending change.");
        }

        if (HasTeamTweak(active, id) != remove)
        {
            throw new ArgumentException(remove ? "This Tactical Tweak is not active." : "This Tactical Tweak is already active.");
        }

        if (!remove && (Disabled(state, id) || HasConflict(entry, active, pending)))
        {
            throw new ArgumentException("This Tactical Tweak is unavailable for the current tactic or conflicts with a tweak already in use.");
        }

        if (send)
        {
            // The drop-down sends a team payload with a null player. Only apply includes conflict IDs.
            var payload = TacticalTweakHandlerModule.BuildTweakInteropPayload(entry, null, TacticalTweakOrigin.Dropdown, !remove);
            var action = remove ? InteropEventIDs.EventFmxRemoveTweak : InteropEventIDs.EventFmxApplyTweak;
            state.Send(action, payload);
        }

        return TacticalTweakHandlerModule.ResolveTweakName((int)id);
    }

    private static async Task<string> ObserveAsync(string key, TacticalTweak id, bool remove, TimeSpan timeout)
    {
        MatchControlState? state;
        try
        {
            state = await MatchControlState.ReadAsync([Active, Pending], timeout);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return "Unverified";
        }

        if (state is null || state.Key != key || state.Property(Active).Value is not List<object?> active
            || state.Property(Pending).Value is not List<object?> pending)
        {
            return "Unverified";
        }

        if (HasTeamTweak(pending.OfType<IReadOnlyDictionary<string, object?>>(), id))
        {
            return "Queued";
        }

        return HasTeamTweak(active.OfType<IReadOnlyDictionary<string, object?>>(), id) != remove ? "Completed" : "Dispatched";
    }

    private static object[] AvailableTweaks(MatchControlState state, IReadOnlyDictionary<string, object?>[] active)
    {
        var pending = Rows(state, Pending);
        var team = TypedValueReader.AsReference(state.Property(Team).CapturedValue)?.TryCast<TeamReference>()
                   ?? throw new InvalidOperationException("The game didn't send the controlled team record.");
        var options = StaticDataRequestHandler.GetTeamTweakEntries().ToArray();
        var individuals = StaticDataRequestHandler.GetIndividualTweakEntries(TacticalTweakCategory.Outfield).ToArray()
            .Concat(StaticDataRequestHandler.GetIndividualTweakEntries(TacticalTweakCategory.Goalkeeper).ToArray())
            .DistinctBy(entry => entry.TweakID);

        return options.Select(entry =>
        {
            var isActive = HasTeamTweak(active, entry.TweakID);
            var operation = pending.FirstOrDefault(row => IsTeamTweak(row, entry.TweakID));
            var canChange = operation is null && (isActive || !Disabled(state, entry.TweakID) && !HasConflict(entry, active, pending));
            return Describe(entry, team, isActive, canChange && !isActive, canChange && isActive, PendingOf(operation));
        }).Concat(individuals.Select(entry => Describe(entry, team, null, null, null, null))).ToArray();
    }

    private static object Describe(TacticalTweakEntry entry, TeamReference team, bool? active, bool? canApply, bool? canRemove, string? pending)
    {
        return new
        {
            tweakId = entry.TweakID.ToString(),
            label = TacticalTweakHandlerModule.ResolveTweakName((int)entry.TweakID),
            description = entry.BuildDescription(team),
            scope = entry.Axis.ToString(),
            category = entry.Category.ToString(),
            active,
            canApply,
            canRemove,
            pending
        };
    }

    private static object[] ActiveTweaks(IEnumerable<IReadOnlyDictionary<string, object?>> active) => active.Select(row =>
    {
        var id = Number(row, TweakId);
        var target = Number(row, TargetIndex);
        return (object)new
        {
            tweakId = Enum.IsDefined(typeof(TacticalTweak), (byte)id) ? ((TacticalTweak)id).ToString() : id.ToString(),
            label = TacticalTweakHandlerModule.ResolveTweakName(id),
            scope = target < 0 ? "Team" : "Individual",
            targetSelectionIndex = target < 0 ? (int?)null : target,
            active = true,
            pending = PendingOf(row)
        };
    }).ToArray();

    private static bool Disabled(MatchControlState state, TacticalTweak id)
    {
        var instructions = state.Property(Instructions).CapturedValue;
        var mentality = state.Property(Mentality).CapturedValue;
        if (instructions is null || mentality is null)
        {
            throw new InvalidOperationException("The game didn't send the baseline tactic needed to check this tweak.");
        }

        return TacticalTweakVisualFunctions.IsTweakDisabled(TypedValue.Create((int)id), instructions, mentality, 0);
    }

    private static bool HasConflict(TacticalTweakEntry entry, params IReadOnlyDictionary<string, object?>[][] states) =>
        entry.ConflictSet.Any(conflict => conflict is not null && states.Any(rows => HasTeamTweak(rows, conflict.TweakID)));

    private static IReadOnlyDictionary<string, object?>[] Rows(MatchControlState state, string path) =>
        state.Property(path).Value is List<object?> rows
            ? rows.Cast<IReadOnlyDictionary<string, object?>>().ToArray()
            : throw new InvalidOperationException($"The game didn't send '{path}'.");

    private static bool HasTeamTweak(IEnumerable<IReadOnlyDictionary<string, object?>> rows, TacticalTweak id) =>
        rows.Any(row => IsTeamTweak(row, id));

    private static bool IsTeamTweak(IReadOnlyDictionary<string, object?> row, TacticalTweak id) =>
        Number(row, TweakId) == (int)id && Number(row, TargetIndex) < 0;

    private static string? PendingOf(IReadOnlyDictionary<string, object?>? row) => row is null ? null
        : (TacticalTweakPendingOpKind)Number(row, PendingKind) switch
        {
            TacticalTweakPendingOpKind.Apply => "Apply",
            TacticalTweakPendingOpKind.Remove => "Remove",
            _ => null
        };

    private static int Number(IReadOnlyDictionary<string, object?> row, string key) =>
        row.TryGetValue(key, out var value) && value is not null
            ? Convert.ToInt32(value)
            : throw new InvalidOperationException($"The game did not provide '{key}' in its Tactical Tweak record.");
}
