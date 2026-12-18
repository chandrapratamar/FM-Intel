using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Dtos.Matches;
using Mapster;

namespace FootballManager.Infrastructure.Mappings;

// The user's side of the match being played: their players' lines with each one's condition and minutes on and off,
// and the substitutes still on the bench. The match names both sides' players together; a player's club tells whose he
// is. The Mapster configs are the application's (the global ones) unless others are given.
internal static class LiveSquad
{
    public static List<LiveMatchPlayer> Players(
        IEnumerable<BridgePlayerMatchStatsDto> lines, IEnumerable<BridgeMatchPlayerDto> named, int? teamId, TypeAdapterConfig? config = null)
    {
        var records = Ours(named, teamId)
            .Where(player => player.Id is not null)
            .GroupBy(player => player.Id!.Value)
            .ToDictionary(group => group.Key, group => group.First());

        var players = lines.ToList().Adapt<List<LiveMatchPlayer>>(config ?? TypeAdapterConfig.GlobalSettings);

        foreach (var player in players)
        {
            if (player.PlayerId is not { } id || records.GetValueOrDefault(id) is not { } record)
            {
                continue;
            }

            player.Condition = record.Condition;
            player.MinuteOn = record.CameOnMinute > 0 ? record.CameOnMinute : null;
            player.MinuteOff = record.CameOffMinute > 0 ? record.CameOffMinute : null;
        }

        return players;
    }

    // A substitute who has come on has a line of his own among the players.
    public static List<LiveMatchSubstitute> Bench(
        IEnumerable<LiveMatchPlayer> players, IEnumerable<BridgeMatchPlayerDto> named, int? teamId, TypeAdapterConfig? config = null)
    {
        var played = players.Select(player => player.PlayerId).OfType<int>().ToHashSet();

        return Ours(named, teamId)
            .Where(player => player.IsSub == true && player.Id is { } id && !played.Contains(id))
            .ToList()
            .Adapt<List<LiveMatchSubstitute>>(config ?? TypeAdapterConfig.GlobalSettings);
    }

    private static IEnumerable<BridgeMatchPlayerDto> Ours(IEnumerable<BridgeMatchPlayerDto> named, int? teamId)
    {
        return named.Where(player => teamId is not null && player.ClubId == teamId);
    }
}
