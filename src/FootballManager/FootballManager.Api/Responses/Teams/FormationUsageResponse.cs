namespace FootballManager.Api.Responses.Teams;

public class FormationUsageResponse
{
    public string Formation { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public double MinutesPercentage { get; set; }
    public int Starts { get; set; }
    public int Chances { get; set; }
    public int? MinutesPerChance { get; set; }
}
