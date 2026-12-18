namespace FootballManager.Api.Responses.Teams;

public class DataHubStatResponse
{
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public double? Value { get; set; }
    public double? Average { get; set; }
    public double? Min { get; set; }
    public double? Max { get; set; }
    public bool LowerIsBetter { get; set; }
}
