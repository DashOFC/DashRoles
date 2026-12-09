using DashRoles.Core;

namespace DashRoles.UI;

/// <summary>
/// UI-independent state for the in-game Dash Mods panel.
/// The actual lobby button and Unity UI binding are added with the game-specific hooks.
/// </summary>
public sealed class DashModsMenuState
{
    public bool IsOpen { get; private set; }
    public bool IsMetaviboraEnabled { get; private set; }

    public void Open() => IsOpen = true;

    public void Close() => IsOpen = false;

    public void Toggle()
    {
        IsOpen = !IsOpen;
    }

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
