namespace FootballManager.Api.Responses.Competitions;

public class ExpiringContractsResponse
{
    public required CompetitionResponse Competition { get; set; }

    /// <summary>The game's date.</summary>
    public DateOnly Today { get; set; }

    /// <summary>The last contract end date kept.</summary>
    public DateOnly EndingBy { get; set; }

    /// <summary>The teams read, the user's own left out.</summary>
    public int TeamsRead { get; set; }

    public int PlayersRead { get; set; }

    /// <summary>Players whose contract has no end date (amateur and non-contract terms): counted, not listed.</summary>
    public int WithoutEndDate { get; set; }

    /// <summary>The players listed, all teams together.</summary>
    public int Count { get; set; }

    /// <summary>The teams with at least one such player, in the competition's order.</summary>
    public List<CompetitionSquadResponse> Teams { get; set; } = [];
}
