namespace McpServer;

/// <summary>
/// How far the agent may change the game. The user sets it in the server's configuration (MCPFM_WRITES), where the
/// agent can't change it. Only answer_message goes through it so far; the other tools that change the game rely on
/// their dry run.
/// </summary>
public enum WriteMode
{
    /// <summary>Every change waits for the user to say yes in their AI client. The default.</summary>
    Ask,

    /// <summary>Changes go through without asking: for an agent playing on its own.</summary>
    Auto,

    /// <summary>Nothing is changed: the agent only reads.</summary>
    Off
}
