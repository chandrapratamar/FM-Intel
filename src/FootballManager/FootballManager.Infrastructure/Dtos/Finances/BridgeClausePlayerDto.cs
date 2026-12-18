using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>A row of the transfer clauses screen: a player the club bought or sold, and the clauses of that transfer.</summary>
internal sealed class BridgeClausePlayerDto
{
    [JsonPropertyName(FinanceConstants.ClausePlayerId)]
    public int? Id { get; set; }

    [JsonPropertyName(FinanceConstants.ClausePlayerName)]
    public string? Name { get; set; }

    [JsonPropertyName(FinanceConstants.PlayerClauses)]
    public List<BridgeTransferClauseDto>? Clauses { get; set; }
}
