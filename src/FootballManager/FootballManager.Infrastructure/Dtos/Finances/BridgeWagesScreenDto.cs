namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The wages screen: the club's wages as the game writes them in the screens' currency, and per squad status.</summary>
internal sealed class BridgeWagesScreenDto
{
    /// <summary>E.g. "18 744 € p/m".</summary>
    public string? CurrentWageBudgetValueWithText { get; set; }

    /// <summary>E.g. "20 016 € par mois".</summary>
    public string? CurrentWageTotalValueWithText { get; set; }

    public string? CommittedWageTotalValueWithText { get; set; }

    /// <summary>E.g. "Not yet announced" until the board sets it.</summary>
    public string? NextSeasonWageBudgetValueWithText { get; set; }

    /// <summary>The wages' share of the budget, in percent.</summary>
    public double? WageBudgetPercentage { get; set; }

    /// <summary>Per squad status, then a row of them all.</summary>
    public List<BridgeSquadStatusWagesDto>? PlayerTypeWageData { get; set; }
}
