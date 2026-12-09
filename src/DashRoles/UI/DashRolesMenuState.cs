using DashRoles.Core;

namespace DashRoles.UI;

/// <summary>
/// UI-independent state for the in-game Dash Roles screen.
/// Only the local host can open it with F1. Escape closes it.
/// </summary>
public sealed class DashRolesMenuState
{
    public bool IsOpen { get; private set; }
    public bool IsMetaviboraEnabled { get; private set; }
    public MetaviboraSettings MetaviboraSettings { get; } = new();

    /// <summary>
    /// F1 is host-only. Non-host players do not open the screen and receive no menu.
    /// </summary>
    public void HandleF1(bool f1Pressed, bool isLocalHost)
    {
        if (!f1Pressed || !isLocalHost)
            return;

        IsOpen = !IsOpen;
    }

    public void Open(bool isLocalHost)
    {
        if (isLocalHost)
            IsOpen = true;
    }

    public void Close() => IsOpen = false;

    public void HandleEscape(bool escapePressed)
    {
        if (escapePressed && IsOpen)
            Close();
    }

    public ActivationResult TrySetMetavibora(bool enabled, bool isInRoom, bool isPrivateRoom, bool isLocalHost)
    {
        if (!isLocalHost)
            return ActivationResult.Denied(ActivationFailure.NotHost);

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

    public bool TrySetShapeshiftCooldown(float seconds, bool isLocalHost) =>
        isLocalHost && IsMetaviboraEnabled && MetaviboraSettings.TrySetShapeshiftCooldown(seconds);

    public bool TrySetShapeshiftDuration(float seconds, bool isLocalHost) =>
        isLocalHost && IsMetaviboraEnabled && MetaviboraSettings.TrySetShapeshiftDuration(seconds);

    public bool TrySetBodyDissolveTime(float seconds, bool isLocalHost) =>
        isLocalHost && IsMetaviboraEnabled && MetaviboraSettings.TrySetBodyDissolveTime(seconds);

    public void ResetMetaviboraSettings(bool isLocalHost)
    {
        if (isLocalHost)
            MetaviboraSettings.ResetToDefaults();
    }
}
