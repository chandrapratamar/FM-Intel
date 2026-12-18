namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeDataPointDto
{
    public string? StatNameLabel { get; set; }
    public string? StatNameLabelShort { get; set; }
    public bool? IsNegativeVariableType { get; set; }
    public double? SubjectStatValue { get; set; }
    public double? ComparisonStatValue { get; set; }
    public double? MinStatValue { get; set; }
    public double? MaxStatValue { get; set; }
}
