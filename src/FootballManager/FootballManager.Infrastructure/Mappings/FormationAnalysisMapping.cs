using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Dtos.Teams;

namespace FootballManager.Infrastructure.Mappings;

// The game's formation analysis rows as the domain's, most used shape first.
internal static class FormationAnalysisMapping
{
    public static FormationPhases Phases(BridgeFormationPhasesDto? phases)
    {
        return new FormationPhases
        {
            InPossession = Usages(phases?.InPossessionFormations),
            OutOfPossession = Usages(phases?.OutPossessionFormations)
        };
    }

    public static FormationUsage Usage(BridgeFormationRowDto row)
    {
        return new FormationUsage
        {
            Formation = row.FormationType ?? string.Empty,
            Minutes = row.FormationUsedMinutes ?? 0,
            MinutesPercentage = Math.Round(row.FormationUsedPercentage ?? 0, 1),
            Starts = row.FormationStarted ?? 0,
            Chances = row.ChancesCreated ?? 0,
            MinutesPerChance = row.ChancesCreated > 0 ? row.FormationChancesFrequency : null
        };
    }

    private static List<FormationUsage> Usages(List<BridgeFormationRowDto>? rows)
    {
        return (rows ?? []).Select(Usage).OrderByDescending(usage => usage.Minutes).ToList();
    }
}
