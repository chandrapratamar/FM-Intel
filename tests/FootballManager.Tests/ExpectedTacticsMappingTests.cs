using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class ExpectedTacticsMappingTests
{
    private static readonly Dictionary<string, string?> Names = new()
    {
        ["1146434657"] = "PassingStyleShorter",
        ["1329018200"] = "HigherDefensiveLine",
        ["99"] = null
    };

    [Fact]
    public void Instruction_ids_become_the_game_keys_and_unknown_ids_are_dropped()
    {
        var keys = ExpectedTacticsMapping.Instructions([1146434657, 99, 12345], Names);

        Assert.Equal(["PassingStyleShorter"], keys);
    }

    [Fact]
    public void A_team_without_a_manager_has_no_profile()
    {
        Assert.Null(ExpectedTacticsMapping.Manager(new BridgeManagerDto()));
    }

    [Fact]
    public void A_manager_keeps_preferences()
    {
        var manager = ExpectedTacticsMapping.Manager(new BridgeManagerDto
        {
            Name = "Oliver Glasner",
            PreferredFormation = "5-2-2-1 DM AM",
            PreferredMentality = "Balanced"
        });

        Assert.Equal("Oliver Glasner", manager!.Name);
        Assert.Equal("5-2-2-1 DM AM", manager.PreferredFormation);
        Assert.Equal("Balanced", manager.PreferredMentality);
    }

    [Fact]
    public void A_manager_keeps_personality_and_tendencies_as_the_game_words_them()
    {
        var manager = ExpectedTacticsMapping.Manager(new BridgeManagerDto
        {
            Name = "Oliver Glasner",
            Personality = "Spirited",
            TendsTo = [new BridgeTendencyDto { DisplayString = "Use counter-attacks" }, new BridgeTendencyDto()],
            TendsNotTo = null
        });

        Assert.Equal("Spirited", manager!.Personality);
        Assert.Equal(["Use counter-attacks"], manager.TendsTo);
        Assert.Empty(manager.TendsNotTo);
    }
}
