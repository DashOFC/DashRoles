namespace DashRoles.Core;

public enum ActivationFailure
{
    None,
    NotInRoom,
    PublicRoom,
    NotHost
}

public readonly record struct ActivationResult(bool Allowed, ActivationFailure Failure)
{
    public static ActivationResult Success() => new(true, ActivationFailure.None);
    public static ActivationResult Denied(ActivationFailure failure) => new(false, failure);
}

public static class LobbyRules
{
    public static ActivationResult CanEnableDashRole(bool isInRoom, bool isPrivateRoom, bool isLocalHost)
    {
        if (!isInRoom)
            return ActivationResult.Denied(ActivationFailure.NotInRoom);

        if (!isPrivateRoom)
            return ActivationResult.Denied(ActivationFailure.PublicRoom);

        if (!isLocalHost)
            return ActivationResult.Denied(ActivationFailure.NotHost);

        return ActivationResult.Success();
    }
}
