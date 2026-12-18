using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TeamsTools
{
    [McpServerTool(Name = "get_team")]
    [Description("Get a scouting report on any team of the user's league, or of a competition the user plays in this " +
                 "season (European competitions, cups), or on any club in the world found with search_database (by " +
                 "its id: a club result's id, or a person's clubId), read live from the game. Returns, from the team's competitive " +
                 "matches: its record overall, home and away (results, goals, xG); its style per match overall, at " +
                 "home and away, both 'for' (how it plays) and 'against' (what its opponents manage against it): " +
                 "possession, xG, shots, long shots, chances created, crosses and their completion, passes and " +
                 "completion, progressive and final-third passes, PPDA (opposition passes per defensive action: the " +
                 "lower, the harder it presses), tackles, headers won and fouls; how it lines up: its shapes in and out " +
                 "of possession with how often each was used, and its regular starters with their usual position and " +
                 "role keys in both phases; its squad, as far as the user's scouting knows it; every competitive match " +
                 "from its side with the shapes it played; and its next fixtures. Use it to scout an opponent before " +
                 "setting up a tactic. Some results the game only simulated have no numbers, so averages can cover " +
                 "fewer matches than the record. Team and player names are in the game's display language. Reading a " +
                 "team briefly makes it the game's current team, and the user's own is put back at the end: don't run " +
                 "it alongside set_tactic. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetTeam(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language (e.g. 'Barcelone' in a French " +
                     "game); case and accents don't matter, and part of the name works when it's unambiguous. Or the " +
                     "team's FM id, which also works for any club search_database has found. An unknown name returns the closest " +
                     "teams of the user's competitions with their ids.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_formation_analysis")]
    [Description("Get a team's formation analysis for the season, as the game's Data Hub shows it, read live from " +
                 "the game. Returns two views: 'used' (the team's own shapes) and 'faced' (its opponents' shapes " +
                 "against it). Each view is split into in possession and out of possession. Each shape has its " +
                 "minutes, share of minutes in percent, matches started in it, chances and minutes per chance (null " +
                 "with no chance). In possession, chances are the team's chances for; out of possession, chances " +
                 "against. Works for any team get_team can find; it reads the game's own analysis, not the user's " +
                 "scouting. Use it before a match to see which shapes an opponent uses and which shapes trouble it. " +
                 "Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetFormationAnalysis(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/formations");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_expected_lineup")]
    [Description("Get the line-up the game's opposition report expects a team to play next, read live from the " +
                 "game: the shape, the game's one-line note on how the team sets up, and for each of the eleven " +
                 "players their position code, role and duty in possession, and role and duty out of possession " +
                 "(the game's keys, e.g. 'InsideForward', 'Attack'). It is the game's prediction, not a confirmed " +
                 "team sheet. Works for any team get_team can find. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetExpectedLineup(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/expected-lineup");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_goal_analysis")]
    [Description("Get a team's goal analysis for the season, as its team report shows it, read live from the game. " +
                 "Returns 'scoring' (its goals) and 'conceding' (goals against it), each counted by period of the " +
                 "match (1-15 ... 90+), by shot location (e.g. SixYardBox, PenaltyBoxNearSpot, OutsideBoxLeftCentral), " +
                 "by shot type (placed, header, penalty...), by position of the scorer, and the assists for them by " +
                 "location and by type (cross, through ball, corner...), plus the game's one-line findings. Also returns " +
                 "the game's written set-piece notes: goals from set pieces, defensive set-piece efficiency, and where " +
                 "the team wins and loses first contacts in both boxes. Works for any team get_team can find. Fails " +
                 "with a 503 when the game isn't running.")]
    public static async Task<string> GetGoalAnalysis(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/goals");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_opposition_report")]
    [Description("Get a team's opposition report overview and team news, read live from the game. Returns the scout " +
                 "who wrote it, the game's assessment of the next meeting with the user's team, the key player, the " +
                 "strengths and weaknesses (each a topic and the scout's sentence), the injured players with their " +
                 "injury and expected return, the game's line on who is due back, and the banned players with the " +
                 "reason, matches left and which competitions the ban covers. Strengths and weaknesses come from the " +
                 "user's scouting: they are empty for a team the scouts haven't reported on (scout_team can fix that). " +
                 "Works for any team get_team can find. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetOppositionReport(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/report");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_expected_tactics")]
    [Description("Get how the game's opposition report expects a team to play, read live from the game: its tactical " +
                 "style (e.g. 'Control Possession') with the game's description, the team instructions it expects in " +
                 "possession and out of possession (the game's keys, e.g. 'PassingStyleShorter', 'PlayThroughPress', " +
                 "'HigherDefensiveLine', 'PressingIntensityHigher'; they are the game's preset for that style, the " +
                 "same for every team the report gives that style, not the team's own settings), and the manager's " +
                 "profile: name, age, coaching " +
                 "style, most likely style, preferred and secondary shapes in and out of possession, preferred attacking " +
                 "and defensive shapes, preferred mentality, personality, and the profile's tendencies ('Tends to' and " +
                 "'Tends not to', e.g. 'Use counter-attacks'). The game's profile has no home and away setup; use " +
                 "get_team's home and away style for that. Works for any team get_team can find. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetExpectedTactics(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/tactics");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_data_hub")]
    [Description("Get the Data Hub's analysis of a team this season, read live from the game: the analyst's overall " +
                 "view, then General Performance, Team Attacking and Team Defending, each with the game's summary " +
                 "and stats (e.g. goals and xG per game, conceded and xGA per game, shots, pass and tackle " +
                 "completion, OpPPDA, possession won) against the league average, min and max; LowerIsBetter marks " +
                 "stats where less is better. Then the analyst's key findings on its players (e.g. 'Defending - " +
                 "Defenders: Nikola Milenković is performing well above average...') with their stats. Works for " +
                 "any team get_team can find, the user's own team too. Fails with a 503 when the game isn't running.")]
    public static async Task<string> GetDataHub(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it, in its display language; case and accents don't " +
                     "matter. Or the team's FM id, as for get_team.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}/data-hub");
        return await response.ReadContentOrError();
    }
}
