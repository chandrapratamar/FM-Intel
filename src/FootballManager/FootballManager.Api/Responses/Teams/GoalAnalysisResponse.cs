namespace FootballManager.Api.Responses.Teams;

public class GoalAnalysisResponse
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public GoalPatternResponse Scoring { get; set; } = new();
    public GoalPatternResponse Conceding { get; set; } = new();
    public List<SetPieceNoteResponse> SetPieces { get; set; } = [];
}
