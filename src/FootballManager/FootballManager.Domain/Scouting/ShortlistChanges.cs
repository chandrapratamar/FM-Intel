namespace FootballManager.Domain.Scouting;

/// <summary>Players added to a shortlist through their menus in the game, or planned by a dry run.</summary>
public class ShortlistChanges
{
    /// <summary>False for a dry run, which only checks.</summary>
    public bool Applied { get; set; }

    /// <summary>The players added (or who would be), each with the menu entry picked for him.</summary>
    public List<PlayerScoutingChange> Players { get; set; } = [];

    /// <summary>Players left out: on the shortlist already, or the game doesn't offer to add them now.</summary>
    public List<SkippedPlayer> Skipped { get; set; } = [];

    /// <summary>Ids found in none of the lists the tools can reach a player through.</summary>
    public List<int> NotFound { get; set; } = [];

    /// <summary>What stopped the run before the end, when something did.</summary>
    public List<string> Notes { get; set; } = [];
}
