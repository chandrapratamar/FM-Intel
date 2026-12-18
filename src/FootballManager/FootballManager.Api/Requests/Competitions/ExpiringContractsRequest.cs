namespace FootballManager.Api.Requests.Competitions;

public class ExpiringContractsRequest
{
    /// <summary>The competition's name (in the game's language) or FM id, as get_competitions lists it; the user's league when left out.</summary>
    public string? Competition { get; set; }

    /// <summary>Contracts ending within this many months of the game's date: 1 to 24.</summary>
    public int WithinMonths { get; set; } = 6;
}
