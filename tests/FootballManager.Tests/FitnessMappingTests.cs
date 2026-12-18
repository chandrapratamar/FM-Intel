using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class FitnessMappingTests
{
    [Fact]
    public void A_fit_player_has_no_injury()
    {
        var fitness = FitnessMapping.Player(new BridgeFitnessDto
        {
            Name = "Emiliano Martínez",
            IsInjured = false,
            CurrentInjury = new BridgeInjuryDto { IsActive = false, InjuryReturnMinutesRecommendedForNextMatch = "Not recommended to be selected" }
        });

        Assert.Null(fitness.Injury);
    }

    [Fact]
    public void An_injured_player_carries_the_injury()
    {
        var fitness = FitnessMapping.Player(new BridgeFitnessDto
        {
            Name = "Marco Palestra",
            IsInjured = true,
            InjuryRiskFactorReason = "Recent injury",
            CurrentInjury = new BridgeInjuryDto
            {
                IsActive = true,
                InjuryDescription = "A tight groin",
                InjuryReturnDays = 1,
                InjuryDurationLong = "Expected to return in 1 day"
            }
        });

        Assert.Equal("A tight groin", fitness.Injury!.Description);
        Assert.Equal(1, fitness.Injury.ReturnDays);
        Assert.Equal("Recent injury", fitness.InjuryRiskReason);
    }

    [Fact]
    public void Empty_texts_become_null()
    {
        var fitness = FitnessMapping.Player(new BridgeFitnessDto { InjuryRiskFactorReason = "" });

        Assert.Null(fitness.InjuryRiskReason);
    }
}
