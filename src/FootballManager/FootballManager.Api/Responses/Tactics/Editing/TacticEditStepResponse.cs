namespace FootballManager.Api.Responses.Tactics.Editing;

public class TacticEditStepResponse
{
    public required string Action { get; set; }
    public string? Subject { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }

    /// <summary>
    /// Planned (dry run), Done, Failed, Skipped after an earlier failure, or Unchanged when the tactic already holds it.
    /// </summary>
    public required string Status { get; set; }

    public string? Detail { get; set; }
}
