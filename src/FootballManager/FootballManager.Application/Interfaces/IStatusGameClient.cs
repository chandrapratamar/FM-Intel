using FootballManager.Domain.Status;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the game's state. Throws <see cref="Exceptions.GameUnavailableException"/> when the game doesn't answer.</summary>
public interface IStatusGameClient
{
    Task<GameStatus> GetStatusAsync(CancellationToken cancellationToken = default);
}
