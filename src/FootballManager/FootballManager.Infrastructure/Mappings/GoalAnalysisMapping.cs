using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Dtos.Teams;

namespace FootballManager.Infrastructure.Mappings;

// The team report's goal analysis as the domain's: counts keyed by the game's labels, trimmed of prefixes that only
// repeat the topic, goal times in match order.
internal static class GoalAnalysisMapping
{
    private static readonly (string Key, string Label)[] Periods =
    [
        ("OneToFifteenMinutes", "1-15"), ("SixteenToThirtyMinutes", "16-30"), ("ThirtyOneToFortyFiveMinutes", "31-45"),
        ("FortySixToSixtyMinutes", "46-60"), ("SixtyOneToSeventyFiveMinutes", "61-75"),
        ("SeventySixToNinetyMinutes", "76-90"), ("NinetyPlusMinutes", "90+")
    ];

    private const string LocationPrefix = "Location";
    private const string AssistLocationPrefix = "AssistLocation";

    /// <summary>
    /// What the game writes where it has nothing to say ("No data available", "Aucune donnée disponible"): the same
    /// sentence in every analysis without data, in the game's display language, where a finding is specific to one
    /// analysis. So a sentence found in more than one of a team's analyses is that placeholder, whatever the language.
    /// </summary>
    public static IReadOnlySet<string> Placeholders(params IEnumerable<string>?[] summaries)
    {
        return summaries
            .SelectMany(summary => (summary ?? []).Select(Clean).Where(note => note.Length > 0).Distinct())
            .GroupBy(note => note)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();
    }

    /// <param name="placeholders">The team's placeholder sentences (<see cref="Placeholders"/>), left out of the notes.</param>
    public static GoalPattern Pattern(
        BridgeGoalDataDto? goals,
        BridgeAssistDataDto? assists,
        Dictionary<string, double>? positions = null,
        IReadOnlySet<string>? placeholders = null)
    {
        return new GoalPattern
        {
            ByMinute = Periods
                .Where(period => goals?.GoalTimes?.ContainsKey(period.Key) == true)
                .ToDictionary(period => period.Label, period => Count(goals!.GoalTimes![period.Key].DisplayValue)),
            ByShotLocation = (goals?.ShotLocationPitch ?? [])
                .ToDictionary(pair => Trim(pair.Key, LocationPrefix), pair => Count(pair.Value.SubjectStatValue)),
            ByShotType = Labelled(goals?.ShotTypeList),
            ByScorerPosition = (positions ?? []).ToDictionary(pair => pair.Key, pair => Count(pair.Value)),
            AssistsByLocation = (assists?.AssistLocations ?? [])
                .ToDictionary(pair => Trim(pair.Key, AssistLocationPrefix), pair => Count(pair.Value)),
            AssistsByType = Labelled(assists?.AssistTypeDataList),
            Notes = Notes([.. goals?.SummaryStrings ?? [], .. assists?.SummaryStrings ?? []], placeholders)
        };
    }

    public static List<SetPieceNote> SetPieces(List<BridgeSetPieceGraphDto>? graphs)
    {
        return (graphs ?? [])
            .Select(graph => new SetPieceNote
            {
                Topic = graph.GraphType ?? string.Empty,
                Note = Clean(graph.ObservationData?.PerformanceSummaryExtended ?? graph.ObservationData?.PerformanceSummary)
            })
            .Where(note => note.Note.Length > 0)
            .ToList();
    }

    private static Dictionary<string, int> Labelled(List<BridgeLabelCountDto>? rows)
    {
        return (rows ?? [])
            .Where(row => !string.IsNullOrWhiteSpace(row.DisplayValue))
            .GroupBy(row => row.DisplayValue!)
            .ToDictionary(group => group.Key, group => group.Sum(row => Count(row.PropertyValue)));
    }

    private static List<string> Notes(IEnumerable<string> notes, IReadOnlySet<string>? placeholders)
    {
        return notes.Select(Clean).Where(note => note.Length > 0 && placeholders?.Contains(note) != true).Distinct().ToList();
    }

    // The game breaks its findings into paragraphs; one line reads better.
    private static string Clean(string? text)
    {
        return string.Join(' ', (text ?? string.Empty).Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    private static int Count(double? value)
    {
        return (int)Math.Round(value ?? 0);
    }

    private static string Trim(string name, string prefix)
    {
        return name.StartsWith(prefix, StringComparison.Ordinal) && name.Length > prefix.Length ? name[prefix.Length..] : name;
    }
}
