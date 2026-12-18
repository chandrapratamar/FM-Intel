using System.Globalization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Clients;

// A /get query for the plugin: the record to read from (a root, optionally a base path under it), what to fan out over
// (a list's items and/or a range of context values), the contexts to pass, and the property paths to read.
internal sealed class BridgeQuery
{
    // A write reads the value before and after, a few frames each.
    private const string WriteTimeoutMs = "8000";

    private readonly List<(string Name, string Value)> _parameters = [];
    private readonly List<string> _paths = [];

    private BridgeQuery(string root)
    {
        Add("root", root);
    }

    public static BridgeQuery FromHuman()
    {
        return new BridgeQuery(GameConstants.HumanRoot);
    }

    /// <summary>The game itself, which holds what isn't anyone's: the menu actions a record offers.</summary>
    public static BridgeQuery FromGame()
    {
        return new BridgeQuery(GameConstants.GameRoot);
    }

    /// <summary>The match being played, as the match screen holds it; the game takes it down at the final whistle.</summary>
    public static BridgeQuery FromLiveMatch()
    {
        return new BridgeQuery(LiveMatchConstants.Root);
    }

    /// <summary>
    /// The tactic the team plays. Reads pass the user's manager and team as contexts, like the game's screens; writes
    /// don't, like the tactics screen's controls.
    /// </summary>
    public static BridgeQuery OnActiveTactic(bool forWrite = false)
    {
        var query = FromHuman().Base(TacticConstants.Tactic).Context(TacticConstants.TacticFlag, true);
        return forWrite ? query : query.WithHumanAndTeam();
    }

    public BridgeQuery Base(string path) => Add("base", path);

    public BridgeQuery List(string path) => Add("list", path);

    public BridgeQuery Index(int index) => Add("index", Format(index));

    /// <summary>Reads only the list's first <paramref name="take"/> items; the answer's total is the whole list's size.</summary>
    public BridgeQuery Take(int take) => Add("take", Format(take));

    /// <summary>Starts the list's page after its first <paramref name="skip"/> items.</summary>
    public BridgeQuery Skip(int skip) => Add("skip", Format(skip));

    /// <summary>Passes each list item as the named context instead of reading from it.</summary>
    public BridgeQuery ItemAs(string context) => Add("itemAs", context);

    /// <summary>Reads once per value of the named context, from <paramref name="from"/> to <paramref name="to"/>.</summary>
    public BridgeQuery Each(string context, int from, int to) => Add("each", $"{context}:{Format(from)}:{Format(to)}");

    public BridgeQuery Context(string name, bool value) => Add("ctx", $"{name}:{(value ? "true" : "false")}");

    // Text goes in single quotes, as the plugin reads a text literal.
    public BridgeQuery Context(string name, string text) => Add("ctx", $"{name}:'{text}'");

    public BridgeQuery Context(string name, long value) => Add("ctx", $"{name}:{Format(value)}");

    // An unsigned id as the game types it (an action's ID).
    public BridgeQuery Context(string name, uint value) => Add("ctx", $"{name}:u:{Format(value)}");

    // Masks use all 64 bits; the plugin takes them as signed and hands the game the same bits.
    public BridgeQuery Context(string name, ulong value) => Context(name, unchecked((long)value));

    /// <summary>Passes the record at <paramref name="path"/> under the root as the named context.</summary>
    public BridgeQuery Ref(string name, string path) => Add("ref", $"{name}:{path}");

    /// <summary>
    /// Passes the record at <paramref name="path"/> under <paramref name="root"/> (the user's manager, or the game),
    /// whatever this query's root, as the one item of a list: the form of the "Records" a menu action applies to.
    /// </summary>
    public BridgeQuery RefList(string name, string root, string path) => Add("refList", $"{name}:{root}/{path}");

    /// <summary>Passes the user's manager and team as "human" and "team", as the game's own screens do.</summary>
    public BridgeQuery WithHumanAndTeam() => Add("contexts", "true");

    /// <summary>Sizes a fixture list like the game's fixtures screen: the season so far and the next few matches.</summary>
    public BridgeQuery FixtureWindow()
    {
        return Context(MatchConstants.PreviousAmount, MatchConstants.PreviousMatches)
            .Context(MatchConstants.FutureAmount, MatchConstants.UpcomingMatches)
            .Context(MatchConstants.FixturePadding, 0)
            .Context(MatchConstants.YearIndex, 0);
    }

    public BridgeQuery Props(IEnumerable<string> paths)
    {
        _paths.AddRange(paths);
        return this;
    }

    public override string ToString()
    {
        return Url("/get", _parameters.Append((Name: "props", Value: string.Join(',', _paths))));
    }

    /// <summary>
    /// A write to the record this query reads, with its contexts: the plugin's /set (path, value) or /native (event,
    /// field). Writes are confirmed here: the caller has the user's agreement by the time it writes.
    /// </summary>
    public string ToWrite(string endpoint, params (string Name, string Value)[] parameters)
    {
        return Write(endpoint, [.. _parameters, .. parameters]);
    }

    /// <summary>A write that takes no record, e.g. the plugin's /move or /pick.</summary>
    public static string Write(string endpoint, IEnumerable<(string Name, string Value)> parameters)
    {
        return Url(endpoint, parameters.Append(("confirm", "true")).Append(("timeoutMs", WriteTimeoutMs)));
    }

    private static string Url(string endpoint, IEnumerable<(string Name, string Value)> parameters)
    {
        return $"{endpoint}?{string.Join('&', parameters.Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value)}"))}";
    }

    private BridgeQuery Add(string name, string value)
    {
        _parameters.Add((name, value));
        return this;
    }

    private static string Format(long value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}
