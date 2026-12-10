using System.Reflection;

namespace DashRoles.Game;

/// <summary>
/// Reads the live Among Us lobby state without hard-coding game types into the
/// core model. Unknown state is deliberately treated as unavailable/unsafe.
/// </summary>
internal static class GameContext
{
    public static bool TryGetHostState(out bool isHost)
    {
        isHost = false;
        var clientType = FindType("AmongUsClient");
        if (clientType is null)
            return false;

        var instance = ReadStaticMember(clientType, "Instance");
        if (instance is null)
            return false;

        var value = ReadMember(instance, "AmHost");
        if (value is not bool host)
            return false;

        isHost = host;
        return true;
    }

    public static bool TryGetPrivateLobbyState(out bool isPrivate)
    {
        isPrivate = false;
        var clientType = FindType("AmongUsClient");
        if (clientType is null)
            return false;

        var instance = ReadStaticMember(clientType, "Instance");
        if (instance is null)
            return false;

        var value = ReadMember(instance, "IsGamePublic");
        if (value is not bool isPublic)
            return false;

        isPrivate = !isPublic;
        return true;
    }

    private static Type? FindType(string name)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(name, throwOnError: false);
            if (type is not null)
                return type;
        }

        return null;
    }

    private static object? ReadStaticMember(Type type, string name)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        return type.GetProperty(name, flags)?.GetValue(null) ??
               type.GetField(name, flags)?.GetValue(null);
    }

    private static object? ReadMember(object instance, string name)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        return instance.GetType().GetProperty(name, flags)?.GetValue(instance) ??
               instance.GetType().GetField(name, flags)?.GetValue(instance);
    }
}
