using FootballManager.Domain.Players;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads a single player's profile from the running game.</summary>
public interface IPlayerGameClient
{
    Task<PlayerProfile?> GetPlayerAsync(
        int playerId,
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeReport,
        CancellationToken cancellationToken = default);
}
