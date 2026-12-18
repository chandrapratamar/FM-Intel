using System.Collections.Concurrent;

namespace FootballManager.Infrastructure.Clients;

// Where a competition last listed each player, kept for the life of the process, so scouting and shortlisting reach a
// player found with get_competition_stats or get_expiring_contracts_by_league: his row in a stat's table, or his place in one of
// its teams' squads (by his id). Tables reorder as matches are played and players change clubs, so a place is checked to
// still hold the player before it's used.
internal sealed class CompetitionPlaces
{
    private readonly ConcurrentDictionary<int, PlayerPlace> _places = new();

    public void Remember(int playerId, PlayerPlace place)
    {
        _places[playerId] = place;
    }

    public PlayerPlace? Of(int playerId)
    {
        return _places.TryGetValue(playerId, out var place) ? place : null;
    }
}
