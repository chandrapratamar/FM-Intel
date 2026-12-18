namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A projection at the end of one season.</summary>
internal sealed class BridgeProjectionPointDto
{
    /// <summary>In pounds.</summary>
    public long? PropertyValue { get; set; }

    /// <summary>The season, e.g. "2030/31".</summary>
    public string? ThisSeason { get; set; }
}
