namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeExpectedFormationsDto
{
    public BridgeFormationPhasesDto? FormationsUsed { get; set; }
    public BridgeFormationPhasesDto? FormationsFaced { get; set; }
}
