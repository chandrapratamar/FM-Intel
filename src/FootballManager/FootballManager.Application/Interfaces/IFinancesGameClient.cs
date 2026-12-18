using FootballManager.Domain.Finances;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the club's finance screens. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface IFinancesGameClient
{
    /// <summary>The user's club's balance, budgets, wages, season accounts, debts and the game's projections.</summary>
    Task<ClubFinances> GetFinancesAsync(CancellationToken cancellationToken = default);
}
