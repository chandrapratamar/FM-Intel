namespace FootballManager.Domain.Matches;

/// <summary>The user's match being played, from the user's side, as it stands.</summary>
public class LiveMatch
{
    /// <summary>"2030-10-12".</summary>
    public string? Date { get; set; }

    public string? Competition { get; set; }
    public Venue Venue { get; set; }
    public string Opponent { get; set; } = string.Empty;

    /// <summary>The game's key for the part of the match, e.g. "FirstHalf", "SecondHalf".</summary>
    public string? Period { get; set; }

    /// <summary>The match clock as the match screen shows it, e.g. "49:25".</summary>
    public string? Clock { get; set; }

    public int? GoalsFor { get; set; }
    public int? GoalsAgainst { get; set; }
    public TeamMatchStats? TeamStats { get; set; }
    public TeamMatchStats? OpponentStats { get; set; }

    /// <summary>Both sides' goals so far, own goals and penalties included.</summary>
    public List<MatchGoal> Goals { get; set; } = [];

    /// <summary>A penalty shoot-out's kicks so far, once there is one.</summary>
    public PenaltyShootout? PenaltyShootout { get; set; }

    /// <summary>Both sides' yellow cards so far.</summary>
    public List<MatchBooking> Bookings { get; set; } = [];

    /// <summary>The user's players who have played, in lineup order, those on the pitch with their slot.</summary>
    public List<LiveMatchPlayer> Players { get; set; } = [];

    /// <summary>The user's substitutes who haven't come on.</summary>
    public List<LiveMatchSubstitute> Bench { get; set; } = [];

    /// <summary>The game's summary of who has been on top, in its display language.</summary>
    public string? Momentum { get; set; }

    /// <summary>The staff's latest touchline feedback, oldest first: the match screen keeps only the last few.</summary>
    public List<MatchFeedback> Feedback { get; set; } = [];
}
