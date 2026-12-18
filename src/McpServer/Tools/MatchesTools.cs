using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MatchesTools
{
    [McpServerTool(Name = "get_matches")]
    [Description("Get the user's season so far from their running Football Manager 27 save, read live from the game. " +
                 "Returns the record over competitive matches (played, won, drawn, lost, goals and xG for and " +
                 "against), overall and split home/away; every match played in date order; and the next few fixtures. " +
                 "Each match reads from the user's side: date, competition, venue, opponent and their current league " +
                 "position, outcome, goals, xG, possession, shots and shots on target for and against, and the shape " +
                 "the user's team lined up in with the ball (e.g. '4-2-2-2'), which tells which of their tactics was " +
                 "used. Use get_match for one game in depth. Competition names and league positions are in the game's " +
                 "display language. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetMatches(
        IHttpClientFactory httpFactory,
        [Description("Also list friendlies among the matches played. They never count in the record.")]
        bool includeFriendlies = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches?includeFriendlies={includeFriendlies.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_match")]
    [Description("Get one of the user's matches in depth: the summary (as in get_matches), both teams' numbers (xG, " +
                 "possession, shots, chances created, crosses, passes, progressive and final-third passes, PPDA, " +
                 "tackles, headers, offsides, cards, average rating), both sides' goals with minute, scorer and " +
                 "assister (kind 'Penalty' or 'OwnGoal' when it is one; an own goal counts for the side it was scored " +
                 "for, its scorer is the player who put it into his own net), red cards with minute and player, a " +
                 "penalty shoot-out kick by kick, the player of the match, the user's substitutions (minute, who came " +
                 "off and on, the slot's position, injuries), and the user's players who took part: rating, when a " +
                 "substitute came on and when a player went off (injured, or sent off at his red card's minute), cards, " +
                 "position and role in and out of possession, and their numbers (goals, assists, xG, xA, shots, key " +
                 "passes, clear-cut chances, passes, dribbles, crosses, tackles, interceptions, possession won and " +
                 "lost, aerial duels, distance). For the last five matches it also gives 'analysis', the game's own " +
                 "post-match findings (in its display language). The game keeps no record of tactical changes made " +
                 "during a match: 'lineupRearranged' true says only that it moved starters to other slots (a change of " +
                 "shape, or players swapping places); positions are those the players started in, and a substitute's " +
                 "those of the player he replaced. So ask the user what they changed during the match before judging " +
                 "a tactic on its numbers. Nothing says who replaced whom either: substitutions are paired by minute, " +
                 "and when several were made in the same minute and the slots can't tell them apart they're marked " +
                 "'uncertain' (the players are right, the pairing may not be) and give no position. A substitute who " +
                 "came on and went off again is traced when only one fits, else his minute on is left out. The game " +
                 "doesn't link a player's slots in the two phases either: out-of-possession positions are paired with " +
                 "the starters so that the eleven move least, which matches the tactic's own links. An upcoming match " +
                 "returns just its summary. Roles come as keys (the game's English identifiers, as set_tactic takes " +
                 "them) and names in the game's display language; the name is missing for a player in a position he " +
                 "can't play.")]
    public static async Task<string> GetMatch(
        IHttpClientFactory httpFactory,
        [Description("The match date as yyyy-MM-dd, as get_matches lists it.")]
        string date)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches/{Uri.EscapeDataString(date)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_live_match")]
    [Description("Get the user's match while it's being played, read live from the game, from the user's side: date, " +
                 "competition, venue, opponent, the period (the game's key: FirstHalf, SecondHalf, ...) and the match " +
                 "clock as the match screen shows it ('49:25'), the score, both teams' numbers so far (xG and " +
                 "non-penalty xG, possession, shots, chances created, crosses, passes, PPDA, tackles, headers, cards, " +
                 "average rating), both sides' goals with minute, scorer and assister (kind 'Penalty' or 'OwnGoal'), " +
                 "both sides' bookings, a penalty shoot-out kick by kick, the user's players who have played (their " +
                 "lineup slot, or hasLeft once substituted, injured or sent off; minuteOn and minuteOff for " +
                 "substitutions; condition as the match goes, 0-100; cards; live rating; goals, xG, " +
                 "key passes, passes, tackles and the rest), the substitutes still on the bench with their condition, " +
                 "the game's one-line summary of who's on top (momentum), and the staff's latest touchline feedback " +
                 "with the change they suggest, if any (e.g. a team instruction to add): the match screen keeps only " +
                 "the last few, so read it as the match goes. The game plays on while this is " +
                 "read: the clock says when it was. It doesn't give the opponent's shape yet. This only reads: nothing " +
                 "changes in the match. Text is in the game's display " +
                 "language. Fails with a 404 when no match is being played (before kick-off or after the final " +
                 "whistle; use get_match then), and with a 503 when the game isn't running.")]
    public static async Task<string> GetLiveMatch(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/matches/live");
        return await response.ReadContentOrError();
    }
}
