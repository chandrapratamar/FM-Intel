using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MatchControlTools
{
    private const string Live = "/api/v1/matches/live";

    [McpServerTool(Name = "get_available_tactical_tweaks")]
    [Description("Read the live match's team Tactical Tweaks and whether each can be applied or removed. Individual options require a player-specific check. Labels and descriptions are in the game's language.")]
    public static Task<string> GetAvailableTweaks(IHttpClientFactory httpFactory, CancellationToken cancellationToken) =>
        ReadAsync(httpFactory, "/tweaks", cancellationToken);

    [McpServerTool(Name = "get_active_tactical_tweaks")]
    [Description("Read the active team and individual Tactical Tweaks in the live match, including any pending changes to active tweaks.")]
    public static Task<string> GetActiveTweaks(IHttpClientFactory httpFactory, CancellationToken cancellationToken) =>
        ReadAsync(httpFactory, "/tweaks?active=true", cancellationToken);

    [McpServerTool(Name = "apply_tactical_tweak")]
    [Description("Activate a team Tactical Tweak during a live match. A change can be queued until play resumes. Dry run by default.")]
    public static Task<string> ApplyTweak(IHttpClientFactory httpFactory, ModelContextProtocol.Server.McpServer server,
        WritePermission permission, [Description("The tweakId from get_available_tactical_tweaks.")] string tweakId,
        [Description("True sends the validated action after confirmation.")] bool apply = false, CancellationToken cancellationToken = default) =>
        ChangeAsync(httpFactory, server, permission, $"/tweaks/{Uri.EscapeDataString(tweakId)}?remove=false", "Activate a team Tactical Tweak", apply, cancellationToken);

    [McpServerTool(Name = "remove_tactical_tweak")]
    [Description("Deactivate a team Tactical Tweak during a live match. A change can be queued until play resumes. Dry run by default.")]
    public static Task<string> RemoveTweak(IHttpClientFactory httpFactory, ModelContextProtocol.Server.McpServer server,
        WritePermission permission, [Description("The tweakId from get_active_tactical_tweaks.")] string tweakId,
        [Description("True sends the validated action after confirmation.")] bool apply = false, CancellationToken cancellationToken = default) =>
        ChangeAsync(httpFactory, server, permission, $"/tweaks/{Uri.EscapeDataString(tweakId)}?remove=true", "Deactivate a team Tactical Tweak", apply, cancellationToken);

    [McpServerTool(Name = "get_available_shouts")]
    [Description("Read the live match's touchline shouts, individual targets and cooldown or queued status. Open the game's Individuals menu if FM has not loaded its individual shout options yet.")]
    public static Task<string> GetAvailableShouts(IHttpClientFactory httpFactory, CancellationToken cancellationToken) =>
        ReadAsync(httpFactory, "/shouts", cancellationToken);

    [McpServerTool(Name = "apply_shout")]
    [Description("Issue a team or individual touchline shout during a live match. Dry run by default. The game may queue a shout while paused.")]
    public static Task<string> ApplyShout(IHttpClientFactory httpFactory, ModelContextProtocol.Server.McpServer server,
        WritePermission permission, [Description("The shoutId from get_available_shouts.")] int shoutId,
        [Description("An eligible individual target's playerId. Omit for a team shout.")] int? playerId = null,
        [Description("True sends the validated action after confirmation.")] bool apply = false, CancellationToken cancellationToken = default) =>
        ChangeAsync(httpFactory, server, permission, $"/shouts/{shoutId}?{(playerId.HasValue ? $"playerId={playerId}" : "")}",
            playerId.HasValue ? $"Issue an individual shout to player {playerId}" : "Issue a team shout", apply, cancellationToken);

    [McpServerTool(Name = "make_substitution")]
    [Description("Exchange an on-pitch player for an unused substitute during a live match. Dry run by default. A confirmed exchange can remain queued until a stoppage.")]
    public static Task<string> MakeSubstitution(IHttpClientFactory httpFactory, ModelContextProtocol.Server.McpServer server,
        WritePermission permission, [Description("The on-pitch player's id from get_live_match.")] int playerOutId,
        [Description("The unused substitute's id from get_live_match.")] int playerInId,
        [Description("True sends the validated action after confirmation.")] bool apply = false, CancellationToken cancellationToken = default) =>
        ChangeAsync(httpFactory, server, permission, $"/substitutions?playerOutId={playerOutId}&playerInId={playerInId}",
            "Make this substitution", apply, cancellationToken);

    private static async Task<string> ReadAsync(IHttpClientFactory httpFactory, string path, CancellationToken cancellationToken)
    {
        using var response = await httpFactory.CreateClient("FootballManagerApi").GetAsync(Live + path, cancellationToken);
        return await response.ReadContentOrError();
    }

    private static async Task<string> ChangeAsync(IHttpClientFactory httpFactory, ModelContextProtocol.Server.McpServer server,
        WritePermission permission, string path, string description, bool apply, CancellationToken cancellationToken)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        using var plan = await http.PostAsync($"{Live}{path}&apply=false", null, cancellationToken);
        if (!apply || !plan.IsSuccessStatusCode)
        {
            return await plan.ReadContentOrError();
        }

        var result = await plan.Content.ReadFromJsonAsync<JsonObject>(cancellationToken);
        var matchKey = (string?)result?["matchKey"];
        if (string.IsNullOrEmpty(matchKey))
        {
            return JsonSerializer.Serialize(new { applied = false, refused = "The dry run did not identify the active match." });
        }

        var label = (string?)result?["label"];
        var refusal = await permission.RefusalAsync(new ElicitedConfirmation(server), $"Football Manager: {description} ({label})?", cancellationToken);
        if (refusal is not null)
        {
            return JsonSerializer.Serialize(new { applied = false, refused = refusal });
        }

        using var sent = await http.PostAsync($"{Live}{path}&apply=true&matchKey={Uri.EscapeDataString(matchKey)}", null, cancellationToken);
        return await sent.ReadContentOrError();
    }
}
