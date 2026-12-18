namespace FootballManager.Api.Responses.Teams;

public class FormationAnalysisResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;

    /// <summary>The team's own shapes.</summary>
    public FormationPhasesResponse Used { get; set; } = new();

    /// <summary>Its opponents' shapes.</summary>
    public FormationPhasesResponse Faced { get; set; } = new();
}
