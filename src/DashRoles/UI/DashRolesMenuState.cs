using DashRoles.Core;

namespace DashRoles.UI;

/// <summary>
/// UI-independent state for the in-game Dash Roles role-selection screen.
/// F1 opens/closes this screen; Escape closes it.
/// The actual Unity UI and game input hook are implemented with game-specific bindings.
/// </summary>
public sealed class DashRolesMenuState
{
    public bool IsOpen { get; private set; }
    public bool IsMetaviboraEnabled { get; private set; }

    public void HandleF1(bool f1Pressed)
    {
        if (f1Pressed)
            IsOpen = !IsOpen;
    }

    public void Open() => IsOpen = true;

    public void Close() => IsOpen = false;

    public void HandleEscape(bool escapePressed)
    {
        if (escapePressed && IsOpen)
            Close();
    }

    public ActivationResult TrySetMetavibora(bool enabled, bool isInRoom, bool isPrivateRoom, bool isLocalHost)
    {
        if (!enabled)
        {
            IsMetaviboraEnabled = false;
            return ActivationResult.Success();
        }

        var result = LobbyRules.CanEnableDashRole(isInRoom, isPrivateRoom, isLocalHost);
        if (result.Allowed)
            IsMetaviboraEnabled = true;

        return result;
    }
}
