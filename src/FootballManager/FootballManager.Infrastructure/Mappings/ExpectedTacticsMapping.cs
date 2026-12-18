using System.Globalization;
using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Dtos.Teams;

namespace FootballManager.Infrastructure.Mappings;

// The tactics tab's instruction ids as the game's keys, and the manager profile.
internal static class ExpectedTacticsMapping
{
    /// <summary>The keys of the ids the game named; an id it couldn't name is left out.</summary>
    public static List<string> Instructions(IEnumerable<long>? ids, IReadOnlyDictionary<string, string?> names)
    {
        return (ids ?? [])
            .Select(id => names.GetValueOrDefault(id.ToString(CultureInfo.InvariantCulture)))
            .OfType<string>()
            .ToList();
    }

    public static ManagerProfile? Manager(BridgeManagerDto manager)
    {
        if (manager.Name is null)
        {
            return null;
        }

        return new ManagerProfile
        {
            PersonId = manager.Id,
            Name = manager.Name,
            Age = manager.Age,
            CoachingStyle = manager.CoachingStyle,
            LikelyStyle = manager.LikelyStyle,
            PreferredFormation = manager.PreferredFormation,
            SecondaryFormation = manager.SecondaryFormation,
            PreferredOutOfPossessionFormation = manager.PreferredOutOfPossessionFormation,
            SecondaryOutOfPossessionFormation = manager.SecondaryOutOfPossessionFormation,
            PreferredAttackingFormation = manager.PreferredAttackingFormation,
            PreferredDefensiveFormation = manager.PreferredDefensiveFormation,
            PreferredMentality = manager.PreferredMentality,
            Personality = manager.Personality,
            TendsTo = Tendencies(manager.TendsTo),
            TendsNotTo = Tendencies(manager.TendsNotTo)
        };
    }

    private static List<string> Tendencies(IEnumerable<BridgeTendencyDto>? tendencies)
    {
        return (tendencies ?? [])
            .Select(tendency => tendency.DisplayString)
            .OfType<string>()
            .Where(text => text.Length > 0)
            .ToList();
    }
}
