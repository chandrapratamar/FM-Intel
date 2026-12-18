namespace FootballManager.Api.Responses.Teams;

public class GoalPatternResponse
{
    public Dictionary<string, int> ByMinute { get; set; } = [];
    public Dictionary<string, int> ByShotLocation { get; set; } = [];
    public Dictionary<string, int> ByShotType { get; set; } = [];
    public Dictionary<string, int> ByScorerPosition { get; set; } = [];
    public Dictionary<string, int> AssistsByLocation { get; set; } = [];
    public Dictionary<string, int> AssistsByType { get; set; } = [];
    public List<string> Notes { get; set; } = [];
}
