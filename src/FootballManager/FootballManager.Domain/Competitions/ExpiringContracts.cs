namespace FootballManager.Domain.Competitions;

/// <summary>The players of a competition's teams whose contracts end by a date, team by team.</summary>
public class ExpiringContracts
{
    public required CompetitionInfo Competition { get; set; }

    /// <summary>The game's date.</summary>
    public DateOnly Today { get; set; }

    /// <summary>The last end date kept: the game's date plus the months asked for.</summary>
    public DateOnly EndingBy { get; set; }

    /// <summary>The teams read, the user's own left out.</summary>
    public int TeamsRead { get; set; }

    public int PlayersRead { get; set; }

    /// <summary>Players whose contract has no end date (amateur and non-contract terms), counted but not listed.</summary>
    public int WithoutEndDate { get; set; }

    /// <summary>The teams with at least one such player, in the competition's order; each player soonest-ending first.</summary>
    public List<CompetitionSquad> Teams { get; set; } = [];
}
