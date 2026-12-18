namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A player's current injury; IsActive is false when there is none.</summary>
internal sealed class BridgeInjuryDto
{
    public bool? IsActive { get; set; }
    public string? InjuryDescription { get; set; }
    public string? InjuryCauseString { get; set; }
    public string? InjuryReceivedTypeString { get; set; }
    public string? InjuryDate { get; set; }
    public int? InjuryReturnDays { get; set; }
    public string? InjuryDurationLong { get; set; }
    public string? InjuryReturnMinutesRecommendedForNextMatch { get; set; }
}
