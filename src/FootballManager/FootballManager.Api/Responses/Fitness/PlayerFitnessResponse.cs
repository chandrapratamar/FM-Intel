namespace FootballManager.Api.Responses.Fitness;

public class PlayerFitnessResponse
{
    public int? PlayerId { get; set; }
    public string? Name { get; set; }
    public int? Condition { get; set; }
    public string? ConditionLabel { get; set; }
    public int? Sharpness { get; set; }
    public string? SharpnessLabel { get; set; }
    public int? Fatigue { get; set; }
    public string? MatchLoad { get; set; }
    public int? InjuryRisk { get; set; }
    public string? InjuryRiskReason { get; set; }
    public string? InjuryRiskNote { get; set; }
    public PlayerInjuryResponse? Injury { get; set; }
}
