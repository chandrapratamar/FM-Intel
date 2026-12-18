namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A promise the manager has made a player, as the player's interaction screen shows it.</summary>
internal sealed class BridgePromiseDto
{
    /// <summary>yyyy-MM-dd.</summary>
    public string? StartDate { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    public string? EndDate { get; set; }

    public string? InteractionPromiseTitle { get; set; }

    public string? InteractionPromiseDescription { get; set; }

    public int? InteractionPromiseDaysRemaining { get; set; }

    public string? InteractionPromiseStatusText { get; set; }
}
