using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Players;
using FootballManager.Domain.Tactics;

namespace FootballManager.Application.Services;

public interface ITacticsService
{
    Task<Result<TeamTactics>> GetTacticsAsync(CancellationToken cancellationToken = default);

    Task<Result<RoleFit>> GetRoleFitAsync(
        string position, bool inPossession, int top = TacticsService.DefaultPlayersPerRole, CancellationToken cancellationToken = default,
        bool includeKeyAttributes = true);

    Task<Result<SquadDepth>> GetSquadDepthAsync(
        int? slot = null, int top = TacticsService.DefaultDepthPlayers, CancellationToken cancellationToken = default);
}

public class TacticsService(ITacticsGameClient gameClient, ISquadGameClient squadClient) : ITacticsService
{
    public const int DefaultPlayersPerRole = 5;
    public const int DefaultDepthPlayers = 3;
    public const int MaxPlayersPerRole = 40;
    public const int MinSlot = 1;
    public const int MaxSlot = 3;

    private const string InactiveOutOfPossessionNote =
        "Out-of-possession positions and roles are only readable for the active tactic slot without switching tactics in the game.";

    private const string UnreadPositionsNote =
        " {0} of {1} positions couldn't be read from the game's labels ({2}): the game writes them in its display " +
        "language, and only English position codes are understood for now. They have no candidates for that reason, " +
        "not because nobody can play there.";

    private static readonly string[] BlockingStatusMarkers =
    [
        "Injur", "Susp", "Ban", "OnLoanTo", "Unavail", "Absent", "Holiday"
    ];

    private static readonly string[] NotableStatusMarkers =
    [
        "Injur", "Susp", "Ban", "OnLoanTo", "Unavail", "Absent", "Holiday", "Internat", "Rest"
    ];

    public async Task<Result<TeamTactics>> GetTacticsAsync(CancellationToken cancellationToken = default)
    {
        TeamTactics tactics;

        try
        {
            tactics = await gameClient.GetTacticsAsync(cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<TeamTactics>(new GameUnavailableError(exception.Message));
        }

        foreach (var assignment in tactics.Active.Lineup.SelectMany(p => new[] { p.InPossession, p.OutOfPossession }))
        {
            assignment.RoleOptions = BestFirst(assignment.RoleOptions, r => r.Rating).ToList();
        }

        return Result.Ok(tactics);
    }

    public async Task<Result<RoleFit>> GetRoleFitAsync(
        string position, bool inPossession, int top = DefaultPlayersPerRole, CancellationToken cancellationToken = default,
        bool includeKeyAttributes = true)
    {
        // Enum.TryParse also takes numbers, which aren't positions.
        if (!Enum.TryParse<PitchPosition>(position, ignoreCase: true, out var pitchPosition) || int.TryParse(position, out _))
        {
            return Result.Fail<RoleFit>(new ValidationError(
                nameof(position), [$"Unknown position '{position}'. Use one of {string.Join(", ", Enum.GetNames<PitchPosition>())}."]));
        }

        if (top is < 1 or > MaxPlayersPerRole)
        {
            return Result.Fail<RoleFit>(new ValidationError(nameof(top), [$"Must be between 1 and {MaxPlayersPerRole}."]));
        }

        RoleFit fit;

        try
        {
            fit = await gameClient.GetRoleFitAsync(pitchPosition, inPossession, cancellationToken, includeKeyAttributes);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<RoleFit>(new GameUnavailableError(exception.Message));
        }

        foreach (var role in fit.Roles)
        {
            role.Players = BestFirst(role.Players, p => p.Rating).Take(top).ToList();
        }

        return Result.Ok(fit);
    }

    public async Task<Result<SquadDepth>> GetSquadDepthAsync(
        int? slot = null, int top = DefaultDepthPlayers, CancellationToken cancellationToken = default)
    {
        if (slot is < MinSlot or > MaxSlot)
        {
            return Result.Fail<SquadDepth>(new ValidationError(nameof(slot), [$"Slot must be between {MinSlot} and {MaxSlot}."]));
        }

        if (top is < 1 or > MaxPlayersPerRole)
        {
            return Result.Fail<SquadDepth>(new ValidationError(nameof(top), [$"Must be between 1 and {MaxPlayersPerRole}."]));
        }

        TeamTactics tactics;

        try
        {
            tactics = await gameClient.GetTacticsAsync(cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SquadDepth>(new GameUnavailableError(exception.Message));
        }

        var selectedSlot = slot is { } slotNumber
            ? tactics.Slots.FirstOrDefault(s => s.Slot == slotNumber)
            : tactics.Slots.FirstOrDefault(s => s.IsActive) ?? tactics.Slots.FirstOrDefault();

        if (selectedSlot is null)
        {
            return slot is { } missing
                ? Result.Fail<SquadDepth>(new ValidationError(nameof(slot), [$"Tactic slot {missing} holds no tactic."]))
                : Result.Fail<SquadDepth>(new GameUnavailableError("No tactic slot is available in the game."));
        }

        Squad squad;

        try
        {
            squad = await squadClient.GetSquadAsync([], includeAbility: false, includeStats: false, includeContract: false, cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SquadDepth>(new GameUnavailableError(exception.Message));
        }

        var playersById = squad.Players
            .GroupBy(player => player.Id)
            .ToDictionary(group => group.Key, group => group.First());

        var starterSlotByPlayerId = tactics.Active.Lineup
            .Where(lineupSlot => lineupSlot.PlayerId is not null)
            .GroupBy(lineupSlot => lineupSlot.PlayerId!.Value)
            .ToDictionary(group => group.Key, group => group.First().Index);

        var useActiveLineup = selectedSlot.IsActive && tactics.Active.Lineup.Count > 0;
        var slotSpecs = useActiveLineup
            ? tactics.Active.Lineup.Select(lineupSlot => new SlotSpec(
                lineupSlot.Index,
                lineupSlot.PlayerId,
                lineupSlot.PlayerName,
                PhaseSpec.FromAssignment(lineupSlot.InPossession),
                PhaseSpec.FromAssignment(lineupSlot.OutOfPossession))).ToList()
            : selectedSlot.Lineup.Select(slotPosition => new SlotSpec(
                slotPosition.Index,
                slotPosition.PlayerId,
                slotPosition.PlayerName,
                PhaseSpec.FromSlotLabel(slotPosition.InPossession),
                null)).ToList();

        // An inactive slot's labels are in the game's language ("DCG (DCD)" in French): those that aren't English codes
        // can't be placed, and the note says so rather than leave them looking empty.
        List<string> unreadLabels = useActiveLineup
            ? []
            : selectedSlot.Lineup
                .Where(slotPosition => !string.IsNullOrWhiteSpace(slotPosition.InPossession)
                                       && PhaseSpec.FromSlotLabel(slotPosition.InPossession)?.Position is null)
                .Select(slotPosition => slotPosition.InPossession!.Trim())
                .ToList();

        var roleFits = new Dictionary<(PitchPosition Position, bool InPossession), RoleFit>();
        var requiredPairs = slotSpecs
            .SelectMany(spec => new[]
            {
                (Phase: spec.InPossession, InPossession: true),
                (Phase: spec.OutOfPossession, InPossession: false)
            })
            .Where(entry => entry.Phase?.Position is not null)
            .Select(entry => (entry.Phase!.Position!.Position, entry.InPossession))
            .Distinct()
            .ToList();

        try
        {
            foreach (var pair in requiredPairs)
            {
                roleFits[pair] = await gameClient.GetRoleFitAsync(pair.Position, pair.InPossession, cancellationToken);
            }
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<SquadDepth>(new GameUnavailableError(exception.Message));
        }

        var depth = new SquadDepth
        {
            Slot = selectedSlot.Slot,
            Name = selectedSlot.Name,
            IsActive = selectedSlot.IsActive,
            InPossessionFormation = useActiveLineup ? tactics.Active.InPossessionFormation : null,
            OutOfPossessionFormation = useActiveLineup ? tactics.Active.OutOfPossessionFormation : null,
            OutOfPossessionIncluded = useActiveLineup,
            Note = useActiveLineup
                ? null
                : InactiveOutOfPossessionNote + (unreadLabels.Count > 0
                    ? string.Format(UnreadPositionsNote, unreadLabels.Count, slotSpecs.Count, string.Join(", ", unreadLabels))
                    : string.Empty),
            Positions = slotSpecs.Select(spec => new LineupDepthSlot
            {
                Index = spec.Index,
                StarterId = spec.StarterId,
                StarterName = spec.StarterName,
                InPossession = BuildPhaseDepth(spec.InPossession, inPossession: true, top, roleFits, playersById, starterSlotByPlayerId),
                OutOfPossession = BuildPhaseDepth(spec.OutOfPossession, inPossession: false, top, roleFits, playersById, starterSlotByPlayerId)
            }).ToList()
        };

        return Result.Ok(depth);
    }

    private static PhaseDepth? BuildPhaseDepth(
        PhaseSpec? spec,
        bool inPossession,
        int top,
        IReadOnlyDictionary<(PitchPosition Position, bool InPossession), RoleFit> roleFits,
        IReadOnlyDictionary<int, Player> playersById,
        IReadOnlyDictionary<int, int> starterSlotByPlayerId)
    {
        if (spec is null)
        {
            return null;
        }

        RoleCandidates? matchedRole = null;

        if (spec.Position is { } tacticalPosition && roleFits.TryGetValue((tacticalPosition.Position, inPossession), out var fit))
        {
            matchedRole = MatchRole(fit.Roles, spec);
        }

        var candidates = matchedRole is null
            ? []
            : BestFirst(matchedRole.Players, player => player.Rating)
                .Take(top)
                .Select(player => BuildCandidate(player, playersById, starterSlotByPlayerId))
                .ToList();

        return new PhaseDepth
        {
            Position = spec.Position,
            RoleKey = matchedRole?.Key ?? spec.RoleKey,
            Role = matchedRole?.Role ?? spec.Role,
            RoleShortName = matchedRole?.ShortName ?? spec.RoleShortName,
            Candidates = candidates
        };
    }

    private static RoleCandidates? MatchRole(List<RoleCandidates> roles, PhaseSpec spec)
    {
        if (!string.IsNullOrWhiteSpace(spec.RoleKey))
        {
            var byKey = roles.FirstOrDefault(role => string.Equals(role.Key, spec.RoleKey, StringComparison.OrdinalIgnoreCase));

            if (byKey is not null)
            {
                return byKey;
            }
        }

        if (!string.IsNullOrWhiteSpace(spec.RoleShortName))
        {
            var byShortName = roles.FirstOrDefault(role => string.Equals(role.ShortName, spec.RoleShortName, StringComparison.OrdinalIgnoreCase));

            if (byShortName is not null)
            {
                return byShortName;
            }
        }

        if (!string.IsNullOrWhiteSpace(spec.Role))
        {
            return roles.FirstOrDefault(role => string.Equals(role.Role, spec.Role, StringComparison.OrdinalIgnoreCase));
        }

        return null;
    }

    private static DepthCandidate BuildCandidate(
        PlayerRoleRating rated,
        IReadOnlyDictionary<int, Player> playersById,
        IReadOnlyDictionary<int, int> starterSlotByPlayerId)
    {
        playersById.TryGetValue(rated.PlayerId, out var player);
        var isStarter = starterSlotByPlayerId.TryGetValue(rated.PlayerId, out var lineupIndex);
        var issues = new List<string>();
        var isInjured = player?.IsInjured ?? false;
        var hasBlockingStatus = false;

        if (player is not null)
        {
            foreach (var status in player.Statuses)
            {
                if (HasMarker(status.Key, BlockingStatusMarkers))
                {
                    hasBlockingStatus = true;
                }

                if (HasMarker(status.Key, NotableStatusMarkers))
                {
                    var text = FormatStatus(status);

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        issues.Add(text);
                    }
                }
            }

            if (isInjured && !player.Statuses.Any(status => HasMarker(status.Key, ["Injur"])))
            {
                issues.Add("Injured");
            }

            if (player.TrialUntil is not null)
            {
                issues.Add($"Trial until {player.TrialUntil}");
            }
        }

        return new DepthCandidate
        {
            PlayerId = rated.PlayerId,
            Name = rated.Name,
            Rating = rated.Rating,
            Condition = player?.Condition,
            MatchSharpness = player?.MatchSharpness,
            IsInjured = isInjured,
            IsAvailable = !isInjured && !hasBlockingStatus,
            IsStarter = isStarter,
            LineupIndex = isStarter ? lineupIndex : null,
            AvailabilityIssues = issues
        };
    }

    private static bool HasMarker(string? key, IReadOnlyList<string> markers)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        foreach (var marker in markers)
        {
            if (key.Contains(marker, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string? FormatStatus(PlayerStatus status)
    {
        if (!string.IsNullOrWhiteSpace(status.Label) && !string.IsNullOrWhiteSpace(status.Detail))
        {
            return $"{status.Label}: {status.Detail}";
        }

        return status.Label ?? status.Detail ?? status.Key;
    }

    private static IEnumerable<T> BestFirst<T>(IEnumerable<T> items, Func<T, Rating?> rating)
    {
        return items.OrderByDescending(i => rating(i)?.Max ?? -1).ThenByDescending(i => rating(i)?.Min ?? -1);
    }

    private sealed record SlotSpec(int Index, int? StarterId, string? StarterName, PhaseSpec? InPossession, PhaseSpec? OutOfPossession);

    private sealed record PhaseSpec(TacticalPosition? Position, string? RoleKey, string? Role, string? RoleShortName)
    {
        public static PhaseSpec FromAssignment(PositionAssignment assignment)
        {
            return new PhaseSpec(assignment.Position, assignment.RoleKey, assignment.Role, assignment.RoleShortName);
        }

        public static PhaseSpec? FromSlotLabel(string? label)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                return null;
            }

            var trimmed = label.Trim();
            var openParen = trimmed.IndexOf('(');
            var closeParen = trimmed.IndexOf(')', openParen + 1);
            var positionText = openParen > 0 ? trimmed[..openParen].Trim() : trimmed;
            var shortName = openParen >= 0 && closeParen > openParen
                ? trimmed[(openParen + 1)..closeParen].Trim()
                : null;

            TacticalPosition.TryParse(positionText, out var position);
            return new PhaseSpec(position, null, null, string.IsNullOrEmpty(shortName) ? null : shortName);
        }
    }
}
