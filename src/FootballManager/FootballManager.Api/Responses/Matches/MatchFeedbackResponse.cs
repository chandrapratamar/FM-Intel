namespace FootballManager.Api.Responses.Matches;

public class MatchFeedbackResponse
{
    public int? Minute { get; set; }
    public required string Text { get; set; }

    /// <summary>The change suggested, when there is one.</summary>
    public string? Suggestion { get; set; }
}
