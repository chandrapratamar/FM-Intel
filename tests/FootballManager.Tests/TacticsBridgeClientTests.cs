using System.Text.Json;
using System.Web;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Constants;
using Mapster;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FootballManager.Tests;

public class TacticsBridgeClientTests
{
    [Fact]
    public async Task Slot_effectiveness_and_player_reads_supply_the_current_comparison_period()
    {
        const string answer = """
            {
              "values": { "CurrentTacticSlot": 0, "TacticSlot1Valid": true, "TacticSlot1Name": "Test tactic" },
              "items": [
                { "values": {
                  "TacticalEffectivenessForTacticSlot.OverallEffectiveness": { "MinValue": 85, "MaxValue": 85 },
                  "Player.UniqueId": 37061970, "Player.Name": "Maarten Paes",
                  "TacticalEffectiveness.OverallEffectiveness": { "MinValue": 89, "MaxValue": 89 }
                } }
              ]
            }
            """;

        new Infrastructure.Mappings.MappingConfig().Register(TypeAdapterConfig.GlobalSettings);
        var handler = new EndpointHandler(new Dictionary<string, string?>
        {
            ["/get"] = answer,
            ["/enums"] = JsonSerializer.Serialize(TacticConstants.Enums.ToDictionary(type => type, _ => new Dictionary<string, int>())),
            ["/instructions"] = "[]",
            ["/player-instructions"] = "[]"
        });
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(GameBridge.HttpClientName).Returns(_ => new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5121")
        });
        var bridge = new GameBridge(factory, NullLogger<GameBridge>.Instance);
        var vocabulary = new GameVocabulary(bridge);
        var client = new TacticsBridgeClient(bridge, vocabulary, new TeamInstructionReader(bridge, vocabulary),
            new PlayerInstructionReader(bridge, vocabulary));

        var tactics = await client.GetTacticsAsync();

        var queries = handler.Requests.Select(request => HttpUtility.ParseQueryString(request.RequestUri!.Query)).ToList();
        var ratings = Assert.Single(queries,
            query => query["props"]?.Split(',').Contains("TacticalEffectivenessForTacticSlot.OverallEffectiveness") == true);
        var players = Assert.Single(queries, query => query["list"] == "Team.Tactic.TacticalEffectivenessForTacticSlot.Players");
        Assert.Contains("TacticalEffectivenessComparisonPeriod:0", ratings.GetValues("ctx")!);
        Assert.Contains("TacticalEffectivenessComparisonPeriod:0", players.GetValues("ctx")!);

        var slot = Assert.Single(tactics.Slots);
        Assert.Equal(85, slot.Effectiveness!.Overall!.Max);
        Assert.Equal(37061970, slot.Lineup[0].PlayerId);
        Assert.Equal(89, slot.Lineup[0].Effectiveness!.Max);
    }
}
