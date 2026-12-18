using System.Globalization;
using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Text;
using FootballManager.Domain.Matches;
using FootballManager.Domain.Teams;

namespace FootballManager.Application.Services;

public interface ITeamsService
{
    /// <summary>A scouting report on a team, named in the game's language (e.g. "Barcelone") or by its FM id.</summary>
    Task<Result<TeamReport>> GetTeamAsync(string team, CancellationToken cancellationToken = default);

    /// <summary>A team's formation analysis: shapes used and faced, in and out of possession.</summary>
    Task<Result<FormationAnalysis>> GetFormationAnalysisAsync(string team, CancellationToken cancellationToken = default);

    /// <summary>The line-up the game expects the team to play next, with roles in and out of possession.</summary>
    Task<Result<ExpectedLineup>> GetExpectedLineupAsync(string team, CancellationToken cancellationToken = default);

    /// <summary>A team's goal analysis: how it scores and concedes, and its set-piece notes.</summary>
    Task<Result<GoalAnalysis>> GetGoalAnalysisAsync(string team, CancellationToken cancellationToken = default);

    /// <summary>A team's opposition report overview and team news.</summary>
    Task<Result<OppositionReport>> GetOppositionReportAsync(string team, CancellationToken cancellationToken = default);

    /// <summary>A team's expected style and team instructions, and its manager's profile.</summary>
    Task<Result<ExpectedTactics>> GetExpectedTacticsAsync(string team, CancellationToken cancellationToken = default);

    Task<Result<DataHubReport>> GetDataHubAsync(string team, CancellationToken cancellationToken = default);
}

// Builds a scouting report from a team's competitive matches: its record, its numbers per match against what its
// opponents managed (overall, home and away), the shapes and starters it uses, and its squad.
public class TeamsService(ITeamsGameClient gameClient) : ITeamsService
{
    public const int RegularPlayersShown = 16;
    private const int SuggestionsShown = 12;

    public async Task<Result<TeamReport>> GetTeamAsync(string team, CancellationToken cancellationToken = default)
    {
        return await ReadAsync(team, async id => Report(await gameClient.GetSeasonAsync(id, cancellationToken)), cancellationToken);
    }

    public Task<Result<FormationAnalysis>> GetFormationAnalysisAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetFormationAnalysisAsync(id, cancellationToken), cancellationToken);
    }

    public Task<Result<ExpectedLineup>> GetExpectedLineupAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetExpectedLineupAsync(id, cancellationToken), cancellationToken);
    }

    public Task<Result<GoalAnalysis>> GetGoalAnalysisAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetGoalAnalysisAsync(id, cancellationToken), cancellationToken);
    }

    public Task<Result<OppositionReport>> GetOppositionReportAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetOppositionReportAsync(id, cancellationToken), cancellationToken);
    }

    public Task<Result<ExpectedTactics>> GetExpectedTacticsAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetExpectedTacticsAsync(id, cancellationToken), cancellationToken);
    }

    public Task<Result<DataHubReport>> GetDataHubAsync(string team, CancellationToken cancellationToken = default)
    {
        return ReadAsync(team, id => gameClient.GetDataHubAsync(id, cancellationToken), cancellationToken);
    }

    // Finds the team, then reads from it by its id.
    private async Task<Result<T>> ReadAsync<T>(string team, Func<int, Task<T>> read, CancellationToken cancellationToken)
    {
        try
        {
            var found = Find(team, await gameClient.GetTeamsAsync(cancellationToken));

            // Any other club, once the database search has listed it.
            if (found.IsFailed && Id(team) is { } id && await gameClient.GetSearchedTeamAsync(id, cancellationToken) is { } searched)
            {
                found = Result.Ok(searched);
            }

            if (found.IsFailed)
            {
                return found.ToResult<T>();
            }

            return Result.Ok(await read(found.Value.Id));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<T>(new GameUnavailableError(exception.Message));
        }
    }

    // By FM id, by name (ignoring case and accents), or by a name that contains or is contained in the one given.
    internal static Result<KnownTeam> Find(string team, List<KnownTeam> teams)
    {
        var known = teams.DistinctBy(t => t.Id).ToList();
        var wanted = Normalise(team);
        var exact = wanted.Length == 0 ? [] : known.Where(t => Normalise(t.Name) == wanted).ToList();

        // A name made of digits ("1860") is a name first, then an id.
        if (exact.Count == 1)
        {
            return Result.Ok(exact[0]);
        }

        if (Id(team) is { } id)
        {
            if (known.FirstOrDefault(t => t.Id == id) is { } byId)
            {
                return Result.Ok(byId);
            }

            if (exact.Count == 0 && !known.Any(t => Normalise(t.Name).Contains(wanted)))
            {
                return Fail($"No team with id {id} in the user's league or competitions, nor among the clubs the database " +
                            "search has found (search for it first).");
            }
        }

        if (wanted.Length == 0)
        {
            return Fail("Name the team, or give its FM id.");
        }

        var close = exact.Count > 0
            ? exact
            : known.Where(t => Normalise(t.Name).Contains(wanted) || wanted.Contains(Normalise(t.Name))).ToList();

        return close.Count switch
        {
            1 => Result.Ok(close[0]),
            > 1 => Fail($"'{team}' matches several teams: {Describe(close)}. Use the full name or the id."),
            _ => Fail($"No team called '{team}' in the user's league or competitions (names are in the game's language). " +
                      $"Close ones: {Describe(Suggestions(wanted, known))}. Any other club can be found with the " +
                      "database search, then asked for by its id.")
        };
    }

    private static int? Id(string team)
    {
        return int.TryParse(team, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
    }

    // Teams sharing a word start with the name given, else the user's league.
    private static List<KnownTeam> Suggestions(string wanted, List<KnownTeam> teams)
    {
        if (teams.Count == 0)
        {
            return [];
        }

        var words = Words(wanted).Where(word => word.Length >= 3).ToList();
        var similar = teams.Where(t => Words(Normalise(t.Name)).Any(word => words.Any(w => Prefix(word, w) >= 3))).ToList();

        return (similar.Count > 0 ? similar : teams.Where(t => t.Competition == teams[0].Competition).ToList())
            .Take(SuggestionsShown)
            .ToList();
    }

    private static TeamReport Report(TeamSeason season)
    {
        var competitive = season.Matches.Where(m => m.Summary.IsPlayed && !m.Summary.IsFriendly).ToList();
        var summaries = competitive.Select(m => m.Summary).ToList();

        return new TeamReport
        {
            TeamId = season.TeamId,
            TeamName = season.TeamName,
            Overall = MatchRecord.Of(summaries),
            Home = MatchRecord.Of(summaries.Where(m => m.Venue == Venue.Home)),
            Away = MatchRecord.Of(summaries.Where(m => m.Venue == Venue.Away)),
            Style = Profile(competitive),
            HomeStyle = Profile(competitive.Where(m => m.Summary.Venue == Venue.Home)),
            AwayStyle = Profile(competitive.Where(m => m.Summary.Venue == Venue.Away)),
            Lineup = Usual(competitive),
            Squad = season.Squad.OrderByDescending(p => p.SeasonStats?.Appearances ?? 0).ToList(),
            Played = summaries,
            Upcoming = season.Matches.Where(m => !m.Summary.IsPlayed).Select(m => m.Summary).ToList()
        };
    }

    // Only matches the game kept numbers for: it doesn't for every result it simulates away from the user.
    private static StyleProfile Profile(IEnumerable<TeamMatch> matches)
    {
        var withNumbers = matches.Where(m => m.Stats is not null && m.OpponentStats is not null).ToList();

        return new StyleProfile
        {
            Matches = withNumbers.Count,
            For = Average(withNumbers.Select(m => m.Stats!)),
            Against = Average(withNumbers.Select(m => m.OpponentStats!))
        };
    }

    private static StyleAverages Average(IEnumerable<TeamMatchStats> matches)
    {
        var stats = matches.ToList();

        double? Mean(Func<TeamMatchStats, double?> value)
        {
            var values = stats.Select(value).OfType<double>().ToList();
            return values.Count == 0 ? null : values.Average();
        }

        return new StyleAverages
        {
            Possession = Mean(s => s.Possession),
            ExpectedGoals = Mean(s => s.ExpectedGoals),
            Shots = Mean(s => s.Shots),
            ShotsOnTarget = Mean(s => s.ShotsOnTarget),
            LongShots = Mean(s => s.LongShots),
            ChancesCreated = Mean(s => s.ChancesCreated),
            Crosses = Mean(s => s.Crosses),
            CrossCompletionPercentage = Mean(s => s.CrossCompletionPercentage),
            Passes = Mean(s => s.Passes),
            PassCompletionPercentage = Mean(s => s.PassCompletionPercentage),
            ProgressivePasses = Mean(s => s.ProgressivePasses),
            FinalThirdPasses = Mean(s => s.FinalThirdPasses),
            PassesPerDefensiveAction = Mean(s => s.PassesPerDefensiveAction),
            Tackles = Mean(s => s.Tackles),
            HeaderCompletionPercentage = Mean(s => s.HeaderCompletionPercentage),
            Fouls = Mean(s => s.Fouls)
        };
    }

    private static UsualLineup Usual(List<TeamMatch> matches)
    {
        var starts = matches.SelectMany(m => m.Lineup.Where(entry => entry.IsStarter)).ToList();

        return new UsualLineup
        {
            InPossessionShapes = Counts(matches.Select(m => m.Summary.Formation)),
            OutOfPossessionShapes = Counts(matches.Select(m => m.Summary.OutOfPossessionFormation)),
            Players = starts
                .GroupBy(entry => entry.PlayerId?.ToString(CultureInfo.InvariantCulture) ?? entry.Name)
                .Where(group => group.Key is not null)
                .Select(group => new RegularPlayer
                {
                    PlayerId = group.First().PlayerId,
                    Name = group.First().Name,
                    Starts = group.Count(),
                    Position = MostCommon(group.Select(entry => entry.InPossessionPosition?.Code)),
                    Role = MostCommon(group.Select(entry => entry.InPossessionRole)),
                    OutOfPossessionPosition = MostCommon(group.Select(entry => entry.OutOfPossessionPosition?.Code)),
                    OutOfPossessionRole = MostCommon(group.Select(entry => entry.OutOfPossessionRole))
                })
                .OrderByDescending(player => player.Starts)
                .Take(RegularPlayersShown)
                .ToList()
        };
    }

    private static Dictionary<string, int> Counts(IEnumerable<string?> values)
    {
        return values.OfType<string>()
            .GroupBy(value => value)
            .OrderByDescending(group => group.Count())
            .ToDictionary(group => group.Key, group => group.Count());
    }

    private static string? MostCommon(IEnumerable<string?> values)
    {
        return values.OfType<string>().GroupBy(value => value).OrderByDescending(group => group.Count()).FirstOrDefault()?.Key;
    }

    private static Result<KnownTeam> Fail(string message)
    {
        return Result.Fail<KnownTeam>(new ValidationError("team", [message]));
    }

    private static string Describe(IEnumerable<KnownTeam> teams)
    {
        return string.Join(", ", teams.Select(t => $"{t.Name} ({t.Competition}, id {t.Id})"));
    }

    private static string Normalise(string name)
    {
        return GameNames.Normalise(name);
    }

    private static IEnumerable<string> Words(string name)
    {
        return name.Split([' ', '-', '.', '\''], StringSplitOptions.RemoveEmptyEntries);
    }

    private static int Prefix(string a, string b)
    {
        var length = 0;

        while (length < a.Length && length < b.Length && a[length] == b[length])
        {
            length++;
        }

        return length;
    }
}
