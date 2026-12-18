using FootballManager.Domain.Staff;
using FootballManager.Domain.Tactics;
using FootballManager.Infrastructure.Dtos.Staff;
using FootballManager.Infrastructure.Dtos.Tactics;

namespace FootballManager.Infrastructure.Mappings;

// Staff subgroups, training coaching categories and coach assignments as the domain keeps them.
internal static class StaffRows
{
    private sealed record CategorySpec(
        string Name,
        Func<BridgeCategoryRatingsDto, BridgeRatingDto?> LeadRating,
        Func<BridgeCategoryWorkloadsDto, int?> Workload,
        Func<BridgeCoachAssignmentRowDto, BridgeCoachCategorySlotDto?> Slot);

    private static readonly CategorySpec[] Categories =
    [
        new("AttackingTactical", r => r.AttackingTacticalCategory, w => w.AttackingTacticalCategory, row => row.AttackingTacticalCategory),
        new("AttackingTechnical", r => r.AttackingTechnicalCategory, w => w.AttackingTechnicalCategory, row => row.AttackingTechnicalCategory),
        new("DefendingTactical", r => r.DefendingTacticalCategory, w => w.DefendingTacticalCategory, row => row.DefendingTacticalCategory),
        new("DefendingTechnical", r => r.DefendingTechnicalCategory, w => w.DefendingTechnicalCategory, row => row.DefendingTechnicalCategory),
        new("PossessionTactical", r => r.PossessionTacticalCategory, w => w.PossessionTacticalCategory, row => row.PossessionTacticalCategory),
        new("PossessionTechnical", r => r.PossessionTechnicalCategory, w => w.PossessionTechnicalCategory, row => row.PossessionTechnicalCategory),
        new("Goalkeeping", r => r.GoalkeepingCategory, w => w.GoalkeepingCategory, row => row.GoalkeepingCategory),
        new("Fitness", r => r.FitnessCategory, w => w.FitnessCategory, row => row.FitnessCategory),
        new("SetPieces", r => r.SetPiecesCategory, w => w.SetPiecesCategory, row => row.SetPiecesCategory)
    ];

    // FM groups individual coaching roles (Coach=2, AssistantManager=20, FitnessCoach=26, GoalkeepingCoach=34)
    // into one combined board quota row (JobType=104) in StaffCoachingSubGroup.StaffSubGroupJobsData.
    private const int CombinedCoachingJobType = 104;
    private static readonly int[] IndividualCoachingJobTypes = [2, 20, 26, 34];

    /// <summary>Maps each game JobType integer to its club staff department from the three subgroups.</summary>
    public static Dictionary<int, StaffDepartment> DepartmentByJobType(BridgeStaffSubGroupsDto subgroups)
    {
        var map = new Dictionary<int, StaffDepartment>();

        AddJobs(map, subgroups.CoachingJobs, StaffDepartment.Coaching);

        if (map.ContainsKey(CombinedCoachingJobType))
        {
            foreach (var jobType in IndividualCoachingJobTypes)
            {
                map.TryAdd(jobType, StaffDepartment.Coaching);
            }
        }

        AddJobs(map, subgroups.RecruitmentJobs, StaffDepartment.Recruitment);
        AddJobs(map, subgroups.MedicalJobs, StaffDepartment.Medical);

        return map;
    }

    public static List<StaffDepartmentSummary> Departments(BridgeStaffSubGroupsDto subgroups)
    {
        var list = new List<StaffDepartmentSummary>();

        AddDepartment(list, StaffDepartment.Coaching, subgroups.CoachingCount, subgroups.CoachingMax, subgroups.CoachingVacancies, subgroups.CoachingFeedback);
        AddDepartment(list, StaffDepartment.Recruitment, subgroups.RecruitmentCount, subgroups.RecruitmentMax, subgroups.RecruitmentVacancies, subgroups.RecruitmentFeedback);
        AddDepartment(list, StaffDepartment.Medical, subgroups.MedicalCount, subgroups.MedicalMax, subgroups.MedicalVacancies, subgroups.MedicalFeedback);

        return list;
    }

    public static List<CoachingCategory> CoachingCategories(
        BridgeCoachAssignmentsDto? summary, IEnumerable<BridgeCoachAssignmentRowDto> rows)
    {
        var assignmentRows = rows.ToList();

        return Categories.Select(spec =>
        {
            var coaches = assignmentRows
                .Select(row => (Row: row, Slot: spec.Slot(row)))
                .Where(entry => entry.Row.CoachId is not null && entry.Slot?.IsAssigned == true)
                .Select(entry => new CategoryCoach
                {
                    StaffId = entry.Row.CoachId!.Value,
                    Name = entry.Row.CoachName ?? string.Empty,
                    Rating = ToRating(entry.Slot!.StarRange)
                })
                .OrderByDescending(coach => coach.Rating?.Max ?? -1)
                .ThenBy(coach => coach.Name, StringComparer.Ordinal)
                .ToList();

            return new CoachingCategory
            {
                Category = spec.Name,
                Rating = summary?.LeadCoachRating is { } lead ? ToRating(spec.LeadRating(lead)) : null,
                Workload = summary?.CoachWorkload is { } workload ? ToWorkload(spec.Workload(workload)) : CoachingWorkload.None,
                Coaches = coaches
            };
        }).ToList();
    }

    public static Dictionary<int, List<StaffCategoryRating>> AssignmentsByStaffId(IEnumerable<BridgeCoachAssignmentRowDto> rows)
    {
        var result = new Dictionary<int, List<StaffCategoryRating>>();

        foreach (var row in rows)
        {
            if (row.CoachId is not { } coachId)
            {
                continue;
            }

            var assigned = Categories
                .Select(spec => (spec.Name, Slot: spec.Slot(row)))
                .Where(entry => entry.Slot?.IsAssigned == true)
                .Select(entry => new StaffCategoryRating
                {
                    Category = entry.Name,
                    Rating = ToRating(entry.Slot!.StarRange)
                })
                .ToList();

            result[coachId] = assigned;
        }

        return result;
    }

    private static void AddJobs(Dictionary<int, StaffDepartment> map, List<BridgeStaffSubGroupJobDto>? jobs, StaffDepartment department)
    {
        foreach (var job in jobs ?? [])
        {
            if (job.JobType is { } jobType)
            {
                map.TryAdd(jobType, department);
            }
        }
    }

    private static void AddDepartment(
        List<StaffDepartmentSummary> list,
        StaffDepartment department,
        int? count,
        int? maxAllowed,
        string? vacancies,
        string? feedback)
    {
        if (count is null && maxAllowed is null)
        {
            return;
        }

        list.Add(new StaffDepartmentSummary
        {
            Department = department,
            Count = count ?? 0,
            MaxAllowed = maxAllowed,
            Vacancies = string.IsNullOrWhiteSpace(vacancies) ? null : vacancies,
            BoardFeedback = string.IsNullOrWhiteSpace(feedback) ? null : feedback
        });
    }

    private static Rating? ToRating(BridgeRatingDto? dto)
    {
        return dto is { MinValue: >= 0, MaxValue: > 0 }
            ? new Rating(dto.MinValue.Value, dto.MaxValue.Value)
            : null;
    }

    private static CoachingWorkload ToWorkload(int? raw)
    {
        return raw switch
        {
            1 => CoachingWorkload.Light,
            2 => CoachingWorkload.Average,
            3 => CoachingWorkload.Heavy,
            4 => CoachingWorkload.VeryHeavy,
            _ => CoachingWorkload.None
        };
    }
}
