namespace FootballManager.Infrastructure.Dtos.Teams;

internal sealed class BridgeAssistDataDto
{
    /// <summary>Assists per location, keyed "AssistLocation…".</summary>
    public Dictionary<string, double>? AssistLocations { get; set; }

    public List<BridgeLabelCountDto>? AssistTypeDataList { get; set; }
    public List<string>? SummaryStrings { get; set; }
}
