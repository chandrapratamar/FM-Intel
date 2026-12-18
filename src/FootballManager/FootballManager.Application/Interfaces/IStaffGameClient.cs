using FootballManager.Domain.Staff;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the user's club staff from the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface IStaffGameClient
{
    Task<ClubStaff> GetStaffAsync(bool includeAllTeams = false, CancellationToken cancellationToken = default);
}
