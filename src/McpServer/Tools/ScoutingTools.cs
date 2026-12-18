using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class ScoutingTools
{
    [McpServerTool(Name = "get_scouting")]
    [Description("Get the user's player recruitment set-up from their running Football Manager 27 save, read live from " +
                 "the game: how many players the scouting centre recommends (and how many highly), reports still being " +
                 "written, how many players the shortlists hold and how many the club's scouting knows; the user's " +
                 "shortlists (name, size, the default one, the one the shortlist screen shows, which get_scouted_players " +
                 "reads); the season's scouting budget " +
                 "with what's been spent this season and this month, what's left and the share spent (in pounds " +
                 "sterling, the unit the game keeps money in, whatever currency its screens show); the club's scouts with " +
                 "their judging player ability and potential (1-20); and every recruitment focus (the standing briefs " +
                 "the scouts work to) with its id, name, status, the areas and scouts covering it, who created it and " +
                 "when, its age range, the minimum current and potential ability stars it asks for (0-20 scale, 20 = " +
                 "five stars), its positions (none listed means any), how many players it recommends, is still " +
                 "assessing and narrowly rejected, and the scouts' comment on how it's going. Use the focus ids with " +
                 "get_scouted_players. A focus marked showsRemovedFocus is the game still showing a focus removed " +
                 "earlier under an id it has since given a newer focus: its details and players are the removed one's " +
                 "until the game refreshes its list. Text is in the game's display language. Fails with a 503 when the " +
                 "game isn't running or no save is loaded.")]
    public static async Task<string> GetScouting(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/scouting");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_scouted_players")]
    [Description("Get players from one of the user's scouting lists, as the club's scouting knows them (the game's fog " +
                 "of war: ranges where knowledge is partial, nothing the user's scouts haven't found out), best graded " +
                 "first. By default the scouting centre's recommended players; 'search' reads the results of the game's " +
                 "player search, which runs over the whole database with the filters its search screen holds (set in the " +
                 "game or with run_player_search), with the screen's status, interest and attribute filter, what it " +
                 "filters on (quick filters, interest type and level, and the rules switched on with the game's labels; " +
                 "otherConditions counts conditions added in the game's filter editor that aren't listed), and total, " +
                 "the number of players it found. For each: FM id, name, age, club, " +
                 "nation, positions, the scouts' best position and role in and out of possession (the game's English " +
                 "role keys, as get_role_fit and set_tactic use them), grade (0 'needs watching' to 12 'priority', " +
                 "with the game's label) and verdict, current and potential ability stars (0-20 scale, 20 = five " +
                 "stars, relative to the user's squad; a range like '17-20' while knowledge is partial), knowledge " +
                 "level (out of 5), estimated value and wage, strongest and weakest areas, whether he's " +
                 "shortlisted or being scouted, and the statuses the game shows for him (its status icons), each with " +
                 "the game's English key, label and details: FutureTransfer (a transfer agreed, with the club and " +
                 "date he joins), TransferListed and ListedForLoan (with the asking price), Wanted (the clubs watching " +
                 "him), injured, free agent, work permit, and so on. Text values are in the game's display language. " +
                 "Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetScoutedPlayers(
        IHttpClientFactory httpFactory,
        [Description("Which list: 'recommendations' (the scouting centre's, across every focus), 'shortlist' (the " +
                     "user's shortlist), 'focus' (one recruitment focus's players; needs focusId) or 'search' (the game's " +
                     "player search results, in the search screen's order; often hundreds of players, mostly unscouted).")]
        string source = "recommendations",
        [Description("The recruitment focus's id, from get_scouting. Only with source 'focus'.")]
        int? focusId = null,
        [Description("For a focus: 'recommended' (the players its scouts recommend), 'current' (players its scouts " +
                     "have found and are still assessing) or 'nearMiss' (players that narrowly missed its criteria).")]
        string pool = "recommended",
        [Description("Include each player's visible attributes (1-20), grouped as technical, mental, physical and " +
                     "goalkeeping; a range like '11-14' means scouting is incomplete. About 1.5 KB more per player.")]
        bool includeAttributes = false,
        [Description("Include hidden data: personality attributes (professionalism, ambition, loyalty, pressure, " +
                     "temperament, ...) and current/potential ability. FM keeps these hidden on purpose and seeing them " +
                     "changes how the game is played, so you MUST ask the user and get their explicit agreement before " +
                     "setting this to true. Without FM's In-Game Editor the game masks them: they come back null and " +
                     "hiddenDataMasked is true.")]
        bool includeHidden = false,
        [Description("Include each player's latest scout report: its date and scout, the scout's view of his level and " +
                     "potential, his pros and cons (personality, fit with the club's vision, release clauses, ...), the " +
                     "fee and wage he'd likely cost, and how interested he'd be in a transfer or a loan.")]
        bool includeReport = false,
        [Description("At most this many players (1-200). The search reads its first 50 by default (about a second " +
                     "per 30 players); the other lists are short and come whole unless this is set.")]
        int? limit = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"source={Uri.EscapeDataString(source)}" +
                    (focusId is { } id ? $"&focusId={id}" : string.Empty) +
                    $"&pool={Uri.EscapeDataString(pool)}" +
                    $"&includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}" +
                    $"&includeReport={includeReport.ToString().ToLowerInvariant()}" +
                    (limit is { } max ? $"&limit={max}" : string.Empty);

        var response = await http.GetAsync($"/api/v1/scouting/players?{query}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "run_player_search")]
    [Description("Run the game's player search (its search screen, over the whole player database) with these " +
                 "filters, in the user's running game. It replaces the rules and quick filters the user's search screen " +
                 "holds: whatever isn't given is switched off, conditions added by hand in the game's filter editor " +
                 "(nationality, value, ...) included. The interest setting only changes when given. By default a dry " +
                 "run: it checks every value against the game and returns what the search holds now (before) and the " +
                 "plan, changing nothing. Tell the user what their search held, and only call again with apply=true " +
                 "once they have agreed; the answer then has the search as the game holds it (its filters read back) " +
                 "and total, how many players it found (the game lists at most 10000). Read the players with " +
                 "get_scouted_players, source 'search'. Refused while a match is being played.")]
    public static async Task<string> RunPlayerSearch(
        IHttpClientFactory httpFactory,
        [Description("One-click filters to switch on: TransferListed, ListedForLoan, OutOfContract (free agents), " +
                     "ContractExpiring (at a club, contract running out), HomeGrown, Unhappy, TwoFooted, Goalkeepers, " +
                     "Defenders, Midfielders, Attackers, HighKnowledge (players the club's scouting knows well), " +
                     "NoWorkPermitNeeded.")]
        List<string>? quickFilters = null,
        [Description("The youngest age, 15 to 45.")]
        int? minAge = null,
        [Description("The oldest age, 15 to 45.")]
        int? maxAge = null,
        [Description("Positions he must play, any of them: GK, DR, DC, DL, WBR, WBL, DM, MR, MC, ML, AMR, AMC, AML, ST. " +
                     "Leave out for any position.")]
        List<string>? positions = null,
        [Description("How well he must play them: Natural (the default) or Accomplished, Competent, each with the " +
                     "levels above it; Able (can play there at all) or Unable.")]
        string? positionFamiliarity = null,
        [Description("The scouts' grade he needs at least: A+, A, A-, B+, B, B-, C+, C, C-, D, E or F. Only players " +
                     "the club's scouts have graded pass.")]
        string? minScoutingGrade = null,
        [Description("Which move his interest is judged for: TransferOrLoan, TransferOnly, LoanOnly, or NotConsidered " +
                     "(interest left out). Unchanged when left out.")]
        string? interestType = null,
        [Description("How interested he must at least be in it: Interested, SlightInterest (can be persuaded) or " +
                     "Doubtful. Unchanged when left out.")]
        string? interestLevel = null,
        [Description("False (the default) only checks and plans. True runs the search, replacing the user's filters: " +
                     "only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/scouting/search?apply={apply.ToString().ToLowerInvariant()}",
            new { quickFilters, minAge, maxAge, positions, positionFamiliarity, minScoutingGrade, interestType, interestLevel });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "create_recruitment_focus")]
    [Description("Create a recruitment focus in the user's running game, as the game's own focus wizard does: a " +
                 "standing brief for the club's scouts, who then look for players matching it and recommend them " +
                 "(the game assigns scouts to it itself). By default this is a dry run: it checks every value against " +
                 "what the game offers and returns the plan, changing nothing. Show the user the plan, and only call " +
                 "again with apply=true once they have agreed; the answer then has the focus as the game holds it. " +
                 "Unknown or ambiguous areas come back with the matching ones; get_scouting lists the existing " +
                 "focuses. Refused while a match is being played.")]
    public static async Task<string> CreateRecruitmentFocus(
        IHttpClientFactory httpFactory,
        [Description("The focus's name, as the user will see it in the game; it must differ from the club's other focuses.")]
        string name,
        [Description("Where to scout, by name in the game's display language (e.g. 'Spain', 'Central Europe', " +
                     "'South America' in an English game), each a competition, nation, region or continent. Names repeat across kinds " +
                     "(a nation and a continent, a region and its continent): prefix the kind to pick one, e.g. " +
                     "'nation:Spain', 'region:Central Europe', 'continent:Europe', 'competition:Ligue 1', or add its " +
                     "group in brackets, e.g. 'Premiership (Scotland)'.")]
        List<string>? areas = null,
        [Description("Position codes to look for: GK, DR, DCR, DC, DCL, DL, WBR, DMR, DM, DML, WBL, MR, MCR, MC, MCL, " +
                     "ML, AMR, AMCR, AMC, AMCL, AML, STR, ST, STL. Leave out for any position.")]
        List<string>? positions = null,
        [Description("The youngest age to look at (15 or more); the game's default otherwise.")]
        int? minAge = null,
        [Description("The oldest age to look at; the game's default otherwise.")]
        int? maxAge = null,
        [Description("The current ability stars a player needs, from 1 (half a star) to 20 (five stars), relative to " +
                     "the user's squad; the game's default otherwise. Can't be above minPotentialStars.")]
        int? minAbilityStars = null,
        [Description("The potential ability stars a player needs, on the same scale; the game's default otherwise.")]
        int? minPotentialStars = null,
        [Description("False (the default) only checks and plans. True creates the focus: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/focuses?apply={apply.ToString().ToLowerInvariant()}",
            new { name, areas, positions, minAge, maxAge, minAbilityStars, minPotentialStars });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "remove_recruitment_focus")]
    [Description("Remove one of the club's recruitment focuses in the running game, as the scouting screen's remove " +
                 "does: its scouts stop working on it. By default a dry run that names the focus; call again with " +
                 "apply=true once the user has agreed. Refused while a match is being played.")]
    public static async Task<string> RemoveRecruitmentFocus(
        IHttpClientFactory httpFactory,
        [Description("The focus's id, from get_scouting.")]
        int focusId,
        [Description("False (the default) only checks. True removes the focus: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.DeleteAsync($"/api/v1/scouting/focuses/{focusId}?apply={apply.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "scout_player")]
    [Description("Send a scout to watch a player, through the player's own menu in the running game (as the user " +
                 "would right-click him): a named scout or other member of staff, or any scout. The player must be in " +
                 "one of the user's scouting lists (get_scouted_players: the recommendations, the shortlist, a focus's " +
                 "players, the player search's results), or have been found with search_database. By default a dry run that returns the menu entry it would pick, " +
                 "in the game's language; " +
                 "call again with apply=true once the user has agreed. The dry run also gives the scouting budget (spent " +
                 "and left this season) and the game's own confirmation message: scouting has no price up front, it " +
                 "costs travel, accommodation and expenses as the scout works, more for each match watched, and the " +
                 "message says so and whether the player is within the scouting network. Show the user both before " +
                 "applying. When the game words its message as a warning (confirmationIsWarning), applying is refused. " +
                 "An unknown name returns everyone the game offers. Refused while a match is being played.")]
    public static async Task<string> ScoutPlayer(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, from get_scouted_players or search_database.")]
        int playerId,
        [Description("Who should watch him: a scout's name as get_scouting lists it (the start of it is enough). The " +
                     "game also offers the director of football and some coaches. Leave out for " +
                     "any scout.")]
        string? scout = null,
        [Description("How long: UntilFullKnowledge (the default), OneWeek, TwoWeeks, OneMonth, TwoMonths, ThreeMonths, " +
                     "OneMatch, TwoMatches, ThreeMatches or FourMatches.")]
        string duration = "UntilFullKnowledge",
        [Description("False (the default) only checks. True sends the scout: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/players/{playerId}/scout?apply={apply.ToString().ToLowerInvariant()}",
            new { scout, duration });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "scout_team")]
    [Description("Send scouts to watch every player of a team, one assignment per player, through each player's own " +
                 "menu in the running game, as scout_player does for one: a named scout or other member of staff, or any " +
                 "scout. Players already being scouted are skipped, as are those the game won't offer (each skip comes with " +
                 "its reason). The team can be any of the user's league or competitions (get_team), or any club found with " +
                 "search_database (its id, or a person's clubId). By default a dry run that lists the players and the " +
                 "menu entry it would pick, in the game's language, with the scouting budget (spent and left this season, " +
                 "in pounds) and the game's own confirmation message about costs: scouting has no price up front, each " +
                 "assignment costs travel, accommodation and expenses as the scout works, more for each match watched. " +
                 "Show the user how many players it covers, the budget and the message, and ask. To apply, call again " +
                 "with apply=true and expectedPlayers set to the dry run's count: if the plan has changed since, nothing " +
                 "is sent. Players the game warns against are skipped. Applying stops at the first player the game " +
                 "refuses and says so, " +
                 "keeping the ones already sent. A squad takes about a second per player. Refused while a match is being " +
                 "played. This isn't the game's team report (a pre-match report on the team as a whole, which the staff " +
                 "request before each match): it watches the players one by one.")]
    public static async Task<string> ScoutTeam(
        IHttpClientFactory httpFactory,
        [Description("The team's FM id: from get_team, get_matches or search_database.")]
        int teamId,
        [Description("Who should watch them: a scout's name as get_scouting lists it (the start of it is enough). " +
                     "Leave out for any scout.")]
        string? scout = null,
        [Description("How long: UntilFullKnowledge (the default), OneWeek, TwoWeeks, OneMonth, TwoMonths, ThreeMonths, " +
                     "OneMatch, TwoMatches, ThreeMatches or FourMatches.")]
        string duration = "UntilFullKnowledge",
        [Description("False (the default) only checks. True sends the scouts: only once the user has agreed.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/teams/{teamId}/scout?apply={apply.ToString().ToLowerInvariant()}",
            new { scout, duration, expectedPlayers });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "shortlist_player")]
    [Description("Add a player to one of the user's shortlists ('sélections' in a French game), or take him off, " +
                 "through the player's own menu in the running game. The player must be in one of the user's scouting " +
                 "lists, the player search's results included (get_scouted_players), or have been listed by " +
                 "search_database, get_competition_stats or get_expiring_contracts_by_league. The user's shortlists are in " +
                 "get_scouting; once there are several, name the one to add him to. To add several players at once, " +
                 "use shortlist_players. By default a dry run that returns the menu entry it would pick " +
                 "(e.g. 'Add to shortlist > Moneyball > Indefinitely'); call again with apply=true once the user has " +
                 "agreed. Refused while a match is being played.")]
    public static async Task<string> ShortlistPlayer(
        IHttpClientFactory httpFactory,
        [Description("The player's FM id, from get_scouted_players, search_database, get_competition_stats or " +
                     "get_expiring_contracts_by_league.")]
        int playerId,
        [Description("When adding, the shortlist's name as get_scouting lists it (the default one's is the game's label " +
                     "for it, e.g. '(Par défaut)'). Needed once the user has several.")]
        string? shortlist = null,
        [Description("True to take him off the shortlist instead of adding him.")]
        bool remove = false,
        [Description("When adding, how long he stays: Indefinitely (the default), OneMonth, ThreeMonths, SixMonths or OneYear.")]
        string duration = "Indefinitely",
        [Description("False (the default) only checks. True changes the shortlist: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var path = $"/api/v1/scouting/players/{playerId}/shortlist?apply={apply.ToString().ToLowerInvariant()}";

        var response = remove
            ? await http.DeleteAsync(path)
            : await http.PostAsJsonAsync(path, new { shortlist, duration });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "shortlist_players")]
    [Description("Add several players to one of the user's shortlists ('sélections' in a French game) at once, " +
                 "through each player's own menu in the running game, as shortlist_player does for one. Up to 50 " +
                 "players per call, by FM id: players the user's scouting lists hold (get_scouted_players), or that " +
                 "search_database, get_competition_stats or get_expiring_contracts_by_league has listed; e.g. every player " +
                 "get_expiring_contracts_by_league found in a league. The user's shortlists are in get_scouting; once there are " +
                 "several, name the one to add them to. Players the game doesn't offer to add right now (on a shortlist " +
                 "already, say) are skipped with the reason; ids no list holds come back as notFound. By default a dry " +
                 "run that lists the players and the menu entry it would pick (e.g. 'Add to shortlist > Moneyball > " +
                 "Indefinitely'), in the game's language. Show the user how many players it covers and ask. To apply, " +
                 "call again with apply=true and expectedPlayers set to the dry run's count: if the plan has changed " +
                 "since, nothing is sent. Applying stops at the first player the game refuses and says so, keeping the " +
                 "ones already added. About a second per player. Refused while a match is being played.")]
    public static async Task<string> ShortlistPlayers(
        IHttpClientFactory httpFactory,
        [Description("The players' FM ids (at most 50).")]
        List<int> playerIds,
        [Description("The shortlist's name as get_scouting lists it (the default one's is the game's label for it, " +
                     "e.g. '(Par défaut)'). Needed once the user has several.")]
        string? shortlist = null,
        [Description("How long they stay: Indefinitely (the default), OneMonth, ThreeMonths, SixMonths or OneYear.")]
        string duration = "Indefinitely",
        [Description("False (the default) only checks. True adds them: only once the user has agreed.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/players/shortlist?apply={apply.ToString().ToLowerInvariant()}",
            new { playerIds, shortlist, duration, expectedPlayers });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "create_shortlist")]
    [Description("Make a new shortlist ('sélection' in a French game) in the running game, by name, as its 'new " +
                 "shortlist' dialog does, e.g. to gather players found with get_competition_stats; shortlist_player " +
                 "then adds players to it by name. By default a dry run that checks the name (1 to 100 characters, not " +
                 "already a shortlist's) and lists the user's shortlists; call again with apply=true once the user has " +
                 "agreed. The game only makes it while its shortlist screen is open: ask the user to open that screen " +
                 "first. Renaming, deleting and switching the list the shortlist screen shows aren't covered yet. " +
                 "Refused while a match is being played.")]
    public static async Task<string> CreateShortlist(
        IHttpClientFactory httpFactory,
        [Description("The new shortlist's name.")]
        string name,
        [Description("False (the default) only checks. True makes the shortlist: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/scouting/shortlists?apply={apply.ToString().ToLowerInvariant()}",
            new { name });

        return await response.ReadContentOrError();
    }
}
