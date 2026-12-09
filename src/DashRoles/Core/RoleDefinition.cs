namespace DashRoles.Core;

public enum RoleFaction
{
    Crewmate,
    Impostor
}

public sealed record RoleDefinition(
    string Id,
    string DisplayName,
    RoleFaction Faction,
    bool UsesViperKill,
    bool CanShapeshift,
    string Description);

public static class BuiltInRoles
{
    public static readonly RoleDefinition Metavibora = new(
        Id: "dashroles.metavibora",
        DisplayName: "Metavíbora",
        Faction: RoleFaction.Impostor,
        UsesViperKill: true,
        CanShapeshift: true,
        Description: "Impostor com a habilidade de morte da Víbora e metamorfose.");
}
