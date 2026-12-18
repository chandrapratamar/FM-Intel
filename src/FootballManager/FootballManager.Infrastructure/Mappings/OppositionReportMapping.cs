using System.Text.RegularExpressions;
using FootballManager.Domain.Teams;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Teams;

namespace FootballManager.Infrastructure.Mappings;

// The opposition report's points and bans as the domain's.
internal static partial class OppositionReportMapping
{
    public static List<ReportNote> Notes(List<BridgeProConDto>? points)
    {
        return (points ?? [])
            .Select(point => new ReportNote { Topic = Clean(point.ProConsShortString), Detail = Clean(point.ProConsLongString) })
            .Where(note => note.Detail.Length > 0)
            .ToList();
    }

    public static BannedPlayer Ban(BridgeBanDto ban, BridgeReportPlayerDto? player)
    {
        return new BannedPlayer
        {
            PlayerId = player?.Id,
            Name = player?.Name,
            Reason = ban.ActiveBanReason,
            MatchesRemaining = ban.ActiveBanMatchesRemaining,
            Scope = ban.BanScope?.BanScopeString
        };
    }

    public static InjuredPlayer Injured(BridgeInjuredPlayerDto player)
    {
        return new InjuredPlayer
        {
            PlayerId = player.Id,
            Name = player.Name,
            Positions = player.Positions,
            Injury = player.Injury,
            Return = player.Return,
            ReturnDays = player.ReturnDays
        };
    }

    // The game leaves a double space where it drops a word.
    private static string Clean(string? text)
    {
        return Spaces().Replace(text ?? string.Empty, " ").Trim();
    }

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex Spaces();
}
