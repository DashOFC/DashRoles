namespace DashRoles.Core;

/// <summary>
/// Host-configurable Metavíbora ability timings, expressed in seconds.
/// Defaults mirror the familiar vanilla-style starting values.
/// </summary>
public sealed class MetaviboraSettings
{
    public const float DefaultShapeshiftCooldownSeconds = 30f;
    public const float DefaultShapeshiftDurationSeconds = 10f;
    public const float DefaultBodyDissolveSeconds = 10f;

    public const float MinCooldownSeconds = 5f;
    public const float MaxCooldownSeconds = 60f;
    public const float MinDurationSeconds = 1f;
    public const float MaxDurationSeconds = 30f;
    public const float MinDissolveSeconds = 1f;
    public const float MaxDissolveSeconds = 30f;

    public float ShapeshiftCooldownSeconds { get; private set; } = DefaultShapeshiftCooldownSeconds;
    public float ShapeshiftDurationSeconds { get; private set; } = DefaultShapeshiftDurationSeconds;
    public float BodyDissolveSeconds { get; private set; } = DefaultBodyDissolveSeconds;

    public bool TrySetShapeshiftCooldown(float seconds)
    {
        if (!IsInRange(seconds, MinCooldownSeconds, MaxCooldownSeconds))
            return false;

        ShapeshiftCooldownSeconds = seconds;
        return true;
    }

    public bool TrySetShapeshiftDuration(float seconds)
    {
        if (!IsInRange(seconds, MinDurationSeconds, MaxDurationSeconds))
            return false;

        ShapeshiftDurationSeconds = seconds;
        return true;
    }

    public bool TrySetBodyDissolveTime(float seconds)
    {
        if (!IsInRange(seconds, MinDissolveSeconds, MaxDissolveSeconds))
            return false;

        BodyDissolveSeconds = seconds;
        return true;
    }

    public void ResetToDefaults()
    {
        ShapeshiftCooldownSeconds = DefaultShapeshiftCooldownSeconds;
        ShapeshiftDurationSeconds = DefaultShapeshiftDurationSeconds;
        BodyDissolveSeconds = DefaultBodyDissolveSeconds;
    }

    private static bool IsInRange(float value, float min, float max) =>
        !float.IsNaN(value) && !float.IsInfinity(value) && value >= min && value <= max;
}
