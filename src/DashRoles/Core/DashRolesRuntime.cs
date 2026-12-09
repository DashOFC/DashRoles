namespace DashRoles.Core;

public static class DashRolesRuntime
{
    private static bool _initialized;

    public static IReadOnlyList<RoleDefinition> Roles { get; private set; } =
        Array.Empty<RoleDefinition>();

    public static void Initialize()
    {
        if (_initialized)
            return;

        Roles = new[] { BuiltInRoles.Metavibora };
        _initialized = true;
    }
}
