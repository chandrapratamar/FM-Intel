using System.Globalization;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Database;
using FootballManager.Domain.Matches;
using FootballManager.Domain.Players;
using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Matches;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads other teams through the MCPFM plugin. A team is reached through a list that holds it (the user's league, or a
// competition of one of the user's fixtures, from the user's manager; or the game's search results, from the game) and
// read like the user's own: its fixture list, each match's numbers and lineups, its squad. The team goes along as the
// "team" context, which decides whose lineup a past match gives.
internal sealed class TeamsBridgeClient(
    GameBridge bridge, GameVocabulary vocabulary, DatabaseSearchBridgeClient search, CompetitionPlaces competitionPlaces)
    : ITeamsGameClient
{
    // What the user's scouting can tell of another team's players, and their season.
    private static readonly string[] SquadPaths =
    [
        GameConstants.UniqueId, GameConstants.Name, GameConstants.Age, GameConstants.Positions, GameConstants.BestRole,
        GameConstants.IsInjured, GameConstants.AverageRating, .. GameConstants.PlayerSeasonStats
    ];

    // Where each known team is, by id, once listed: its path, from the game root when found by the search.
    private readonly Dictionary<int, (string Path, string Name, bool OnGame)> _teams = [];

    public async Task<List<KnownTeam>> GetTeamsAsync(CancellationToken cancellationToken = default)
    {
        var league = bridge.GetRecordAsync<BridgeLeagueDto>(BridgeQuery.FromHuman().Props([TeamConstants.LeagueName]), cancellationToken);
        var leagueTeams = TeamListAsync(TeamConstants.LeagueTeams, cancellationToken);
        var fixtures = bridge.GetListAsync<BridgeFixtureDto>(
            BridgeQuery.FromHuman()
                .List(TeamConstants.OwnFixtures)
                .FixtureWindow()
                .Props([MatchConstants.Date, MatchConstants.Competition, MatchConstants.IsFriendly]),
            cancellationToken,
            gapsExpected: true);

        await Task.WhenAll(league, leagueTeams, fixtures);

        var leagueName = (await league).Values.Name ?? string.Empty;
        var known = new List<KnownTeam>();
        Add(known, await leagueTeams, TeamConstants.LeagueTeams, leagueName);

        // Every other competition the user plays in this season, through the first of its fixtures.
        var competitions = (await fixtures).Items
            .Select((fixture, index) => (fixture.Values, Path: TeamConstants.Item(TeamConstants.OwnFixtures, index)))
            .Where(fixture => fixture.Values.IsFriendly != true && fixture.Values.Competition is { } name && name != leagueName)
            .GroupBy(fixture => fixture.Values.Competition!)
            .Select(group => (Name: group.Key, TeamsPath: $"{group.First().Path}.{TeamConstants.CompetitionTeams}"))
            .ToList();

        var lists = await Task.WhenAll(competitions.Select(competition => TeamListAsync(competition.TeamsPath, cancellationToken)));

        for (var i = 0; i < competitions.Count; i++)
        {
            Add(known, lists[i], competitions[i].TeamsPath, competitions[i].Name);
        }

        return known;
    }

    public async Task<KnownTeam?> GetSearchedTeamAsync(int clubId, CancellationToken cancellationToken = default)
    {
        if (await search.LocateAsync(DatabaseRecordKind.Club, clubId, cancellationToken) is not { } club)
        {
            return null;
        }

        var path = $"{club}.{TeamConstants.MainTeam}";
        var team = await bridge.GetRecordAsync<BridgeSearchedTeamDto>(
            BridgeQuery.FromGame().Base(path).Props([GameConstants.UniqueId, GameConstants.Name, TeamConstants.DivisionName]),
            cancellationToken);

        if (team.Values is not { Id: { } id, Name: { } name })
        {
            return null;
        }

        _teams[id] = (path, name, OnGame: true);
        return new KnownTeam(id, name, team.Values.League ?? string.Empty);
    }

    /// <summary>
    /// Where a team is, for other clients to reach it (its squad): the root its path starts from, the path, and its name.
    /// Null for a team neither the user's competitions nor the game's search have listed.
    /// </summary>
    public async Task<(string Root, string Path, string Name)?> LocateAsync(int teamId, CancellationToken cancellationToken = default)
    {
        if (!_teams.ContainsKey(teamId))
        {
            await GetTeamsAsync(cancellationToken);
        }

        if (!_teams.ContainsKey(teamId))
        {
            await GetSearchedTeamAsync(teamId, cancellationToken);
        }

        return _teams.TryGetValue(teamId, out var team)
            ? (team.OnGame ? GameConstants.GameRoot : GameConstants.HumanRoot, team.Path, team.Name)
            : null;
    }

    public async Task<FormationAnalysis> GetFormationAnalysisAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var record = await bridge.GetRecordAsync<BridgeFormationAnalysisDto>(
            From(root).Base(path).Props([PreparationConstants.ExpectedFormations]), cancellationToken);

        return new FormationAnalysis
        {
            TeamId = teamId,
            TeamName = name,
            Used = FormationAnalysisMapping.Phases(record.Values.Formations?.FormationsUsed),
            Faced = FormationAnalysisMapping.Phases(record.Values.Formations?.FormationsFaced)
        };
    }

    // Join the two phase reports by player index so each position and role stays with its player.
    public async Task<ExpectedLineup> GetExpectedLineupAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var keys = vocabulary.KeysAsync(cancellationToken);
        var withBallRead = ExpectedTacticAsync(root, path, inPossession: true, cancellationToken);
        var withoutBallRead = ExpectedTacticAsync(root, path, inPossession: false, cancellationToken);
        await Task.WhenAll(keys, withBallRead, withoutBallRead);

        var withBall = await withBallRead;
        var withoutBall = await withoutBallRead;

        var slots = withBall.Values.Tactic?.Players ?? [];
        var outOfPossession = (withoutBall.Values.Tactic?.Players ?? [])
            .Where(slot => slot.Player?.Index is not null)
            .GroupBy(slot => slot.Player!.Index!.Value)
            .ToDictionary(group => group.Key, group => group.First());

        var players = await Task.WhenAll(slots.Select((_, i) => bridge.GetRecordAsync<BridgeExpectedPlayerDto>(
            From(root).Base($"{TeamConstants.Item($"{path}.{PreparationConstants.ExpectedPlayers}", i)}.{PreparationConstants.ExpectedPlayer}")
                .Ref(PreparationConstants.TeamRequestingReport, TeamConstants.OwnTeam)
                .Context(TacticConstants.InPossession, true)
                .Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken)));

        var tacticKeys = await keys;

        return new ExpectedLineup
        {
            TeamId = teamId,
            TeamName = name,
            Formation = withBall.Values.Tactic?.FormationType,
            OutOfPossessionFormation = withoutBall.Values.Tactic?.FormationType,
            Summary = withBall.Values.Tactic?.TacticSummaryString,
            Players = slots.Select((slot, i) =>
            {
                var (role, duty) = Decode(slot.Role, tacticKeys, inPossession: true);
                var other = slot.Player?.Index is { } index ? outOfPossession.GetValueOrDefault(index) : null;
                var (otherRole, otherDuty) = Decode(other?.Role, tacticKeys, inPossession: false);

                return new ExpectedPlayer
                {
                    PlayerId = players[i].Values.Id,
                    Name = players[i].Values.Name,
                    Position = slot.Position is { } mask ? PositionMasks.ToPosition(mask)?.Code : null,
                    Role = role,
                    Duty = duty,
                    OutOfPossessionPosition = other?.Position is { } otherMask ? PositionMasks.ToPosition(otherMask)?.Code : null,
                    OutOfPossessionRole = otherRole,
                    OutOfPossessionDuty = otherDuty
                };
            }).ToList()
        };
    }

    public async Task<GoalAnalysis> GetGoalAnalysisAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var goalsRead = bridge.GetRecordAsync<BridgeGoalAnalysisDto>(
            From(root).Base(path).Props([
                PreparationConstants.GoalsScored, PreparationConstants.GoalsConceded, PreparationConstants.AssistsScored,
                PreparationConstants.AssistsConceded, PreparationConstants.ScorerPositions, PreparationConstants.ConcederPositions
            ]),
            cancellationToken);
        var setPiecesRead = bridge.GetRecordAsync<BridgeSetPieceAnalysisDto>(
            From(root).Base(path).WithHumanAndTeam().Context(PreparationConstants.SetPieceAboutUs, false)
                .Props([PreparationConstants.SetPieceAnalysis]),
            cancellationToken);
        await Task.WhenAll(goalsRead, setPiecesRead);

        var goals = (await goalsRead).Values;
        var placeholders = GoalAnalysisMapping.Placeholders(
            goals.GoalsScored?.SummaryStrings, goals.AssistsScored?.SummaryStrings,
            goals.GoalsConceded?.SummaryStrings, goals.AssistsConceded?.SummaryStrings);

        return new GoalAnalysis
        {
            TeamId = teamId,
            TeamName = name,
            Scoring = GoalAnalysisMapping.Pattern(goals.GoalsScored, goals.AssistsScored, goals.ScorerPositions, placeholders),
            Conceding = GoalAnalysisMapping.Pattern(goals.GoalsConceded, goals.AssistsConceded, goals.ConcederPositions, placeholders),
            SetPieces = GoalAnalysisMapping.SetPieces((await setPiecesRead).Values.Graphs)
        };
    }

    // The report and the injury list together, then each banned player's name through the ban.
    public async Task<OppositionReport> GetOppositionReportAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var reportRead = bridge.GetRecordAsync<BridgeOppositionReportDto>(
            From(root).Base(path).Props(PreparationConstants.ReportPaths), cancellationToken);
        var injuredRead = bridge.GetListAsync<BridgeInjuredPlayerDto>(
            From(root).List($"{path}.{PreparationConstants.InjuryList}").Props(PreparationConstants.InjuredPaths),
            cancellationToken,
            gapsExpected: true);
        await Task.WhenAll(reportRead, injuredRead);

        var report = (await reportRead).Values;
        var bans = report.Bans ?? [];
        var banned = await Task.WhenAll(bans.Select((_, i) => bridge.GetRecordAsync<BridgeReportPlayerDto>(
            From(root).Base($"{TeamConstants.Item($"{path}.{PreparationConstants.Bans}", i)}.{PreparationConstants.BannedPlayer}")
                .Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken)));

        return new OppositionReport
        {
            TeamId = teamId,
            TeamName = name,
            Scout = report.Scout,
            Assessment = report.Assessment,
            KeyPlayer = report.KeyPlayerName is null ? null : new ReportPlayer { PlayerId = report.KeyPlayerId, Name = report.KeyPlayerName },
            Strengths = OppositionReportMapping.Notes(report.Strengths),
            Weaknesses = OppositionReportMapping.Notes(report.Weaknesses),
            Injuries = (await injuredRead).Items.Select(item => OppositionReportMapping.Injured(item.Values)).ToList(),
            ReturnsNote = report.ReturnsNote,
            Suspensions = bans.Select((ban, i) => OppositionReportMapping.Ban(ban, banned[i].Values)).ToList()
        };
    }

    public async Task<ExpectedTactics> GetExpectedTacticsAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var styleRead = bridge.GetRecordAsync<BridgeTacticalStyleValuesDto>(
            From(root).Base(path)
                .Ref(PreparationConstants.TeamRequestingReport, TeamConstants.OwnTeam)
                .Props([PreparationConstants.TacticalStyle]),
            cancellationToken);
        var managerRead = bridge.GetRecordAsync<BridgeManagerDto>(
            From(root).Base($"{path}.{PreparationConstants.Manager}").Props(PreparationConstants.ManagerPaths), cancellationToken);
        await Task.WhenAll(styleRead, managerRead);

        var style = (await styleRead).Values.Style;
        var ids = (style?.InPossessionInstructionList ?? []).Concat(style?.OutOfPossessionInstructionList ?? []);
        var names = await bridge.GetNamesAsync(ids.Where(id => id > 0).Select(id => (ulong)id), cancellationToken);

        return new ExpectedTactics
        {
            TeamId = teamId,
            TeamName = name,
            Style = style?.TacticalStyleName,
            StyleDescription = style?.TacticalStyleString,
            InPossessionInstructions = ExpectedTacticsMapping.Instructions(style?.InPossessionInstructionList, names),
            OutOfPossessionInstructions = ExpectedTacticsMapping.Instructions(style?.OutOfPossessionInstructionList, names),
            Manager = ExpectedTacticsMapping.Manager((await managerRead).Values)
        };
    }

    public async Task<DataHubReport> GetDataHubAsync(int teamId, CancellationToken cancellationToken = default)
    {
        var (root, path, name) = await RequireAsync(teamId, cancellationToken);
        var hub = (await bridge.GetRecordAsync<BridgeDataHubValuesDto>(
            From(root).Base(path)
                .Ref(PreparationConstants.TeamRequestingReport, TeamConstants.OwnTeam)
                .Props([PreparationConstants.KeyFindings]),
            cancellationToken)).Values.KeyFindings;

        BridgeObservationDto?[] visuals =
            [hub?.GeneralPerformanceVisual, hub?.OffensivePerformanceVisual, hub?.DefensivePerformanceVisual];
        return new DataHubReport
        {
            TeamId = teamId,
            TeamName = name,
            Summary = hub?.PerformanceSummary,
            Areas = visuals.Select(DataHubMapping.Area).OfType<PerformanceArea>().ToList(),
            KeyFindings = DataHubMapping.Findings(hub?.SubjectRecordList)
        };
    }

    public async Task<TeamSeason> GetSeasonAsync(int teamId, CancellationToken cancellationToken = default)
    {
        if (!_teams.ContainsKey(teamId))
        {
            await GetTeamsAsync(cancellationToken);
        }

        var team = _teams.TryGetValue(teamId, out var known)
            ? known
            : throw new ArgumentException($"Team {teamId} isn't in the user's league or competitions.", nameof(teamId));

        try
        {
            return await ReadSeasonAsync(teamId, team, cancellationToken);
        }
        finally
        {
            await OwnTeam.RestoreAsync(bridge);
        }
    }

    // Five reads in all, each over the whole fixture list (rows in the same order): the summaries with the lineup in
    // possession, the home side's numbers, the away side's, the lineup out of possession; and the squad.
    private async Task<TeamSeason> ReadSeasonAsync(
        int teamId, (string Path, string Name, bool OnGame) team, CancellationToken cancellationToken)
    {
        var (path, name, _) = team;
        var fixtureList = $"{path}.{TeamConstants.FixtureList}";

        var keys = vocabulary.KeysAsync(cancellationToken);
        var fixtures = bridge.GetListAsync<BridgeFixtureDto>(
            OnTeam(team).List(fixtureList).Context(TacticConstants.InPossession, true).Props(MatchConstants.Summary),
            cancellationToken,
            gapsExpected: true);
        var homeStats = SidesAsync(team, fixtureList, isHome: true, cancellationToken);
        var awayStats = SidesAsync(team, fixtureList, isHome: false, cancellationToken);
        var withoutBall = bridge.GetListAsync<BridgeMatchLineupDto>(
            OnTeam(team).List(fixtureList).Context(TacticConstants.InPossession, false).Props([MatchConstants.Lineup]),
            cancellationToken,
            gapsExpected: true);
        var squad = bridge.GetListAsync<BridgePlayerDto>(
            OnTeam(team).List($"{path}.{TeamConstants.Players}").Props(SquadPaths),
            cancellationToken,
            gapsExpected: true);

        await Task.WhenAll(keys, fixtures, homeStats, awayStats, withoutBall, squad);

        // A match names its players by their place in the game's database, which the squad's rows give.
        var players = (await squad).Items
            .Where(player => player.Source?.Index is not null)
            .GroupBy(player => player.Source!.Index!.Value)
            .ToDictionary(group => group.Key, group => group.First().Values.Adapt<Player>());

        var squadRoot = team.OnGame ? GameConstants.GameRoot : GameConstants.HumanRoot;

        foreach (var player in players.Values)
        {
            if (player.Id > 0)
            {
                var playerPath = $"{path}.{TeamConstants.Players}[{GameConstants.UniqueId}={player.Id.ToString(CultureInfo.InvariantCulture)}]";
                competitionPlaces.Remember(player.Id, new PlayerPlace(squadRoot, playerPath));
            }
        }

        var names = await keys;
        var home = (await homeStats).Items;
        var away = (await awayStats).Items;
        var outOfPossession = (await withoutBall).Items;

        // The stats lists follow the fixture list row for row: undated fixtures are left out after pairing.
        var matches = (await fixtures).Items
            .Select((fixture, index) => (Fixture: fixture.Values, Index: index))
            .Where(row => row.Fixture.HasDate)
            .Select(row => Match(
                teamId,
                row.Fixture,
                home.ElementAtOrDefault(row.Index)?.Values.Stats,
                away.ElementAtOrDefault(row.Index)?.Values.Stats,
                outOfPossession.ElementAtOrDefault(row.Index)?.Values.Entries ?? [],
                players,
                names));

        return new TeamSeason
        {
            TeamId = teamId,
            TeamName = name,
            Matches = matches.ToList(),
            Squad = players.Values.ToList()
        };
    }

    // The team as context, and the fixture list sized like the user's (its path may go through the user's fixtures).
    private static BridgeQuery OnTeam((string Path, string Name, bool OnGame) team)
    {
        return (team.OnGame ? BridgeQuery.FromGame() : BridgeQuery.FromHuman())
            .FixtureWindow()
            .Ref(TeamConstants.TeamContext, team.Path);
    }

    private async Task<(string Root, string Path, string Name)> RequireAsync(int teamId, CancellationToken cancellationToken)
    {
        return await LocateAsync(teamId, cancellationToken)
            ?? throw new ArgumentException($"Team {teamId} isn't in the user's league or competitions.", nameof(teamId));
    }

    private static BridgeQuery From(string root)
    {
        return root == GameConstants.GameRoot ? BridgeQuery.FromGame() : BridgeQuery.FromHuman();
    }

    // The expected line-up with the roles of one phase, as the user's team's report asks for it.
    private Task<BridgeRecordDto<BridgeExpectedTacticValuesDto>> ExpectedTacticAsync(
        string root, string path, bool inPossession, CancellationToken cancellationToken)
    {
        return bridge.GetRecordAsync<BridgeExpectedTacticValuesDto>(
            From(root).Base(path)
                .Ref(PreparationConstants.TeamRequestingReport, TeamConstants.OwnTeam)
                .Context(TacticConstants.InPossession, inPossession)
                .Props([PreparationConstants.ExpectedTactic]),
            cancellationToken);
    }

    private static (string? Role, string? Duty) Decode(ulong? mask, TacticKeys keys, bool inPossession)
    {
        return mask is { } value ? ExpectedRoles.Decode(value, keys.Roles(inPossession), keys.Duties(inPossession)) : (null, null);
    }

    private Task<BridgeListDto<BridgeTeamDto>> TeamListAsync(string path, CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeTeamDto>(
            BridgeQuery.FromHuman().FixtureWindow().List(path).Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken,
            gapsExpected: true);
    }

    // A team keeps the first list it's found in; it's reached by its place in that list.
    private void Add(List<KnownTeam> known, BridgeListDto<BridgeTeamDto> teams, string listPath, string competition)
    {
        for (var i = 0; i < teams.Items.Count; i++)
        {
            if (teams.Items[i].Values is { Id: { } id, Name: { } name } && known.All(team => team.Id != id))
            {
                known.Add(new KnownTeam(id, name, competition));
                _teams[id] = (TeamConstants.Item(listPath, i), name, OnGame: false);
            }
        }
    }

    private static TeamMatch Match(
        int teamId, BridgeFixtureDto fixture, BridgeTeamMatchStatsDto? home, BridgeTeamMatchStatsDto? away,
        List<BridgeLineupEntryDto> withoutBall, Dictionary<int, Player> players, TacticKeys keys)
    {
        var summary = fixture.Adapt<MatchSummary>();
        summary.TeamId = teamId;

        // Friendlies and matches to come carry no numbers worth reading.
        if (!summary.IsPlayed || summary.IsFriendly)
        {
            return new TeamMatch { Summary = summary };
        }

        var isHome = summary.Venue == Venue.Home;
        var withBall = fixture.Lineup ?? [];
        summary.Formation = LineupShapes.Of(withBall);
        summary.OutOfPossessionFormation = LineupShapes.Of(withoutBall);

        var stats = (isHome ? home : away).Adapt<TeamMatchStats?>();
        var opponentStats = (isHome ? away : home).Adapt<TeamMatchStats?>();

        // A result the game only simulated has no numbers: zero shots and zero xG on both sides.
        var simulated = Empty(stats) && Empty(opponentStats);

        return new TeamMatch
        {
            Summary = summary,
            Stats = simulated ? null : stats,
            OpponentStats = simulated ? null : opponentStats,
            Lineup = Lineup(withBall, withoutBall, players, keys)
        };
    }

    // One side's numbers in every fixture of the list.
    private Task<BridgeListDto<BridgeMatchSideDto>> SidesAsync(
        (string Path, string Name, bool OnGame) team, string fixtureList, bool isHome, CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeMatchSideDto>(
            OnTeam(team).List(fixtureList).Context(MatchConstants.IsHomeTeam, isHome).Props([MatchConstants.TeamStats]),
            cancellationToken,
            gapsExpected: true);
    }

    // The match's players in selection order, each with his position and role in both phases (see LineupPairing).
    private static List<TeamLineupEntry> Lineup(
        List<BridgeLineupEntryDto> withBall, List<BridgeLineupEntryDto> withoutBall, Dictionary<int, Player> players, TacticKeys keys)
    {
        var outOfPossession = LineupPairing.OutOfPossessionBySlot(withBall, withoutBall);

        return withBall.OrderBy(entry => entry.TeamSelectionIndex).Select(entry =>
        {
            var player = entry.Player?.Index is { } index ? players.GetValueOrDefault(index) : null;
            var other = entry.TeamSelectionIndex is { } slot ? outOfPossession.GetValueOrDefault(slot) : null;

            return new TeamLineupEntry
            {
                PlayerId = player?.Id,
                Name = player?.Name,
                IsStarter = LineupShapes.IsStarter(entry),
                InPossessionPosition = entry.Position is { } mask ? PositionMasks.ToPosition(mask) : null,
                InPossessionRole = entry.PositionRole is { } role ? keys.InPossessionRoles.GetValueOrDefault(role) : null,
                OutOfPossessionPosition = other?.Position is { } otherMask ? PositionMasks.ToPosition(otherMask) : null,
                OutOfPossessionRole = other?.PositionRole is { } otherRole ? keys.OutOfPossessionRoles.GetValueOrDefault(otherRole) : null
            };
        }).ToList();
    }

    private static bool Empty(TeamMatchStats? stats)
    {
        return stats is null || ((stats.Shots ?? 0) == 0 && (stats.ExpectedGoals ?? 0) == 0);
    }
}
