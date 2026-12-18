using FootballManager.Application.Exceptions;
using FootballManager.Infrastructure.Dtos.Training;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class TrainingSquadTests
{
    [Fact]
    public void A_squad_with_training_data_passes()
    {
        TrainingSquad.RequireRead(
        [
            new BridgePlayerTrainingDto { Name = "Josh Acheampong", PositionChoice = 0, FocusCanEdit = true, IntensityCanEdit = true },
            new BridgePlayerTrainingDto { Name = "Marco Palestra", PositionChoice = 0, FocusCanEdit = false, IntensityCanEdit = false }
        ]);
    }

    [Fact]
    public void A_player_the_game_sent_without_training_data_fails_the_read_instead_of_showing_locks()
    {
        var error = Assert.Throws<GameUnavailableException>(() => TrainingSquad.RequireRead(
        [
            new BridgePlayerTrainingDto { Name = "Emiliano Martínez", PositionChoice = 0, FocusCanEdit = true, IntensityCanEdit = true },
            new BridgePlayerTrainingDto { Id = 2000184611, Name = "Josh Acheampong" }
        ]));

        Assert.Contains("Josh Acheampong", error.Message);
    }
}
