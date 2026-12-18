using FootballManager.Api.Responses.Staff;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Staff;
using FootballManager.Infrastructure.Dtos.Tactics;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Tests;

public class StaffMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public StaffMappingTests()
    {
        new Infrastructure.Mappings.MappingConfig().Register(_config);
        new Api.Mappings.MappingConfig().Register(_config);
    }

    [Fact]
    public void Maps_staff_member_contract_and_omits_zero_attributes()
    {
        var dto = new BridgeStaffMemberDto
        {
            Id = 2005119,
            Name = "Steve Parkin",
            Age = 62,
            Nationality = "England",
            Job = "Assistant Manager",
            ContextJob = new BridgeStaffJobDto { JobType = 104, JobString = "Coach" },
            Team = "Senior Squad",
            CoachingBadges = new BridgeCoachingBadgesDto { CoachingQualificationBadgeString = "Continental Pro Licence" },
            CoachingStyle = "Defending",
            BestCoachingCategory = "Defending - Tactical",
            Wage = new BridgeOptionDto { PropertyValue = 8400, DisplayValue = "$11.25K p/w" },
            StartDate = "2028-06-03",
            EndDate = "2032-06-30",
            HasEndDate = true,
            ContractStatus = new BridgeSortedValueDto { DisplayValue = "Full-Time Contract" },
            Defending = 13,
            Motivating = 16,
            Physiotherapy = 0
        };

        var member = dto.BuildAdapter(_config).AdaptToType<StaffMember>();
        member.Department = StaffDepartment.Coaching;

        var response = member.BuildAdapter(_config).AdaptToType<StaffMemberResponse>();

        Assert.Equal("Steve Parkin", response.Name);
        Assert.Equal("Assistant Manager", response.Job);
        Assert.Equal("Continental Pro Licence", response.CoachingBadge);
        Assert.Equal(8400L, response.Contract!.WeeklyWage);
        Assert.Equal("$11.25K p/w", response.Contract.Wage);
        Assert.Equal("2028-06-03", response.Contract.StartDate);
        Assert.Equal("2032-06-30", response.Contract.EndDate);
        Assert.Equal("Full-Time Contract", response.Contract.Type);
        Assert.Equal(13, response.Attributes.Defending);
        Assert.Equal(16, response.Attributes.Motivating);
        Assert.Null(response.Attributes.Physiotherapy);
        Assert.Null(response.CoachingAssignments);
    }

    [Fact]
    public void Rolling_contract_without_end_date_omits_end_date()
    {
        var dto = new BridgeStaffMemberDto
        {
            Id = 10,
            Name = "Scout",
            HasEndDate = false,
            EndDate = "1900-01-01",
            Wage = new BridgeOptionDto { PropertyValue = 500, DisplayValue = "500 £ p/w" }
        };

        var member = dto.BuildAdapter(_config).AdaptToType<StaffMember>();

        Assert.NotNull(member.Contract);
        Assert.Null(member.Contract!.EndDate);
    }

    [Fact]
    public void Subgroups_classify_departments_by_job_type_and_summarize_vacancies()
    {
        var subgroups = new BridgeStaffSubGroupsDto
        {
            CoachingCount = 29,
            CoachingMax = 32,
            CoachingVacancies = "3 vacancies",
            CoachingFeedback = "Board is happy",
            CoachingJobs = [new BridgeStaffSubGroupJobDto { JobType = 104, JobString = "Coach" }],
            RecruitmentCount = 7,
            RecruitmentMax = 40,
            RecruitmentJobs = [new BridgeStaffSubGroupJobDto { JobType = 14, JobString = "Scout" }],
            MedicalCount = 8,
            MedicalMax = 14,
            MedicalJobs = [new BridgeStaffSubGroupJobDto { JobType = 12, JobString = "Physio" }]
        };

        var map = StaffRows.DepartmentByJobType(subgroups);
        var summaries = StaffRows.Departments(subgroups);

        Assert.Equal(StaffDepartment.Coaching, map[104]);
        Assert.Equal(StaffDepartment.Coaching, map[20]);
        Assert.Equal(StaffDepartment.Coaching, map[26]);
        Assert.Equal(StaffDepartment.Coaching, map[34]);
        Assert.Equal(StaffDepartment.Coaching, map[2]);
        Assert.Equal(StaffDepartment.Recruitment, map[14]);
        Assert.Equal(StaffDepartment.Medical, map[12]);
        Assert.Equal(3, summaries.Count);
        Assert.Equal("3 vacancies", summaries[0].Vacancies);
    }

    [Fact]
    public void Coaching_categories_keep_assigned_coaches_sorted_with_lead_ratings_and_workloads()
    {
        var summary = new BridgeCoachAssignmentsDto
        {
            LeadCoachRating = new BridgeCategoryRatingsDto
            {
                AttackingTacticalCategory = new BridgeRatingDto { MinValue = 17, MaxValue = 17 },
                GoalkeepingCategory = new BridgeRatingDto { MinValue = 19, MaxValue = 19 }
            },
            CoachWorkload = new BridgeCategoryWorkloadsDto
            {
                AttackingTacticalCategory = 1,
                GoalkeepingCategory = 3
            }
        };

        List<BridgeCoachAssignmentRowDto> rows =
        [
            new()
            {
                CoachId = 1,
                CoachName = "Coach A",
                AttackingTacticalCategory = new BridgeCoachCategorySlotDto
                {
                    IsAssigned = true,
                    StarRange = new BridgeRatingDto { MinValue = 15, MaxValue = 15 }
                },
                GoalkeepingCategory = new BridgeCoachCategorySlotDto
                {
                    IsAssigned = false,
                    StarRange = new BridgeRatingDto { MinValue = 0, MaxValue = 0 }
                }
            },
            new()
            {
                CoachId = 2,
                CoachName = "Coach B",
                AttackingTacticalCategory = new BridgeCoachCategorySlotDto
                {
                    IsAssigned = true,
                    StarRange = new BridgeRatingDto { MinValue = 17, MaxValue = 17 }
                },
                GoalkeepingCategory = new BridgeCoachCategorySlotDto
                {
                    IsAssigned = true,
                    StarRange = new BridgeRatingDto { MinValue = 19, MaxValue = 19 }
                }
            }
        ];

        var categories = StaffRows.CoachingCategories(summary, rows);
        var byCoach = StaffRows.AssignmentsByStaffId(rows);

        Assert.Equal(9, categories.Count);

        var attTac = categories.Single(c => c.Category == "AttackingTactical");
        Assert.Equal("17", attTac.Rating!.Display);
        Assert.Equal(CoachingWorkload.Light, attTac.Workload);
        Assert.Equal(["Coach B", "Coach A"], attTac.Coaches.Select(c => c.Name));

        var gk = categories.Single(c => c.Category == "Goalkeeping");
        Assert.Equal(CoachingWorkload.Heavy, gk.Workload);
        Assert.Single(gk.Coaches);

        Assert.Single(byCoach[1]);
        Assert.Equal(2, byCoach[2].Count);
    }
}
