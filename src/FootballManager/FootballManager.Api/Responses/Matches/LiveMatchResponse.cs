using FootballManager.Domain.Matches;

namespace FootballManager.Api.Responses.Matches;

public class LiveMatchResponse
{
    public string? Date { get; set; }
    public string? Competition { get; set; }
    public Venue Venue { get; set; }
    public required string Opponent { get; set; }

    /// <summary>The game's key, e.g. "FirstHalf", "SecondHalf".</summary>
    public string? Period { get; set; }

    /// <summary>"49:25".</summary>
    public string? Clock { get; set; }

    public int? GoalsFor { get; set; }
    public int? GoalsAgainst { get; set; }
    public TeamMatchStatsResponse? TeamStats { get; set; }
    public TeamMatchStatsResponse? OpponentStats { get; set; }
    public List<MatchGoalResponse> Goals { get; set; } = [];
    public PenaltyShootoutResponse? PenaltyShootout { get; set; }

    /// <summary>Only sent when someone has been booked.</summary>
    public List<MatchBookingResponse>? Bookings { get; set; }

    public List<LiveMatchPlayerResponse> Players { get; set; } = [];

    /// <summary>The user's substitutes who haven't come on.</summary>
    public List<LiveMatchSubstituteResponse> Bench { get; set; } = [];

    public string? Momentum { get; set; }

    /// <summary>The staff's latest touchline feedback (the match screen keeps only the last few); only sent when there's some.</summary>
    public List<MatchFeedbackResponse>? Feedback { get; set; }
}
