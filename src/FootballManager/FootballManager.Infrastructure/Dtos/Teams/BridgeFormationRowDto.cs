namespace FootballManager.Infrastructure.Dtos.Teams;

/// <summary>One shape in one phase. ChancesCreated is chances for in possession, chances against out of it.</summary>
internal sealed class BridgeFormationRowDto
{
    public string? FormationType { get; set; }
    public int? FormationUsedMinutes { get; set; }
    public double? FormationUsedPercentage { get; set; }
    public int? FormationStarted { get; set; }
    public int? ChancesCreated { get; set; }

    /// <summary>Minutes per chance; 0 when there was none.</summary>
    public int? FormationChancesFrequency { get; set; }
}
