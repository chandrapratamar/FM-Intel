using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class GoalAnalysisMappingTests
{
    [Fact]
    public void Goal_times_get_minute_labels_in_match_order()
    {
        var pattern = GoalAnalysisMapping.Pattern(new BridgeGoalDataDto
        {
            GoalTimes = new Dictionary<string, BridgeDisplayValueDto>
            {
                ["NinetyPlusMinutes"] = new() { DisplayValue = 2 },
                ["OneToFifteenMinutes"] = new() { DisplayValue = 8 }
            }
        }, assists: null);

        Assert.Equal(["1-15", "90+"], pattern.ByMinute.Keys);
        Assert.Equal(8, pattern.ByMinute["1-15"]);
    }

    [Fact]
    public void Shot_locations_lose_their_prefix()
    {
        var pattern = GoalAnalysisMapping.Pattern(new BridgeGoalDataDto
        {
            ShotLocationPitch = new Dictionary<string, BridgeShotLocationDto>
            {
                ["LocationSixYardBox"] = new() { SubjectStatValue = 21 }
            }
        }, assists: null);

        Assert.Equal(21, pattern.ByShotLocation["SixYardBox"]);
    }

    // As a French game wrote them: a placeholder in both goal analyses, a finding in each assist analysis.
    [Fact]
    public void The_placeholder_the_game_repeats_across_analyses_is_dropped_in_any_language()
    {
        const string placeholder = "Aucune donnée disponible";
        const string finding = "17 des 47 passes décisives effectuées lors des 37 derniers matchs l'ont été aux abords de la surface.";
        string[] scored = [placeholder];
        string[] assisted = [finding];
        string[] conceded = [placeholder];
        string[] assistedAgainst = ["Pas moins de 14 des 39 passes décisives concédées sont venues de passes courtes."];

        var placeholders = GoalAnalysisMapping.Placeholders(scored, assisted, conceded, assistedAgainst);
        var pattern = GoalAnalysisMapping.Pattern(
            new BridgeGoalDataDto { SummaryStrings = [.. scored] },
            new BridgeAssistDataDto { SummaryStrings = [.. assisted] },
            placeholders: placeholders);

        Assert.Equal([placeholder], placeholders);
        Assert.Equal([finding], pattern.Notes);
    }

    [Fact]
    public void A_sentence_repeated_within_one_analysis_is_no_placeholder_and_is_given_once()
    {
        string[] scored = ["24 of a total of 57 assists came from crosses.", "24 of a total of 57 assists came from crosses."];

        var placeholders = GoalAnalysisMapping.Placeholders(scored, null, null, null);
        var pattern = GoalAnalysisMapping.Pattern(new BridgeGoalDataDto { SummaryStrings = [.. scored] }, assists: null, placeholders: placeholders);

        Assert.Empty(placeholders);
        Assert.Equal(["24 of a total of 57 assists came from crosses."], pattern.Notes);
    }

    [Fact]
    public void Assists_lose_their_prefix_and_keep_types()
    {
        var pattern = GoalAnalysisMapping.Pattern(null, new BridgeAssistDataDto
        {
            AssistLocations = new Dictionary<string, double> { ["AssistLocationOwnHalf"] = 6 },
            AssistTypeDataList = [new BridgeLabelCountDto { DisplayValue = "Cross", PropertyValue = 24 }]
        });

        Assert.Equal(6, pattern.AssistsByLocation["OwnHalf"]);
        Assert.Equal(24, pattern.AssistsByType["Cross"]);
    }
}
