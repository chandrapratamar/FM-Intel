using System.Security.Cryptography;
using System.Text;
using FootballManager.Plugin.Data;
using FM.GamePlugin;
using SI.Core;
using SI.Interop;

namespace FootballManager.Plugin.Writes;

// The live fixture and tactic are separate records. Always resolve the human's tactic in the live match,
// since the ordinary team tactic can also be bound while the match screen is up.
internal sealed record MatchControlState(string Key, string FixtureKey, TypedValue Target, IReadOnlyList<PropertyBinding> Bindings)
{
    private const string Live = "Team.NextFixture.IsLiveMatch";
    private const string HumanTeam = "Team.UniqueId";
    private static readonly DataQuery MatchTactic = new("Match", [], BasePath: "Tactic", WithHumanAndTeam: true);
    public static readonly SemaphoreSlim Changes = new(1);

    public PropertyBinding Property(string path) => Bindings.Single(binding => binding.Path == path);

    public static async Task<MatchControlState?> ReadAsync(IReadOnlyList<string> paths, TimeSpan timeout,
        IReadOnlyList<ContextLiteral>? literals = null)
    {
        var human = await MainThreadDispatcher.RunAcrossFramesAsync(
            () => PropertyRequest.Start(GameBindings.ValueOf(GameBindings.FindRoot(DataQueries.HumanRoot)), [Live, HumanTeam], []),
            request => request.IsComplete,
            request => request.FinishWithCaptures(), timeout);

        if (!human[0].Received)
        {
            // The live flag is also absent when there is no next fixture. A bound Match root in this case
            // can belong to a replay, so it cannot establish permission to send anything.
            return null;
        }

        if (human[0].Value is not true)
        {
            return null;
        }

        var fixture = await MainThreadDispatcher.RunAsync(FixtureIdentity);
        var (source, contexts) = await DataQueries.ResolveSourceAsync(MatchTactic with { Contexts = literals }, timeout);
        var captures = paths.Append(HumanTeam).Distinct().ToDictionary(path => path, _ => PropertyCapture.Value);
        var bindings = await MainThreadDispatcher.RunAcrossFramesAsync(
            () => PropertyRequest.Start(source, captures.Keys.ToArray(), contexts, captures),
            request => request.IsComplete,
            request => request.FinishWithCaptures(), timeout);

        if (!human[1].Received || human[1].Value is null || !Equals(bindings.Single(b => b.Path == HumanTeam).Value, human[1].Value))
        {
            throw new ArgumentException("The live match tactic does not belong to the team you control.");
        }

        return await MainThreadDispatcher.RunAsync(() =>
        {
            if (fixture != FixtureIdentity())
            {
                throw new ArgumentException("The live fixture changed while it was being read.");
            }

            return new MatchControlState(KeyOf(source), fixture, source, bindings);
        });
    }

    // The reference includes the fixture and the target team. Do not use the match clock as a version.
    private static string KeyOf(TypedValue source) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Json.Compact(TypedValueReader.Read(source)))));

    private static string FixtureIdentity() => GameBindings.ValueOf(GameBindings.FindRoot("Match")) is { } match
        ? KeyOf(match) : throw new ArgumentException("The live match record disappeared.");

    public static async Task<IReadOnlyList<PropertyBinding>> ReadPropertiesAsync(DataQuery query, TimeSpan timeout)
    {
        var (source, contexts) = await DataQueries.ResolveSourceAsync(query, timeout);
        return await MainThreadDispatcher.RunAcrossFramesAsync(
            () => PropertyRequest.Start(source, query.Paths, contexts, query.Paths.ToDictionary(path => path, _ => PropertyCapture.Value)),
            request => request.IsComplete,
            request => request.FinishWithCaptures(), timeout);
    }

    public void EnsureCurrentFixture()
    {
        if (FixtureKey != FixtureIdentity())
        {
            throw new ArgumentException("The live fixture changed. Read and plan the action again.");
        }
    }

    public void Send(InteropEventIDs action, TypedValue? payload, TypedValue? target = null)
    {
        EnsureCurrentFixture();
        var reference = TypedValueReader.AsReference(target ?? Target)
                        ?? throw new InvalidOperationException("The live match action target disappeared.");
        Subsystems.Get<GameInteropSubsystem>().SendEvent((uint)action, reference, payload);
    }

    public void EnsureSameMatch(string? expected)
    {
        if (!string.Equals(Key, expected, StringComparison.Ordinal))
        {
            throw new ArgumentException("The active match or controlled team changed. Read and plan the action again.");
        }
    }
}
