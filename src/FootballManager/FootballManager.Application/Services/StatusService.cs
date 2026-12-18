using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Status;

namespace FootballManager.Application.Services;

public interface IStatusService
{
    /// <summary>The game's state; a game that doesn't answer is reported as not running, not as an error.</summary>
    Task<Result<GameStatus>> GetStatusAsync(CancellationToken cancellationToken = default);
}

public class StatusService(IStatusGameClient gameClient) : IStatusService
{
    public async Task<Result<GameStatus>> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetStatusAsync(cancellationToken));
        }
        catch (GameUnavailableException)
        {
            return Result.Ok(new GameStatus { IsGameRunning = false });
        }
    }
}
