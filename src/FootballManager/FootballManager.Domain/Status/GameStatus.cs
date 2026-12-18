namespace FootballManager.Domain.Status;

/// <summary>What state the game is in, so a client knows whether other tools can answer.</summary>
public class GameStatus
{
    /// <summary>The MCPFM plugin answers: the game is running with it.</summary>
    public bool IsGameRunning { get; set; }

    /// <summary>A save is open (the user manages a club).</summary>
    public bool IsSaveLoaded { get; set; }

    public string? Club { get; set; }
    public int? ClubId { get; set; }

    /// <summary>The in-game date, e.g. "2026-11-26".</summary>
    public string? GameDate { get; set; }

    /// <summary>The game is processing (continuing to the next day); reads may wait or fail until it stops.</summary>
    public bool? IsProcessing { get; set; }
}
