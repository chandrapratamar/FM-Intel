namespace FootballManager.Infrastructure.Dtos.Matches;

/// <summary>One of the touchline feedback events of the match.</summary>
internal sealed class BridgeMatchFeedbackDto
{
    /// <summary>What the staff member says.</summary>
    public string? Text { get; set; }

    /// <summary>The change suggested, e.g. a player instruction to add; empty when there's none.</summary>
    public string? Description { get; set; }

    public int? AnalysisFeedbackMinute { get; set; }
}
