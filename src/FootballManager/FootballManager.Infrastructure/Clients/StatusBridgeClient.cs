using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Status;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Status;

namespace FootballManager.Infrastructure.Clients;

// The game's state in two reads: the date and whether it's processing, from the game; the club, from the user's
// manager, which the game can't give while no save is open.
internal sealed class StatusBridgeClient(GameBridge bridge) : IStatusGameClient
{
    public async Task<GameStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var state = await bridge.GetRecordAsync<BridgeGameStateDto>(
            BridgeQuery.FromGame().Props([PreparationConstants.CurrentGameDate, PreparationConstants.GameProcessing]),
            cancellationToken);

        BridgeManagerClubDto? club;

        try
        {
            club = (await bridge.GetRecordAsync<BridgeManagerClubDto>(
                BridgeQuery.FromHuman().Props([PreparationConstants.ClubName, PreparationConstants.ClubId]), cancellationToken)).Values;
        }
        catch (GameUnavailableException)
        {
            // The plugin refuses reads on the manager while no save is loaded.
            club = null;
        }

        return new GameStatus
        {
            IsGameRunning = true,
            IsSaveLoaded = club?.Club is not null,
            Club = club?.Club,
            ClubId = club?.ClubId is > 0 ? club.ClubId : null,
            GameDate = state.Values.Date,
            IsProcessing = state.Values.IsProcessing
        };
    }
}
