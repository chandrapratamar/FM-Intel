namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeBanDto
{
    public string? ActiveBanReason { get; set; }
    public int? ActiveBanMatchesRemaining { get; set; }
    public BridgeBanScopeDto? BanScope { get; set; }
}
