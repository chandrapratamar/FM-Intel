using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Tests;

public class ExpectedRolesTests
{
    private static readonly Dictionary<ulong, string> Roles = new() { [1] = "Goalkeeper", [4096] = "BallPlayingGoalkeeper" };
    private static readonly Dictionary<ulong, string> Duties = new() { [2097152] = "Defend", [4194304] = "Support" };

    [Fact]
    public void A_mask_splits_into_role_and_duty()
    {
        var (role, duty) = ExpectedRoles.Decode(4194304UL | 4096UL, Roles, Duties);

        Assert.Equal("BallPlayingGoalkeeper", role);
        Assert.Equal("Support", duty);
    }

    [Fact]
    public void A_mask_without_duty_has_no_duty()
    {
        var (role, duty) = ExpectedRoles.Decode(1UL, Roles, Duties);

        Assert.Equal("Goalkeeper", role);
        Assert.Null(duty);
    }

    [Fact]
    public void An_unknown_mask_gives_nothing()
    {
        var (role, duty) = ExpectedRoles.Decode(1UL << 40, Roles, Duties);

        Assert.Null(role);
        Assert.Null(duty);
    }
}
