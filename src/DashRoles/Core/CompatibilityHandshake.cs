namespace DashRoles.Core;

/// <summary>
/// Wire contract for the future in-game host/client compatibility handshake.
/// This DTO alone does not enforce compatibility; it must be sent and validated
/// through the Among Us networking layer before a role-enabled room admits a client.
/// </summary>
public sealed record CompatibilityHandshake(
    string ModId,
    string ModVersion,
    int ProtocolVersion,
    string SessionNonce);

public enum CompatibilityStatus
{
    Compatible,
    MissingMod,
    WrongMod,
    UnsupportedProtocol,
    InvalidSession
}

public static class CompatibilityProtocol
{
    public const string ModId = "com.dashofc.dashroles";
    public const int CurrentProtocolVersion = 1;

    public static CompatibilityStatus Validate(
        CompatibilityHandshake? handshake,
        string expectedSessionNonce)
    {
        if (handshake is null)
            return CompatibilityStatus.MissingMod;

        if (!string.Equals(handshake.ModId, ModId, StringComparison.Ordinal))
            return CompatibilityStatus.WrongMod;

        if (handshake.ProtocolVersion != CurrentProtocolVersion)
            return CompatibilityStatus.UnsupportedProtocol;

        if (string.IsNullOrWhiteSpace(expectedSessionNonce) ||
            !string.Equals(handshake.SessionNonce, expectedSessionNonce, StringComparison.Ordinal))
            return CompatibilityStatus.InvalidSession;

        return CompatibilityStatus.Compatible;
    }
}
