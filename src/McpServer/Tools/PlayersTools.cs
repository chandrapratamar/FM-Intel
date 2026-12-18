using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class PlayersTools
{
    [McpServerTool(Name = "get_player")]
    [Description("Get a single player's full profile from the running Football Manager 27 save, respecting the game's " +
                 "fog of war: always returns public bio (age, date of birth, height, nationalities, home-grown status, " +
                 "club, positions, active injury, statuses), international caps/goals, career appearance/goal totals, " +
                 "scouting knowledge/stars/grade/best role (English role key) and market/loan status; plus season " +
                 "stats (appearances, minutes, goals, assists, xG, xA, key passes, pass %), contract summary (end date, " +
                 "wage, transfer value, asking price), visible attributes (1-20, ranges while scouting is partial, or " +
                 "masked when unscouted) and latest scout/coach report (pros, cons, expected fee/wage, interest). " +
                 "Footedness and player traits appear when scouted (or for your own squad); own-club contracted players " +
                 "also include full contract bonuses/clauses, squad status, loan terms and promises. Reaches any player " +
                 "in your squad, scouting lists, teams or competitions read so far, or found via search_database. Fails " +
                 "with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetPlayer(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, from get_squad, get_scouted_players, get_team, get_match, " +
                     "get_competition_stats, get_expiring_contracts_by_league or search_database.")]
        int playerId,
        [Description("Include visible attributes (1-20, or ranges/masked depending on scouting knowledge). Default true.")]
        bool includeAttributes = true,
        [Description("Include this season's competitive stats (appearances, minutes, goals, xG, xA, ...). Default true.")]
        bool includeStats = true,
        [Description("Include the latest scout or coach report (pros, cons, expected fee/wage, interest). Default true.")]
        bool includeReport = true,
        [Description("Include hidden data: personality attributes and current/potential ability. FM keeps these hidden " +
                     "on purpose and seeing them changes how the game is played, so you MUST ask the user and get " +
                     "their explicit agreement before setting this to true. Without FM's In-Game Editor the game masks " +
                     "them: they come back null and hiddenDataMasked is true.")]
        bool includeHidden = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeStats={includeStats.ToString().ToLowerInvariant()}" +
                    $"&includeReport={includeReport.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/players/{playerId}?{query}");
        return await response.ReadContentOrError();
    }
}
