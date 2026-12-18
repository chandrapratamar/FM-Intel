using FootballManager.Application.Interfaces;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Staff;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's club staff through the MCPFM plugin: department headcounts, coaching category ratings and
// workloads from TeamTraining.CoachAssignments, and each staff member's contract and attributes.
internal sealed class StaffBridgeClient(GameBridge bridge) : IStaffGameClient
{
    public async Task<ClubStaff> GetStaffAsync(bool includeAllTeams = false, CancellationToken cancellationToken = default)
    {
        var listPath = includeAllTeams ? StaffConstants.AllStaff : StaffConstants.SeniorStaff;

        var subgroupsRead = ReadSubGroupsAsync(cancellationToken);
        var assignmentsSummaryRead = ReadAssignmentsSummaryAsync(cancellationToken);
        var assignmentRowsRead = ReadAssignmentRowsAsync(cancellationToken);
        var staffRead = ReadStaffListAsync(listPath, cancellationToken);

        await Task.WhenAll(subgroupsRead, assignmentsSummaryRead, assignmentRowsRead, staffRead);

        var subgroups = await subgroupsRead;
        var assignmentsSummary = await assignmentsSummaryRead;
        var assignmentRows = await assignmentRowsRead;
        var staffList = await staffRead;

        // First read of CoachAssignments in a session can leave it pending while the game builds the training view.
        if (assignmentsSummary.Pending is { Count: > 0 })
        {
            assignmentsSummary = await ReadAssignmentsSummaryAsync(cancellationToken);
        }

        if (assignmentRows.Items.Any(row => row.Pending is { Count: > 0 }))
        {
            assignmentRows = await ReadAssignmentRowsAsync(cancellationToken);
        }

        var departmentsByJobType = StaffRows.DepartmentByJobType(subgroups.Values);
        var rowValues = assignmentRows.Items.Select(item => item.Values).ToList();
        var assignmentsByStaffId = StaffRows.AssignmentsByStaffId(rowValues);

        var members = staffList.Items
            .Select(item =>
            {
                var dto = item.Values;
                var member = dto.Adapt<StaffMember>();

                if (dto.ContextJob?.JobType is { } jobType && departmentsByJobType.TryGetValue(jobType, out var department))
                {
                    member.Department = department;
                }

                if (assignmentsByStaffId.TryGetValue(member.Id, out var assignments) && assignments.Count > 0)
                {
                    member.CoachingAssignments = assignments;
                }

                return member;
            })
            .ToList();

        return new ClubStaff
        {
            Departments = StaffRows.Departments(subgroups.Values),
            CoachingCategories = StaffRows.CoachingCategories(assignmentsSummary.Values.CoachAssignments, rowValues),
            Staff = members
        };
    }

    private Task<BridgeRecordDto<BridgeStaffSubGroupsDto>> ReadSubGroupsAsync(CancellationToken cancellationToken)
    {
        return bridge.GetRecordAsync<BridgeStaffSubGroupsDto>(
            BridgeQuery.FromHuman().Base(GameConstants.Team).WithHumanAndTeam().Props(StaffConstants.SubGroupProperties),
            cancellationToken);
    }

    private Task<BridgeRecordDto<BridgeCoachAssignmentsRecordDto>> ReadAssignmentsSummaryAsync(CancellationToken cancellationToken)
    {
        return bridge.GetRecordAsync<BridgeCoachAssignmentsRecordDto>(
            BridgeQuery.FromHuman().Base(StaffConstants.TeamTraining).WithHumanAndTeam().Props([StaffConstants.CoachAssignments]),
            cancellationToken);
    }

    private Task<BridgeListDto<BridgeCoachAssignmentRowDto>> ReadAssignmentRowsAsync(CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeCoachAssignmentRowDto>(
            BridgeQuery.FromHuman().List(StaffConstants.CoachAssignmentsList).WithHumanAndTeam().Props(StaffConstants.AssignmentProperties),
            cancellationToken,
            gapsExpected: true);
    }

    private Task<BridgeListDto<BridgeStaffMemberDto>> ReadStaffListAsync(string listPath, CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeStaffMemberDto>(
            BridgeQuery.FromHuman().List(listPath).WithHumanAndTeam().Props(StaffConstants.StaffProperties),
            cancellationToken,
            gapsExpected: true);
    }
}
