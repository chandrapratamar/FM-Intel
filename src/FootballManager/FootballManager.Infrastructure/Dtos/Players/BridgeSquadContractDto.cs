using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Scouting;

namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>
/// A squad player's contract in full, keyed by the game's property paths: what a contract read on its own gives
/// (<see cref="BridgePlayerContractDto"/>), plus its bonuses and clauses, the playing time it agrees, a loan, and the
/// manager's promises.
/// </summary>
internal sealed class BridgeSquadContractDto : BridgePlayerContractDto
{
    [JsonPropertyName(GameConstants.UniqueId)]
    public int? Id { get; set; }

    /// <summary>yyyy-MM-dd.</summary>
    [JsonPropertyName(ContractConstants.StartDate)]
    public string? StartDate { get; set; }

    [JsonPropertyName(ContractConstants.Bonuses)]
    public List<BridgeContractTermDto>? Bonuses { get; set; }

    [JsonPropertyName(ContractConstants.Clauses)]
    public List<BridgeContractTermDto>? Clauses { get; set; }

    [JsonPropertyName(ContractConstants.AgreedPlayingTime)]
    public BridgeSortedValueDto? AgreedPlayingTime { get; set; }

    /// <summary>"-" (sort value 0) when the contract agrees nothing for later.</summary>
    [JsonPropertyName(ContractConstants.FutureAgreedPlayingTime)]
    public BridgeSortedValueDto? FutureAgreedPlayingTime { get; set; }

    [JsonPropertyName(ContractConstants.ActualPlayingTime)]
    public BridgeSortedValueDto? ActualPlayingTime { get; set; }

    [JsonPropertyName(ContractConstants.ComparedWithAgreed)]
    public string? ComparedWithAgreed { get; set; }

    [JsonPropertyName(ContractConstants.LoanIsValid)]
    public bool? LoanIsValid { get; set; }

    [JsonPropertyName(ContractConstants.LoanStartDate)]
    public string? LoanStartDate { get; set; }

    [JsonPropertyName(ContractConstants.LoanEndDate)]
    public string? LoanEndDate { get; set; }

    [JsonPropertyName(ContractConstants.LoanWage)]
    public BridgeSortedValueDto? LoanWage { get; set; }

    [JsonPropertyName(ContractConstants.LoanWageContribution)]
    public string? LoanWageContribution { get; set; }

    [JsonPropertyName(ContractConstants.LoanMonthlyFee)]
    public BridgeSortedValueDto? LoanMonthlyFee { get; set; }

    [JsonPropertyName(ContractConstants.LoanUnusedMonthlyFee)]
    public BridgeSortedValueDto? LoanUnusedMonthlyFee { get; set; }

    [JsonPropertyName(ContractConstants.LoanTerms)]
    public List<BridgeContractTermDto>? LoanTerms { get; set; }

    [JsonPropertyName(ContractConstants.LoanOptions)]
    public List<BridgeContractTermDto>? LoanOptions { get; set; }

    [JsonPropertyName(ContractConstants.ContractClub)]
    public string? ContractClub { get; set; }

    [JsonPropertyName(ContractConstants.LoanClub)]
    public string? LoanClub { get; set; }

    [JsonPropertyName(ContractConstants.ContractClubId)]
    public int? ContractClubId { get; set; }

    [JsonPropertyName(ContractConstants.LoanClubId)]
    public int? LoanClubId { get; set; }

    [JsonPropertyName(ContractConstants.Promises)]
    public List<BridgePromiseDto>? Promises { get; set; }
}
