namespace FootballManager.Domain.Players;

/// <summary>A player's foot preference as FM27 encodes it (0-4; 5 means unknown/masked by scouting).</summary>
public enum PreferredFoot
{
    LeftOnly = 0,
    Left = 1,
    RightOnly = 2,
    Right = 3,
    Either = 4
}
