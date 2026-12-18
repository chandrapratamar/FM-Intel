using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Matches;

namespace FootballManager.Application.Services;

public sealed class MatchControlsService(IMatchControlsGameClient game)
{
    public Task<Result<IReadOnlyList<MatchTweak>>> GetTweaksAsync(bool active, CancellationToken cancellationToken) =>
        ReadAsync(() => game.GetTweaksAsync(active, cancellationToken));

    public Task<Result<MatchShoutOptions>> GetShoutsAsync(CancellationToken cancellationToken) =>
        ReadAsync(() => game.GetShoutsAsync(cancellationToken));

    private static async Task<Result<T>> ReadAsync<T>(Func<Task<T?>> read) where T : class
    {
        try
        {
            var value = await read();
            return value is null ? Result.Fail<T>(new EntityDoesNotExistError()) : Result.Ok(value);
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<T>(new ValidationError("match", [exception.Message]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<T>(new GameUnavailableError(exception.Message));
        }
    }

    public Task<Result<MatchAction>> ChangeTweakAsync(string tweakId, bool remove, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(tweakId))
        {
            return Task.FromResult(Result.Fail<MatchAction>(new ValidationError(nameof(tweakId), ["Supply a Tactical Tweak identifier."])));
        }

        return ExecuteAsync(() => game.ChangeTweakAsync(tweakId, remove, apply, matchKey, cancellationToken),
            nameof(tweakId), apply, matchKey);
    }

    public Task<Result<MatchAction>> ApplyShoutAsync(int shoutId, int? playerId, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        if (shoutId <= 0 || playerId is <= 0)
        {
            return Task.FromResult(Result.Fail<MatchAction>(new ValidationError(nameof(shoutId), ["Supply positive shout and player identifiers."])));
        }

        return ExecuteAsync(() => game.ApplyShoutAsync(shoutId, playerId, apply, matchKey, cancellationToken), nameof(shoutId), apply, matchKey);
    }

    public Task<Result<MatchAction>> SubstituteAsync(int playerOutId, int playerInId, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        if (playerOutId <= 0 || playerInId <= 0 || playerOutId == playerInId)
        {
            return Task.FromResult(Result.Fail<MatchAction>(new ValidationError(nameof(playerInId), ["Supply two different positive player identifiers."])));
        }

        return ExecuteAsync(() => game.SubstituteAsync(playerOutId, playerInId, apply, matchKey, cancellationToken), nameof(playerInId), apply, matchKey);
    }

    private static async Task<Result<MatchAction>> ExecuteAsync(Func<Task<MatchAction>> run, string field, bool apply, string? matchKey)
    {
        if (apply && string.IsNullOrWhiteSpace(matchKey))
        {
            return Result.Fail<MatchAction>(new ValidationError(nameof(matchKey), ["Validate the action first and use the returned match key."]));
        }

        try
        {
            return Result.Ok(await run());
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<MatchAction>(new ValidationError(field, [exception.Message]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<MatchAction>(new GameUnavailableError(exception.Message));
        }
    }
}
