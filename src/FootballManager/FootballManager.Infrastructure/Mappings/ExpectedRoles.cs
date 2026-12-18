namespace FootballManager.Infrastructure.Mappings;

// The opposition report gives a role and its duty as one mask: the role's bit with the duty's flag added.
internal static class ExpectedRoles
{
    public static (string? Role, string? Duty) Decode(
        ulong mask, IReadOnlyDictionary<ulong, string> roles, IReadOnlyDictionary<ulong, string> duties)
    {
        var duty = duties.FirstOrDefault(pair => (mask & pair.Key) == pair.Key);
        var roleBits = duty.Value is null ? mask : mask & ~duty.Key;

        return roles.TryGetValue(roleBits, out var role) ? (role, duty.Value) : (null, null);
    }
}
