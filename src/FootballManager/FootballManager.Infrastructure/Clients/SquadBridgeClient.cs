using FootballManager.Application.Interfaces;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the squad through the MCPFM plugin. Which paths make up a player lives here, so new fields never need a plugin
// release.
internal sealed class SquadBridgeClient(GameBridge bridge, GameVocabulary vocabulary) : ISquadGameClient
{
    public async Task<Squad> GetSquadAsync(
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeContract,
        CancellationToken cancellationToken = default)
    {
        string[] humanPaths = includeContract ? [GameConstants.TeamName, GameConstants.TeamClubId] : [GameConstants.TeamName];
        var human = await bridge.GetRecordAsync<BridgeHumanDto>(
            BridgeQuery.FromHuman().Props(humanPaths), cancellationToken);

        var statusKeys = vocabulary.StatusKeysAsync(cancellationToken);
        var squad = await bridge.GetSquadAsync<BridgePlayerDto>(
            PlayerPaths(attributes, includeAbility, includeStats), cancellationToken);

        var players = squad.Items
            .Select(p => p.Values)
            .ToList()
            .BuildAdapter()
            .AddParameters(MappingConfig.StatusKeysParameter, await statusKeys)
            .AdaptToType<List<Player>>();

        if (includeContract)
        {
            await AddContractsAsync(players, human.Values.TeamClubId, cancellationToken);
        }

        return new Squad { TeamName = human.Values.TeamName ?? string.Empty, Players = players };
    }

    // The contracts come in a read of their own, matched to the players by id: they'd otherwise mix with the attribute
    // bounds a player's record collects by name.
    private async Task AddContractsAsync(List<Player> players, int? clubId, CancellationToken cancellationToken)
    {
        var contracts = (await bridge.GetSquadAsync<BridgeSquadContractDto>(
                ContractConstants.SquadProperties, cancellationToken, gapsExpected: true))
            .Items
            .Select(item => item.Values)
            .Where(contract => contract.Id is not null)
            .DistinctBy(contract => contract.Id)
            .ToDictionary(contract => contract.Id!.Value);

        foreach (var player in players)
        {
            if (contracts.TryGetValue(player.Id, out var contract))
            {
                contract.BuildAdapter()
                    .AddParameters(MappingConfig.SquadClubIdParameter, clubId.GetValueOrDefault())
                    .AdaptTo(player);
            }
        }
    }

    private static List<string> PlayerPaths(
        IReadOnlyCollection<AttributeDefinition> attributes, bool includeAbility, bool includeStats)
    {
        var paths = new List<string>(GameConstants.PlayerBasics) { GameConstants.TrialIsValid, GameConstants.TrialEndDate };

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

        return paths;
    }
}
