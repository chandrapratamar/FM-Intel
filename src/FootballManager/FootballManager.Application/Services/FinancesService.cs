using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Finances;

namespace FootballManager.Application.Services;

public interface IFinancesService
{
    /// <summary>The user's club's finances, as its finance screens show them.</summary>
    Task<Result<ClubFinances>> GetFinancesAsync(CancellationToken cancellationToken = default);
}

public class FinancesService(IFinancesGameClient gameClient) : IFinancesService
{
    public async Task<Result<ClubFinances>> GetFinancesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetFinancesAsync(cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<ClubFinances>(new GameUnavailableError(exception.Message));
        }
    }
}
