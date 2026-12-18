using FootballManager.Domain.Matches;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's match while it's being played. Throws <see cref="Exceptions.GameUnavailableException"/> when the
/// game can't be reached.
/// </summary>
public interface ILiveMatchGameClient
{
    /// <summary>The user's match as it stands, or null when none is being played.</summary>
    Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default);
}
