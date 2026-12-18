using FootballManager.Application.Interfaces;
using FootballManager.Domain.Matches;
using FootballManager.Infrastructure.Dtos.Matches;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

internal sealed class MatchControlsBridgeClient(GameBridge bridge) : IMatchControlsGameClient
{
    public async Task<IReadOnlyList<MatchTweak>?> GetTweaksAsync(bool active, CancellationToken cancellationToken)
    {
        var result = await bridge.GetJsonAsync<BridgeMatchTweaksDto>(active ? "/match-tweaks?active=true" : "/match-tweaks", cancellationToken, rejectionThrows: true);
        return result.MatchActive ? result.Tweaks.Adapt<List<MatchTweak>>() : null;
    }

    public async Task<MatchShoutOptions?> GetShoutsAsync(CancellationToken cancellationToken)
    {
        var result = await bridge.GetJsonAsync<BridgeMatchShoutOptionsDto>("/match-shouts", cancellationToken, rejectionThrows: true);
        return result.MatchActive ? result.Adapt<MatchShoutOptions>() : null;
    }

    public Task<MatchAction> ChangeTweakAsync(string tweakId, bool remove, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        var path = $"/match-tweak?id={Uri.EscapeDataString(tweakId)}&remove={(remove ? "true" : "false")}";
        return SendAsync(path, apply, matchKey, cancellationToken);
    }

    public Task<MatchAction> ApplyShoutAsync(int shoutId, int? playerId, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        var path = playerId.HasValue ? $"/match-shout?id={shoutId}&playerId={playerId}" : $"/match-shout?id={shoutId}";
        return SendAsync(path, apply, matchKey, cancellationToken);
    }

    public Task<MatchAction> SubstituteAsync(int playerOutId, int playerInId, bool apply, string? matchKey, CancellationToken cancellationToken) =>
        SendAsync($"/match-substitution?playerOutId={playerOutId}&playerInId={playerInId}", apply, matchKey, cancellationToken);

    private async Task<MatchAction> SendAsync(string path, bool apply, string? matchKey, CancellationToken cancellationToken)
    {
        var result = apply
            ? await bridge.WriteAsync<BridgeMatchActionDto>($"{path}&dryRun=false&confirm=true&matchKey={Uri.EscapeDataString(matchKey ?? "")}", cancellationToken)
            : await bridge.GetJsonAsync<BridgeMatchActionDto>($"{path}&dryRun=true", cancellationToken, rejectionThrows: true);
        return result.Adapt<MatchAction>();
    }
}
