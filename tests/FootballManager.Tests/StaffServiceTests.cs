using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Staff;
using FootballManager.Domain.Tactics;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class StaffServiceTests
{
    private readonly IStaffGameClient _client = Substitute.For<IStaffGameClient>();
    private readonly StaffService _service;

    public StaffServiceTests()
    {
        _service = new StaffService(_client);
    }

    [Fact]
    public async Task Filters_by_department_case_insensitively_and_hides_coaching_categories_for_non_coaching()
    {
        _client.GetStaffAsync(false, Arg.Any<CancellationToken>()).Returns(SampleStaff());

        var result = await _service.GetStaffAsync(department: "medical");

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Departments);
        Assert.Equal(StaffDepartment.Medical, result.Value.Departments[0].Department);
        Assert.Empty(result.Value.CoachingCategories);
        Assert.Single(result.Value.Staff);
        Assert.Equal("Head Physio", result.Value.Staff[0].Name);
    }

    [Fact]
    public async Task Coaching_filter_keeps_coaching_categories()
    {
        _client.GetStaffAsync(true, Arg.Any<CancellationToken>()).Returns(SampleStaff());

        var result = await _service.GetStaffAsync(department: "Coaching", includeAllTeams: true);

        Assert.True(result.IsSuccess);
        await _client.Received(1).GetStaffAsync(true, Arg.Any<CancellationToken>());
        Assert.Single(result.Value.CoachingCategories);
        Assert.Single(result.Value.Staff);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("0")]
    public async Task Invalid_department_returns_validation_error(string department)
    {
        var result = await _service.GetStaffAsync(department);

        Assert.True(result.IsFailed);
        Assert.IsType<ValidationError>(result.Errors[0]);
    }

    [Fact]
    public async Task Game_unavailable_returns_game_unavailable_error()
    {
        _client.GetStaffAsync(false, Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("closed"));

        var result = await _service.GetStaffAsync();

        Assert.True(result.IsFailed);
        Assert.IsType<GameUnavailableError>(result.Errors[0]);
    }

    private static ClubStaff SampleStaff() => new()
    {
        Departments =
        [
            new StaffDepartmentSummary { Department = StaffDepartment.Coaching, Count = 10, MaxAllowed = 12 },
            new StaffDepartmentSummary { Department = StaffDepartment.Medical, Count = 4, MaxAllowed = 6 }
        ],
        CoachingCategories =
        [
            new CoachingCategory { Category = "AttackingTactical", Rating = new Rating(16, 16), Workload = CoachingWorkload.Light }
        ],
        Staff =
        [
            new StaffMember { Id = 1, Name = "First Team Coach", Department = StaffDepartment.Coaching, Job = "Coach" },
            new StaffMember { Id = 2, Name = "Head Physio", Department = StaffDepartment.Medical, Job = "Head Physio" }
        ]
    };
}
