using System.Globalization;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Competitions;
using FootballManager.Domain.Players;
using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Teams;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads competitions' stats screens through the MCPFM plugin. A competition is reached through a list holding it (the
// user's league from his club; the others through the user's continent's nations and their leagues), read with the
// stat's table and stage as contexts. A table's players are read in full from their rows, with the user's manager and
// team as contexts, so the game answers with what the club's scouting knows of them. A competition's teams are its
// TeamList, each read squad by squad.
internal sealed class CompetitionsBridgeClient(GameBridge bridge, GameVocabulary vocabulary, CompetitionPlaces places)
    : ICompetitionsGameClient
{
    // Shared by every request: two tool calls at once would otherwise read tables side by side.
    private static readonly SemaphoreSlim TableReads = new(1, 1);

    private const int SquadsAtOnce = 4;

    // Where each known competition is, by id, once listed.
    private readonly Dictionary<int, string> _paths = [];
    private CompetitionInfo? _userLeague;

    public async Task<CompetitionInfo> GetUserLeagueAsync(CancellationToken cancellationToken = default)
    {
        if (_userLeague is not null)
        {
            return _userLeague;
        }

        var league = await bridge.GetRecordAsync<BridgeCompetitionDto>(
            BridgeQuery.FromHuman().Base(CompetitionConstants.UserLeague).Props(CompetitionConstants.CompetitionProperties),
            cancellationToken);

        _userLeague = league.Values.Adapt<CompetitionInfo>();
        _userLeague.IsUserLeague = true;
        _paths[_userLeague.Id] = CompetitionConstants.UserLeague;
        return _userLeague;
    }

    public async Task<int?> GetUserTeamIdAsync(CancellationToken cancellationToken = default)
    {
        var team = await bridge.GetRecordAsync<BridgeTeamDto>(
            BridgeQuery.FromHuman().Base(TeamConstants.OwnTeam).Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken);

        return team.Values.Id;
    }

    // The user's league first, then each nation's leagues in the game's order; a league split in parts by its parts,
    // which are the ones with tables.
    public async Task<List<CompetitionInfo>> GetCompetitionsAsync(CancellationToken cancellationToken = default)
    {
        var userLeague = GetUserLeagueAsync(cancellationToken);
        var nations = bridge.GetListAsync<BridgeNationDto>(
            ForMen(BridgeQuery.FromHuman()).List(CompetitionConstants.Nations).Props([GameConstants.Name]),
            cancellationToken,
            gapsExpected: true);

        await Task.WhenAll(userLeague, nations);

        var nationNames = (await nations).Items.Select(nation => nation.Values.Name).ToList();
        var leaguePaths = nationNames.Select((_, index) => $"{TeamConstants.Item(CompetitionConstants.Nations, index)}.{CompetitionConstants.Leagues}").ToList();
        var leagues = await Task.WhenAll(leaguePaths.Select(path => CompetitionListAsync(path, cancellationToken)));

        var found = new List<(CompetitionInfo Competition, string Path)>();
        var parents = new List<(string Path, string? Nation)>();

        for (var nation = 0; nation < leagues.Length; nation++)
        {
            for (var index = 0; index < leagues[nation].Items.Count; index++)
            {
                var league = leagues[nation].Items[index].Values;
                var path = TeamConstants.Item(leaguePaths[nation], index);

                if (league.ChildCount > 0)
                {
                    parents.Add(($"{path}.{CompetitionConstants.Children}", nationNames[nation]));
                }
                else
                {
                    found.Add((Competition(league, nationNames[nation]), path));
                }
            }
        }

        var children = await Task.WhenAll(parents.Select(parent => CompetitionListAsync(parent.Path, cancellationToken)));

        for (var parent = 0; parent < parents.Count; parent++)
        {
            for (var index = 0; index < children[parent].Items.Count; index++)
            {
                found.Add((Competition(children[parent].Items[index].Values, parents[parent].Nation), TeamConstants.Item(parents[parent].Path, index)));
            }
        }

        var competitions = new List<CompetitionInfo> { await userLeague };

        foreach (var (competition, path) in found.Where(league => league.Competition.Id != competitions[0].Id))
        {
            competitions.Add(competition);
            _paths.TryAdd(competition.Id, path);
        }

        return competitions;
    }

    // One table at a time: the game answers a table's rows one frame after another, and several at once leave some
    // rows' players unanswered. A table read short is read once more.
    public async Task<CompetitionStatTable> GetStatTableAsync(
        int competitionId, CompetitionStat stat, CancellationToken cancellationToken = default)
    {
        var path = await PathAsync(competitionId, cancellationToken);
        await TableReads.WaitAsync(cancellationToken);

        try
        {
            var rows = await TableRowsAsync(path, stat, cancellationToken);

            if (rows.Any(row => row.PlayerId is null))
            {
                rows = await TableRowsAsync(path, stat, cancellationToken);
            }

            var header = await bridge.GetRecordAsync<BridgeStatHeaderDto>(
                OnTable(stat).Base($"{path}.{CompetitionConstants.Table}").Props([CompetitionConstants.Label]),
                cancellationToken);

            var table = new CompetitionStatTable
            {
                Stat = stat,
                Label = header.Values.Label,
                Rows = Rows(rows)
            };

            // Each player listed can be scouted or shortlisted from his row next.
            foreach (var row in table.Rows)
            {
                places.Remember(row.PlayerId, Place(path, stat, row.RowIndex));
            }

            return table;
        }
        finally
        {
            TableReads.Release();
        }
    }

    private async Task<List<BridgeStatRowDto>> TableRowsAsync(string path, CompetitionStat stat, CancellationToken cancellationToken)
    {
        var rows = await bridge.GetListAsync<BridgeStatRowDto>(
            OnTable(stat).List($"{path}.{CompetitionConstants.Rows}").Props(CompetitionConstants.RowProperties),
            cancellationToken,
            gapsExpected: true);

        return rows.Items.Select(row => row.Values).ToList();
    }

    public async Task<List<CompetitionPlayerProfile>> GetPlayersAsync(
        int competitionId, IReadOnlyList<CompetitionRowReference> rows, CancellationToken cancellationToken = default)
    {
        var path = await PathAsync(competitionId, cancellationToken);
        var keys = vocabulary.KeysAsync(cancellationToken);
        var statusKeys = vocabulary.StatusKeysAsync(cancellationToken);
        var players = rows.Select(row => bridge.GetRecordAsync<BridgeScoutedPlayerDto>(
            OnPlayer(path, row).Props(ScoutingConstants.PlayerBasics), cancellationToken)).ToList();
        var contracts = rows.Select(row => bridge.GetRecordAsync<BridgePlayerContractDto>(
            OnPlayer(path, row).Props(CompetitionConstants.ContractProperties), cancellationToken)).ToList();

        await Task.WhenAll(players.Cast<Task>().Concat(contracts).Append(keys).Append(statusKeys));

        var scouted = (await Task.WhenAll(players))
            .Select(player => player.Values)
            .ToList()
            .BuildAdapter()
            .AddParameters(MappingConfig.TacticKeysParameter, await keys)
            .AddParameters(MappingConfig.StatusKeysParameter, await statusKeys)
            .AdaptToType<List<ScoutedPlayer>>();

        var terms = await Task.WhenAll(contracts);

        return scouted.Select((player, index) => new CompetitionPlayerProfile
        {
            Player = player,
            Contract = terms[index].Values.Adapt<PlayerContract>()
        }).ToList();
    }

    // The squads a few at a time: a league's dozen take seconds one after another, and all at once they'd crowd the plugin.
    public async Task<List<CompetitionSquad>> GetSquadsAsync(int competitionId, CancellationToken cancellationToken = default)
    {
        var teamList = $"{await PathAsync(competitionId, cancellationToken)}.{CompetitionConstants.TeamList}";
        var teams = await bridge.GetListAsync<BridgeTeamDto>(
            ForMen(BridgeQuery.FromHuman()).List(teamList).Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken,
            gapsExpected: true);

        var listed = teams.Items
            .Select((team, index) => (team.Values, Path: TeamConstants.Item(teamList, index)))
            .Where(team => team.Values is { Id: not null, Name: not null })
            .ToList();

        var squads = new CompetitionSquad[listed.Count];

        await Parallel.ForEachAsync(
            Enumerable.Range(0, listed.Count),
            new ParallelOptions { MaxDegreeOfParallelism = SquadsAtOnce, CancellationToken = cancellationToken },
            async (index, token) =>
            {
                var (team, path) = listed[index];

                squads[index] = new CompetitionSquad
                {
                    TeamId = team.Id!.Value,
                    TeamName = team.Name!,
                    Players = await SquadAsync(path, token)
                };
            });

        return squads.ToList();
    }

    public async Task<DateOnly?> GetTodayAsync(CancellationToken cancellationToken = default)
    {
        var today = await bridge.GetRecordAsync<BridgeGameDateDto>(
            BridgeQuery.FromGame().Props([CompetitionConstants.Today]), cancellationToken);

        return DateOnly.TryParseExact(today.Values.Today, MatchConstants.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }

    // A team's players with their contracts, read with the user's manager and team as contexts as the game's screens
    // do, so it answers what the club knows (the wage, the value). Busy with other squads, the game can answer a row
    // before it has bound it: the squad is read once more, and a player still unanswered is left out. Each player read
    // can be shortlisted or scouted from his squad next.
    private async Task<List<ContractedPlayer>> SquadAsync(string teamPath, CancellationToken cancellationToken)
    {
        var squad = $"{teamPath}.{TeamConstants.Players}";
        var rows = await SquadRowsAsync(squad, gapsExpected: true, cancellationToken);

        if (rows.Any(Unanswered))
        {
            rows = await SquadRowsAsync(squad, gapsExpected: false, cancellationToken);
        }

        var players = rows.Where(row => !Unanswered(row)).Select(row => row.Values.Adapt<ContractedPlayer>()).ToList();

        foreach (var player in players)
        {
            places.Remember(player.Id, new PlayerPlace(
                GameConstants.HumanRoot,
                $"{squad}[{GameConstants.UniqueId}={player.Id.ToString(CultureInfo.InvariantCulture)}]",
                Contexts: [new(CompetitionConstants.GenderContext, CompetitionConstants.Men)]));
        }

        return players;
    }

    private async Task<List<BridgeRecordDto<BridgeContractedPlayerDto>>> SquadRowsAsync(
        string squad, bool gapsExpected, CancellationToken cancellationToken)
    {
        var rows = await bridge.GetListAsync<BridgeContractedPlayerDto>(
            ForMen(BridgeQuery.FromHuman()).List(squad).WithHumanAndTeam().Props(CompetitionConstants.SquadPlayerProperties),
            cancellationToken,
            gapsExpected);

        return rows.Items;
    }

    // Without his id or his contract's end, a player can't be listed or told apart from one whose contract has none.
    private static bool Unanswered(BridgeRecordDto<BridgeContractedPlayerDto> row)
    {
        return row.Values.Id is null
               || (row.Pending ?? []).Any(path => path is CompetitionConstants.ContractEndDate or CompetitionConstants.ContractHasEndDate);
    }

    // A row whose player the game didn't answer is left out; its rank still counts for the rows below it.
    private static List<CompetitionStatRow> Rows(List<BridgeStatRowDto> rows)
    {
        var ranks = Ranks(rows.Select(row => row.Rank).ToList());
        var ranked = new List<CompetitionStatRow>();

        for (var index = 0; index < rows.Count; index++)
        {
            if (rows[index].PlayerId is null)
            {
                continue;
            }

            var row = rows[index].Adapt<CompetitionStatRow>();
            row.Rank = ranks[index];
            row.RowIndex = index;
            ranked.Add(row);
        }

        return ranked;
    }

    // The game writes a rank once per group of tied players, in its language ("1st", "2nd"): "=" repeats the one above.
    internal static List<int> Ranks(IReadOnlyList<string?> written)
    {
        var ranks = new List<int>();
        var rank = 0;

        foreach (var text in written)
        {
            var digits = new string((text ?? string.Empty).TakeWhile(char.IsDigit).ToArray());
            rank = digits.Length > 0 ? int.Parse(digits, CultureInfo.InvariantCulture) : Math.Max(rank, 1);
            ranks.Add(rank);
        }

        return ranks;
    }

    private async Task<string> PathAsync(int competitionId, CancellationToken cancellationToken)
    {
        if (!_paths.ContainsKey(competitionId) && (await GetUserLeagueAsync(cancellationToken)).Id != competitionId)
        {
            await GetCompetitionsAsync(cancellationToken);
        }

        return _paths.TryGetValue(competitionId, out var path)
            ? path
            : throw new ArgumentException($"Competition {competitionId} isn't one whose stats the game keeps.", nameof(competitionId));
    }

    private Task<BridgeListDto<BridgeCompetitionDto>> CompetitionListAsync(string path, CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeCompetitionDto>(
            ForMen(BridgeQuery.FromHuman()).List(path).Props(CompetitionConstants.CompetitionProperties),
            cancellationToken,
            gapsExpected: true);
    }

    private static CompetitionInfo Competition(BridgeCompetitionDto league, string? nation)
    {
        var competition = league.Adapt<CompetitionInfo>();
        competition.Nation ??= nation;
        return competition;
    }

    // A stat's table, for all stages. The gender goes along for the lists the path may go through.
    private static List<KeyValuePair<string, long>> TableContexts(CompetitionStat stat)
    {
        return
        [
            new(CompetitionConstants.GenderContext, CompetitionConstants.Men),
            new(CompetitionConstants.StatContext, CompetitionConstants.StatIds[stat]),
            new(CompetitionConstants.StageContext, CompetitionConstants.AllStages)
        ];
    }

    private static BridgeQuery OnTable(CompetitionStat stat)
    {
        var query = BridgeQuery.FromHuman();

        foreach (var (name, value) in TableContexts(stat))
        {
            query = query.Context(name, value);
        }

        return query;
    }

    // A player at his row of a stat's table, which reaches him for reads and for his menu's actions.
    private static PlayerPlace Place(string path, CompetitionStat stat, int rowIndex)
    {
        return new PlayerPlace(GameConstants.HumanRoot, $"{path}.{CompetitionConstants.Row(rowIndex)}", Contexts: TableContexts(stat));
    }

    private static BridgeQuery OnPlayer(string path, CompetitionRowReference row)
    {
        return Place(path, row.Stat, row.RowIndex).Read().WithHumanAndTeam();
    }

    private static BridgeQuery ForMen(BridgeQuery query)
    {
        return query.Context(CompetitionConstants.GenderContext, CompetitionConstants.Men);
    }
}
