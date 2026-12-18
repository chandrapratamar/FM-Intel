using FootballManager.Domain.Matches;

namespace FootballManager.Application.Interfaces;

public interface IMatchControlsGameClient
{
    Task<IReadOnlyList<MatchTweak>?> GetTweaksAsync(bool active, CancellationToken cancellationToken);
    Task<MatchAction> ChangeTweakAsync(string tweakId, bool remove, bool apply, string? matchKey, CancellationToken cancellationToken);
    Task<MatchShoutOptions?> GetShoutsAsync(CancellationToken cancellationToken);
    Task<MatchAction> ApplyShoutAsync(int shoutId, int? playerId, bool apply, string? matchKey, CancellationToken cancellationToken);
    Task<MatchAction> SubstituteAsync(int playerOutId, int playerInId, bool apply, string? matchKey, CancellationToken cancellationToken);
}
