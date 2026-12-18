using FootballManager.Domain.Players;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the Medical Centre. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface IFitnessGameClient
{
    /// <summary>The user's first team with each player's condition, load, injury risk and current injury.</summary>
    Task<SquadFitness> GetFitnessAsync(CancellationToken cancellationToken = default);
}
