using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class FitnessTools
{
    [McpServerTool(Name = "get_fitness")]
    [Description("Get the user's first team as the Medical Centre sees it, read live from the game, highest injury " +
                 "risk first. For each player: condition and match sharpness (percent and the game's word), the game's " +
                 "fatigue number (higher is more tired; it runs below zero, so compare players rather than read it " +
                 "alone), recent match load (matches and minutes in the last 14 days), " +
                 "the overall injury risk number (higher is riskier) with its main reason (e.g. match fatigue, recent " +
                 "injury) and the Medical Centre's note, and any current injury: what, how and where it happened, days " +
                 "to the expected return and the advice on minutes for the next match. Use it to plan rotation and " +
                 "decide who needs a rest. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetFitness(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/fitness");
        return await response.ReadContentOrError();
    }
}
