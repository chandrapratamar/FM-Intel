using FootballManager.Domain.Scouting;

namespace FootballManager.Api.Requests.Scouting;

public class ShortlistPlayersRequest
{
    /// <summary>The players' FM ids, as the scouting lists, the searches or the competitions' screens give them.</summary>
    public List<int> PlayerIds { get; set; } = [];

    /// <summary>The shortlist to add them to, by its name as get_scouting lists it; needed once there are several.</summary>
    public string? Shortlist { get; set; }

    public ShortlistDuration Duration { get; set; } = ShortlistDuration.Indefinitely;

    /// <summary>Needed to apply: how many players the dry run listed, as the user agreed to it.</summary>
    public int? ExpectedPlayers { get; set; }
}
