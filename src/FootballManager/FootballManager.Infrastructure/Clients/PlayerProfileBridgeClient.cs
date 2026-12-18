using System.Globalization;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Database;
using FootballManager.Domain.Players;
using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Database;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads a single player's profile through the MCPFM plugin. The game has no direct lookup by id, so the player is
// located first in the club's squad or among places already read (competitions, teams, search results, database search,
// scouting lists) and then read once with Human and Team contexts so FM's fog of war applies.
internal sealed class PlayerProfileBridgeClient(
    GameBridge bridge,
    GameVocabulary vocabulary,
    IScoutingGameClient scouting,
    SearchPositions searchPositions,
    CompetitionPlaces competitionPlaces,
    DatabaseSearchBridgeClient databaseSearch) : IPlayerGameClient
{
    private static readonly string[] IdOnly = [GameConstants.UniqueId];

    public async Task<PlayerProfile?> GetPlayerAsync(
        int playerId,
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeReport,
        CancellationToken cancellationToken = default)
    {
        if (await LocateAsync(playerId, cancellationToken) is not { } located)
        {
            return null;
        }

        var keys = vocabulary.KeysAsync(cancellationToken);
        var statusKeys = vocabulary.StatusKeysAsync(cancellationToken);
        var record = bridge.GetRecordAsync<BridgePlayerProfileDto>(
            located.Place.Read().WithHumanAndTeam().Props(ProfilePaths(attributes, includeAbility, includeStats, includeReport)),
            cancellationToken);

        await Task.WhenAll(keys, statusKeys, record);

        var profile = (await record).Values
            .BuildAdapter()
            .AddParameters(MappingConfig.TacticKeysParameter, await keys)
            .AddParameters(MappingConfig.StatusKeysParameter, await statusKeys)
            .AdaptToType<PlayerProfile>();

        profile.IsOwnClub = located.IsOwnClub;

        // Only the user's own contracted players expose private bonuses, clauses, agreed playing time and promises.
        if (located.IsOwnClub && profile.TrialUntil is null)
        {
            var contract = await bridge.GetRecordAsync<BridgeSquadContractDto>(
                located.Place.Read().WithHumanAndTeam().Props(ContractConstants.SquadProperties),
                cancellationToken);

            contract.Values.Adapt(profile);
        }

        return profile;
    }

    private async Task<(PlayerPlace Place, bool IsOwnClub)?> LocateAsync(int playerId, CancellationToken cancellationToken)
    {
        var ownSquad = await bridge.GetSquadAsync<BridgeRecordIdDto>(IdOnly, cancellationToken, gapsExpected: true);

        if (ownSquad.Items.Any(item => item.Values.Id == playerId))
        {
            var ownPath = $"{TeamConstants.OwnTeam}.{TeamConstants.Players}[{GameConstants.UniqueId}={Format(playerId)}]";
            return (new PlayerPlace(GameConstants.HumanRoot, ownPath), true);
        }

        if (competitionPlaces.Of(playerId) is { } competitionPlace && await LeadsToAsync(playerId, competitionPlace, cancellationToken))
        {
            return (competitionPlace, false);
        }

        if (searchPositions.Of(playerId) is { } position)
        {
            var searchPlace = new PlayerPlace(
                GameConstants.HumanRoot, $"{ScoutingConstants.PersonSearch}[{Format(position)}]", ScoutingConstants.PlayerSearch);

            if (await LeadsToAsync(playerId, searchPlace, cancellationToken))
            {
                return (searchPlace, false);
            }
        }

        if (await databaseSearch.LocateAsync(DatabaseRecordKind.Player, playerId, cancellationToken) is { } dbPath)
        {
            return (new PlayerPlace(GameConstants.GameRoot, dbPath), false);
        }

        if (await FindInScoutingListsAsync(playerId, cancellationToken) is { } scoutPlace)
        {
            return (scoutPlace, false);
        }

        var searchList = await bridge.GetListAsync<BridgeRecordIdDto>(
            ScoutingBridgeClient.InSearch(BridgeQuery.FromHuman(), ScoutingConstants.PlayerSearch)
                .List(ScoutingConstants.PersonSearch)
                .WithHumanAndTeam()
                .Take(200)
                .Props(IdOnly),
            cancellationToken,
            gapsExpected: true);

        for (var i = 0; i < searchList.Items.Count; i++)
        {
            if (searchList.Items[i].Values.Id == playerId)
            {
                var place = new PlayerPlace(
                    GameConstants.HumanRoot, $"{ScoutingConstants.PersonSearch}[{Format(i)}]", ScoutingConstants.PlayerSearch);
                return (place, false);
            }
        }

        return null;
    }

    private async Task<PlayerPlace?> FindInScoutingListsAsync(int playerId, CancellationToken cancellationToken)
    {
        var lists = new List<(string Path, int? SearchType)>
        {
            (ScoutingConstants.Recommendations, null),
            (ScoutingConstants.PersonSearch, ScoutingConstants.ShortlistSearch)
        };

        foreach (var (path, searchType) in lists)
        {
            var page = await bridge.GetListAsync<BridgeRecordIdDto>(
                ScoutingBridgeClient.InSearch(BridgeQuery.FromHuman(), searchType)
                    .List(path)
                    .WithHumanAndTeam()
                    .Props(IdOnly),
                cancellationToken,
                gapsExpected: true);

            if (page.Items.Any(item => item.Values.Id == playerId))
            {
                return new PlayerPlace(GameConstants.HumanRoot, $"{path}[{GameConstants.UniqueId}={Format(playerId)}]", searchType);
            }
        }

        // Check focus pools sequentially so selectors on RecruitmentFocusesList do not race in the plugin, and skip empty pools.
        foreach (var focus in await scouting.GetFocusesAsync(cancellationToken))
        {
            if (focus.ShowsRemovedFocus)
            {
                continue;
            }

            foreach (var (pool, count) in FocusPoolsWithPlayers(focus))
            {
                if (count is 0)
                {
                    continue;
                }

                var path = ScoutingConstants.FocusPlayers(focus.Id, pool);
                var page = await bridge.GetListAsync<BridgeRecordIdDto>(
                    BridgeQuery.FromHuman().List(path).WithHumanAndTeam().Props(IdOnly),
                    cancellationToken,
                    gapsExpected: true);

                if (page.Items.Any(item => item.Values.Id == playerId))
                {
                    return new PlayerPlace(GameConstants.HumanRoot, $"{path}[{GameConstants.UniqueId}={Format(playerId)}]");
                }
            }
        }

        return null;
    }

    private static IEnumerable<(FocusPool Pool, int? Count)> FocusPoolsWithPlayers(RecruitmentFocus focus)
    {
        yield return (FocusPool.Recommended, focus.RecommendedPlayers);
        yield return (FocusPool.Current, focus.CurrentPlayers);
        yield return (FocusPool.NearMiss, focus.NearMissPlayers);
    }

    private async Task<bool> LeadsToAsync(int playerId, PlayerPlace place, CancellationToken cancellationToken)
    {
        try
        {
            var record = await bridge.GetRecordAsync<BridgeRecordIdDto>(
                place.Read().WithHumanAndTeam().Props(IdOnly),
                cancellationToken);

            return record.Values.Id == playerId;
        }
        catch (GameUnavailableException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    private static List<string> ProfilePaths(
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeReport)
    {
        var paths = new List<string>(PlayerProfileConstants.ProfileProperties);

        foreach (var attribute in attributes)
        {
            paths.Add(GameConstants.AttributeMin(attribute));
            paths.Add(GameConstants.AttributeMax(attribute));
        }

        if (includeAbility)
        {
            paths.Add(GameConstants.CurrentAbility);
            paths.Add(GameConstants.PotentialAbility);
        }

        if (includeStats)
        {
            paths.AddRange(GameConstants.PlayerSeasonStats);
        }

        if (includeReport)
        {
            paths.AddRange(ScoutingConstants.PlayerReport);
        }

        return paths;
    }

    private static string Format(int number)
    {
        return number.ToString(CultureInfo.InvariantCulture);
    }
}
