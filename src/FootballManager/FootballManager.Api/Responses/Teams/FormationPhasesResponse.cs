namespace FootballManager.Api.Responses.Teams;

/// <summary>In possession, chances are chances for; out of possession, chances against.</summary>
public class FormationPhasesResponse
{
    public List<FormationUsageResponse> InPossession { get; set; } = [];
    public List<FormationUsageResponse> OutOfPossession { get; set; } = [];
}
