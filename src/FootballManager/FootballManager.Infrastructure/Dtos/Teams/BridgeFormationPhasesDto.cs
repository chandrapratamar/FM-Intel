namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeFormationPhasesDto
{
    public List<BridgeFormationRowDto>? InPossessionFormations { get; set; }
    public List<BridgeFormationRowDto>? OutPossessionFormations { get; set; }
}
