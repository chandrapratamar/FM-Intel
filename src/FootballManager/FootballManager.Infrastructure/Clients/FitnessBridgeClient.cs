using FootballManager.Application.Interfaces;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Infrastructure.Clients;

// The Medical Centre's figures for the user's first team, in one squad read.
internal sealed class FitnessBridgeClient(GameBridge bridge) : IFitnessGameClient
{
    public async Task<SquadFitness> GetFitnessAsync(CancellationToken cancellationToken = default)
    {
        var human = bridge.GetRecordAsync<BridgeHumanDto>(BridgeQuery.FromHuman().Props([GameConstants.TeamName]), cancellationToken);
        var squad = bridge.GetSquadAsync<BridgeFitnessDto>(PreparationConstants.FitnessPaths, cancellationToken);
        await Task.WhenAll(human, squad);

        return new SquadFitness
        {
            TeamName = (await human).Values.TeamName ?? string.Empty,
            Players = (await squad).Items.Select(player => FitnessMapping.Player(player.Values)).ToList()
        };
    }
}
