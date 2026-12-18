using Microsoft.Extensions.Configuration;

namespace McpServer;

// Decides whether a change may go to the game, by the mode the user set. Asking fails closed: a client that can't show
// the question gets nothing written.
public sealed class WritePermission(WriteMode mode)
{
    /// <summary>The configuration key (an environment variable in the client's MCP configuration): ask, auto or off.</summary>
    public const string Setting = "MCPFM_WRITES";

    public WriteMode Mode => mode;

    /// <summary>The mode set in the configuration; anything else asks.</summary>
    public static WritePermission From(IConfiguration configuration)
    {
        return new WritePermission(
            Enum.TryParse<WriteMode>(configuration[Setting], ignoreCase: true, out var set) && Enum.IsDefined(set)
                ? set
                : WriteMode.Ask);
    }

    /// <summary>Null when the change may go ahead; else why it didn't, to tell the user.</summary>
    public async Task<string?> RefusalAsync(IUserConfirmation user, string question, CancellationToken cancellationToken)
    {
        switch (mode)
        {
            case WriteMode.Auto:
                return null;
            case WriteMode.Off:
                return $"Nothing was sent: changes to the game are off ({Setting}=off in the MCP server's configuration).";
        }

        if (!user.CanAsk)
        {
            return "Nothing was sent: changes wait for the user's yes, and this AI client can't ask them (it doesn't " +
                   $"support MCP elicitation). The user can let changes through by setting {Setting}=auto in the MCP " +
                   "server's configuration.";
        }

        return await user.ConfirmAsync(question, cancellationToken)
            ? null
            : "Nothing was sent: the user said no.";
    }
}
