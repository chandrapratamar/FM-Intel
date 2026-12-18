using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Players;

namespace FootballManager.Application.Services;

public interface IFitnessService
{
    /// <summary>The user's first team as the Medical Centre sees it, highest injury risk first.</summary>
    Task<Result<SquadFitness>> GetFitnessAsync(CancellationToken cancellationToken = default);
}

public class FitnessService(IFitnessGameClient gameClient) : IFitnessService
{
    public async Task<Result<SquadFitness>> GetFitnessAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var fitness = await gameClient.GetFitnessAsync(cancellationToken);

            return Result.Ok(new SquadFitness
            {
                TeamName = fitness.TeamName,
                Players = fitness.Players.OrderByDescending(player => player.InjuryRisk ?? 0).ToList()
            });
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SquadFitness>(new GameUnavailableError(exception.Message));
        }
    }
}
