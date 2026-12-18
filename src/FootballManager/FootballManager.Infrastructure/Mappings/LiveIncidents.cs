using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Matches;
using Mapster;

namespace FootballManager.Infrastructure.Mappings;

// The incidents of the match being played, as the user's side reads them: its goals (penalties and own goals among
// them) and bookings. The live match numbers its incidents otherwise than a played fixture (LiveMatchConstants), so
// these don't go through MatchIncidents. Each converts through its Mapster config, told whether the user's team is at
// home. The Mapster configs are the application's (the global ones) unless others are given.
internal static class LiveIncidents
{
    public static List<MatchGoal> Goals(IEnumerable<BridgeLiveIncidentDto> incidents, bool isHome, TypeAdapterConfig? config = null)
    {
        return Adapt<MatchGoal>(incidents.Where(incident => KindOf(incident) is not null), isHome, config);
    }

    public static List<MatchBooking> Bookings(IEnumerable<BridgeLiveIncidentDto> incidents, bool isHome, TypeAdapterConfig? config = null)
    {
        return Adapt<MatchBooking>(incidents.Where(incident => incident.IncidentType == LiveMatchConstants.BookingIncident), isHome, config);
    }

    public static PenaltyShootout? Shootout(IEnumerable<BridgeLiveIncidentDto> incidents, bool isHome, TypeAdapterConfig? config = null)
    {
        var kicks = Adapt<PenaltyKick>(
            incidents.Where(incident => incident.IncidentType is LiveMatchConstants.ShootoutScoredIncident or LiveMatchConstants.ShootoutMissedIncident),
            isHome,
            config);

        if (kicks.Count == 0)
        {
            return null;
        }

        return new PenaltyShootout
        {
            Scored = kicks.Count(kick => kick.IsOurs && kick.Scored),
            Conceded = kicks.Count(kick => !kick.IsOurs && kick.Scored),
            Kicks = kicks
        };
    }

    /// <summary>The kind of goal an incident is, or null when it isn't one.</summary>
    public static GoalKind? KindOf(BridgeLiveIncidentDto incident)
    {
        return incident.IncidentType switch
        {
            LiveMatchConstants.GoalIncident => GoalKind.Goal,
            LiveMatchConstants.PenaltyGoalIncident => GoalKind.Penalty,
            LiveMatchConstants.OwnGoalIncident => GoalKind.OwnGoal,
            _ => null
        };
    }

    private static List<T> Adapt<T>(IEnumerable<BridgeLiveIncidentDto> incidents, bool isHome, TypeAdapterConfig? config)
    {
        return incidents.ToList()
            .BuildAdapter(config ?? TypeAdapterConfig.GlobalSettings)
            .AddParameters(MappingConfig.IsHomeParameter, isHome)
            .AdaptToType<List<T>>();
    }
}
