using FootballManager.Application.Exceptions;
using FootballManager.Infrastructure.Dtos.Training;

namespace FootballManager.Infrastructure.Mappings;

// When the game is busy it can send a squad player with his name but none of his training: no position choice and no
// edit flags. Mapped as-is, he would look locked by the staff, so the read fails instead and the caller can retry.
internal static class TrainingSquad
{
    public static void RequireRead(IReadOnlyCollection<BridgePlayerTrainingDto> squad)
    {
        var unread = squad
            .Where(player => player.PositionChoice is null && player.FocusCanEdit is null && player.IntensityCanEdit is null)
            .Select(player => player.Name ?? player.Id?.ToString() ?? "?")
            .ToList();

        if (unread.Count > 0)
        {
            throw new GameUnavailableException(
                $"The game didn't send the training of {string.Join(", ", unread)} (it may be busy). Try again.");
        }
    }
}
