using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class DataHubMappingTests
{
    private static BridgeObservationDto Visual(string graphType, string? summary = "Above average.") => new()
    {
        GraphType = graphType,
        PerformanceSummaryExtended = summary,
        TimeFrame = "This Season",
        DataPointList =
        [
            new BridgeDataPointDto
            {
                StatNameLabel = "Conceded per Game",
                StatNameLabelShort = "Conc/Gm",
                IsNegativeVariableType = true,
                SubjectStatValue = 0.9090909361839294,
                ComparisonStatValue = 1.4227275848388672,
                MinStatValue = 0.2926363945007324,
                MaxStatValue = 2.552818775177002
            }
        ]
    };

    [Fact]
    public void An_area_keeps_its_stats_rounded_with_the_league_average()
    {
        var area = DataHubMapping.Area(Visual("Team Defending"));

        var stat = Assert.Single(area!.Stats);
        Assert.Equal("Team Defending", area.Area);
        Assert.Equal("This Season", area.TimeFrame);
        Assert.Equal("Conceded per Game", stat.Name);
        Assert.Equal("Conc/Gm", stat.ShortName);
        Assert.Equal(0.91, stat.Value);
        Assert.Equal(1.42, stat.Average);
        Assert.Equal(0.29, stat.Min);
        Assert.Equal(2.55, stat.Max);
        Assert.True(stat.LowerIsBetter);
    }

    [Fact]
    public void A_missing_or_empty_visual_is_no_area()
    {
        Assert.Null(DataHubMapping.Area(null));
        Assert.Null(DataHubMapping.Area(new BridgeObservationDto { GraphType = "" }));
    }

    [Fact]
    public void Key_findings_skip_empty_records()
    {
        var findings = DataHubMapping.Findings(
        [
            new BridgeKeyFindingDto { ObservationData = Visual("Defending - Defenders", "Milenković is well above average.") },
            new BridgeKeyFindingDto { ObservationData = Visual("", "") },
            new BridgeKeyFindingDto()
        ]);

        var finding = Assert.Single(findings);
        Assert.Equal("Defending - Defenders", finding.Topic);
        Assert.Equal("Milenković is well above average.", finding.Summary);
        Assert.Single(finding.Stats);
    }
}
