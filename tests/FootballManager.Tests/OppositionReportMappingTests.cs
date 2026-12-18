using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class OppositionReportMappingTests
{
    [Fact]
    public void A_report_point_keeps_topic_and_sentence()
    {
        var notes = OppositionReportMapping.Notes(
        [
            new BridgeProConDto { ProConsShortString = "Corners", ProConsLongString = "The squad tend to lack good corner-taking." }
        ]);

        Assert.Equal("Corners", notes[0].Topic);
        Assert.Equal("The squad tend to lack good corner-taking.", notes[0].Detail);
    }

    [Fact]
    public void Report_sentences_lose_doubled_spaces_and_blank_points_are_dropped()
    {
        var notes = OppositionReportMapping.Notes(
        [
            new BridgeProConDto { ProConsShortString = "Defence", ProConsLongString = "Daniel Muñoz  is a very good option." },
            new BridgeProConDto { ProConsShortString = "Empty", ProConsLongString = " " }
        ]);

        Assert.Equal("Daniel Muñoz is a very good option.", Assert.Single(notes).Detail);
    }

    [Fact]
    public void A_ban_keeps_reason_matches_left_and_scope()
    {
        var ban = OppositionReportMapping.Ban(
            new BridgeBanDto
            {
                ActiveBanReason = "Sending off",
                ActiveBanMatchesRemaining = 1,
                BanScope = new BridgeBanScopeDto { BanScopeString = "English" }
            },
            new BridgeReportPlayerDto { Id = 18110473, Name = "Maxim De Cuyper" });

        Assert.Equal("Maxim De Cuyper", ban.Name);
        Assert.Equal("Sending off", ban.Reason);
        Assert.Equal(1, ban.MatchesRemaining);
        Assert.Equal("English", ban.Scope);
    }
}
