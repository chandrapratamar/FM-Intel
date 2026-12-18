using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Staff;

namespace FootballManager.Application.Services;

public interface IStaffService
{
    Task<Result<ClubStaff>> GetStaffAsync(
        string? department = null,
        bool includeAllTeams = false,
        CancellationToken cancellationToken = default);
}

public class StaffService(IStaffGameClient gameClient) : IStaffService
{
    public async Task<Result<ClubStaff>> GetStaffAsync(
        string? department = null,
        bool includeAllTeams = false,
        CancellationToken cancellationToken = default)
    {
        StaffDepartment? departmentFilter = null;

        if (!string.IsNullOrWhiteSpace(department))
        {
            // Enum.TryParse also takes numbers, which aren't departments.
            if (!Enum.TryParse<StaffDepartment>(department, ignoreCase: true, out var parsed) || int.TryParse(department, out _))
            {
                return Result.Fail<ClubStaff>(new ValidationError(
                    nameof(department),
                    [$"Unknown department '{department}'. Use one of {string.Join(", ", Enum.GetNames<StaffDepartment>())}."]));
            }

            departmentFilter = parsed;
        }

        ClubStaff staff;

        try
        {
            staff = await gameClient.GetStaffAsync(includeAllTeams, cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<ClubStaff>(new GameUnavailableError(exception.Message));
        }

        if (departmentFilter is { } filter)
        {
            staff.Departments = staff.Departments.Where(d => d.Department == filter).ToList();
            staff.Staff = staff.Staff.Where(member => member.Department == filter).ToList();

            if (filter != StaffDepartment.Coaching)
            {
                staff.CoachingCategories = [];
            }
        }

        staff.Staff = staff.Staff
            .OrderBy(member => member.Department?.ToString() ?? string.Empty, StringComparer.Ordinal)
            .ThenBy(member => member.Job ?? string.Empty, StringComparer.Ordinal)
            .ThenBy(member => member.Name, StringComparer.Ordinal)
            .ToList();

        return Result.Ok(staff);
    }
}
