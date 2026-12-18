using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Players;

namespace FootballManager.Application.Services;

public interface IPlayerService
{
    /// <summary>
    /// Reads one player's profile from the running game, respecting fog of war: visible attributes, season stats,
    /// contract summary and scout report on request, and hidden ability/personality only when asked for.
    /// </summary>
    Task<Result<PlayerProfile>> GetPlayerAsync(
        int playerId,
        bool includeAttributes = true,
        bool includeStats = true,
        bool includeReport = true,
        bool includeHidden = false,
        CancellationToken cancellationToken = default);
}

public class PlayerService(IPlayerGameClient gameClient) : IPlayerService
{
    public async Task<Result<PlayerProfile>> GetPlayerAsync(
        int playerId,
        bool includeAttributes = true,
        bool includeStats = true,
        bool includeReport = true,
        bool includeHidden = false,
        CancellationToken cancellationToken = default)
    {
        if (playerId <= 0)
        {
            return Result.Fail<PlayerProfile>(new ValidationError("playerId", ["Player id must be a positive integer."]));
        }

        // Hidden values are never fetched unless asked for, so they can't leak into an answer by accident.
        var attributes = new List<AttributeDefinition>();

        if (includeAttributes)
        {
            attributes.AddRange(PlayerAttributes.Visible);
        }

        if (includeHidden)
        {
            attributes.AddRange(PlayerAttributes.Hidden);
        }

        PlayerProfile? profile;

        try
        {
            profile = await gameClient.GetPlayerAsync(
                playerId, attributes, includeHidden, includeStats, includeReport, cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<PlayerProfile>(new GameUnavailableError(exception.Message));
        }

        if (profile is null)
        {
            return Result.Fail<PlayerProfile>(new ValidationError("playerId",
                [$"No player with id {playerId} in the user's squad, scouting lists, teams or competitions read so far, " +
                 "nor in the database search (search for him with search_database first)."]));
        }

        profile.HiddenDataMasked = includeHidden && !profile.HasHiddenValues;
        return Result.Ok(profile);
    }
}
