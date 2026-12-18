namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>One of the finance screen's projections (balance, profit or loss, ...) at the end of the next three seasons.</summary>
internal sealed class BridgeProjectionDto
{
    public BridgeProjectionPointDto? ProjectionEndOfSeasonOne { get; set; }
    public BridgeProjectionPointDto? ProjectionEndOfSeasonTwo { get; set; }
    public BridgeProjectionPointDto? ProjectionEndOfSeasonThree { get; set; }
}
