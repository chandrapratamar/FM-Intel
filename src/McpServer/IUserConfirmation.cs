namespace McpServer;

/// <summary>Asks the user, not the agent, to say yes to a change.</summary>
public interface IUserConfirmation
{
    /// <summary>The user's AI client can show the question.</summary>
    bool CanAsk { get; }

    /// <summary>True only when the user said yes.</summary>
    Task<bool> ConfirmAsync(string question, CancellationToken cancellationToken);
}
