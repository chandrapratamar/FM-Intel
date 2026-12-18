using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class FormationAnalysisMappingTests
{
    [Fact]
    public void A_row_keeps_the_game_numbers()
    {
        var usage = FormationAnalysisMapping.Usage(new BridgeFormationRowDto
        {
            FormationType = "5-2-2-1 DM AM",
            FormationUsedMinutes = 141,
            FormationUsedPercentage = 7.894736289978027,
            FormationStarted = 2,
            ChancesCreated = 1,
            FormationChancesFrequency = 141
        });

        Assert.Equal("5-2-2-1 DM AM", usage.Formation);
        Assert.Equal(141, usage.Minutes);
        Assert.Equal(7.9, usage.MinutesPercentage);
        Assert.Equal(2, usage.Starts);
        Assert.Equal(1, usage.Chances);
        Assert.Equal(141, usage.MinutesPerChance);
    }

    [Fact]
    public void No_chances_gives_no_minutes_per_chance()
    {
        var usage = FormationAnalysisMapping.Usage(new BridgeFormationRowDto
        {
            FormationType = "5-2-2-1 DM AM",
            FormationUsedMinutes = 75,
            ChancesCreated = 0,
            FormationChancesFrequency = 0
        });

        Assert.Null(usage.MinutesPerChance);
    }

    [Fact]
    public void Shapes_come_most_used_first()
    {
        var phases = FormationAnalysisMapping.Phases(new BridgeFormationPhasesDto
        {
            InPossessionFormations =
            [
                new BridgeFormationRowDto { FormationType = "A", FormationUsedMinutes = 10 },
                new BridgeFormationRowDto { FormationType = "B", FormationUsedMinutes = 900 }
            ]
        });

        Assert.Equal(["B", "A"], phases.InPossession.Select(u => u.Formation));
        Assert.Empty(phases.OutOfPossession);
    }
}
