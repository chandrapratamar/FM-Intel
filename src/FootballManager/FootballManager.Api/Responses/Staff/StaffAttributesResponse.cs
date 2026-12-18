namespace FootballManager.Api.Responses.Staff;

/// <summary>Visible staff attributes (1-20), grouped by coaching, mental, recruitment and medical.</summary>
public class StaffAttributesResponse
{
    public int? Attacking { get; set; }
    public int? Defending { get; set; }
    public int? Tactical { get; set; }
    public int? Technical { get; set; }
    public int? Fitness { get; set; }
    public int? Goalkeeping { get; set; }
    public int? SetPieces { get; set; }
    public int? WorkingWithYoungsters { get; set; }

    public int? Adaptability { get; set; }
    public int? Determination { get; set; }
    public int? Motivating { get; set; }
    public int? PeopleManagement { get; set; }
    public int? TacticalKnowledge { get; set; }

    public int? JudgingPlayerAbility { get; set; }
    public int? JudgingPlayerPotential { get; set; }
    public int? JudgingStaffAbility { get; set; }
    public int? Negotiating { get; set; }
    public int? AnalysingData { get; set; }

    public int? Physiotherapy { get; set; }
    public int? SportsScience { get; set; }
}
