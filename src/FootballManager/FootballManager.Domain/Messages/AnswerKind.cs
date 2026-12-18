namespace FootballManager.Domain.Messages;

/// <summary>What picking one of a message's answers does in the game.</summary>
public enum AnswerKind
{
    /// <summary>Sends the answer to the game, as a click on it would.</summary>
    Reply,

    /// <summary>Opens one of the game's screens or flows (the squad registration, a contract offer): it answers nothing.</summary>
    OpensScreen,

    /// <summary>Raises something else in the game, which isn't sent from here.</summary>
    Other
}
