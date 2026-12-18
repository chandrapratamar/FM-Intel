namespace FootballManager.Api.Responses.Status;

public class GameStatusResponse
{
    public bool IsGameRunning { get; set; }
    public bool IsSaveLoaded { get; set; }
    public string? Club { get; set; }
    public int? ClubId { get; set; }
    public string? GameDate { get; set; }
    public bool? IsProcessing { get; set; }
}
