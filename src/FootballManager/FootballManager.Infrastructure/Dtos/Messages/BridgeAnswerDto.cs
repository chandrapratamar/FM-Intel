using FootballManager.Infrastructure.Dtos.Scouting;

namespace FootballManager.Infrastructure.Dtos.Messages;

/// <summary>One of the buttons a message shows to answer it (a row of its conversation's actions).</summary>
internal sealed class BridgeAnswerDto
{
    public string? ActionTitle { get; set; }
    public string? ActionSubTitle { get; set; }
    public string? ActionDescription { get; set; }

    /// <summary>The native event a click raises (FM.GamePlugin.InteropEventIDs), 0 for none.</summary>
    public long? Event { get; set; }

    /// <summary>A click opens one of the game's screens.</summary>
    public bool? IsOpenPanelAction { get; set; }

    /// <summary>A click runs one of the message's own actions (a contract offer, a list of players to look at).</summary>
    public bool? IsNewsActionButton { get; set; }

    /// <summary>A row that only titles the ones below it.</summary>
    public bool? IsHeader { get; set; }

    public bool? IsDisabled { get; set; }
    public bool? Recommended { get; set; }
    public BridgeConfirmationDto? ConfirmationDialogData { get; set; }
}
