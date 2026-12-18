using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class StatusTools
{
    [McpServerTool(Name = "get_status")]
    [Description("Check the game's state before other calls: whether the game is running with the MCPFM plugin, " +
                 "whether a save is open, the user's club, the in-game date, and whether the game is processing " +
                 "(continuing to the next day), when other reads may wait or fail. Cheap. Never fails because the " +
                 "game is closed: it then reports isGameRunning false.")]
    public static async Task<string> GetStatus(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/status");
        return await response.ReadContentOrError();
    }
}
