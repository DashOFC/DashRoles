# Dash Roles

Dash Roles is the PC-first in-game role framework for SunDash and Among Us.

## Product direction

- The SunDash launcher will later let each player enable or disable Dash Roles.
- The plugin itself runs inside Among Us; it is not a separate game or external overlay.
- The in-game entry point is **Dash Mods**, shown while the player is in a room.
- The first planned role is **Metavíbora**: an Impostor role with Viper-style killing and Shapeshifter abilities.
- Only the host of a private room may enable roles.
- When a role is active, every player must have a compatible Dash Roles installation. Clients that cannot prove compatibility must be rejected by the host.

## Current implementation status

This repository was created empty. This first foundation commit establishes the plugin project, role metadata, menu state, room rules, and a versioned compatibility-handshake contract.

**Not yet implemented or verified:** game-specific lobby hooks, visible in-game Dash Mods button/menu, actual Metavíbora assignment and Viper kill/shapeshift behavior, Hazel/network handshake integration, and automatic kick through the Among Us networking API. Those pieces depend on the exact Among Us 2026.11.3 / BepInExFusion assemblies and method signatures used by the SunDash PC installation. The current repository does not contain those SDK/game references, so this foundation must not be described as a playable release yet.

## Build prerequisites

- .NET SDK 6.0 or the compatible SDK used by the installed BepInExFusion runtime.
- BepInEx 6 IL2CPP / BepInExFusion reference assemblies from the target PC installation.
- Set the MSBuild property `BepInExCoreDir` to the BepInExFusion core directory. Game assemblies will be added as references when the game-specific hooks are implemented.

Example:

```powershell
dotnet build .\src\DashRoles\DashRoles.csproj -p:BepInExCoreDir="C:\Among Us\BepInEx\core" -p:AmongUsManagedDir="C:\Among Us\Among Us_Data\Managed"
```

Do not mix reference assemblies from different Among Us or BepInExFusion versions.

## Planned structure

- `src/DashRoles/Core`: role definitions, activation rules, compatibility protocol.
- `src/DashRoles/UI`: menu state and keyboard behavior.
- `src/DashRoles/Plugin.cs`: BepInEx IL2CPP entry point.

## Safety and compatibility rules

The host is authoritative. A client-side launcher toggle is not proof that a player has loaded the plugin. The eventual lobby handshake must be performed by the game plugin, tied to the current room/session, and validated by the host before the player is allowed to remain in a role-enabled room. Missing, invalid, or incompatible responses must fail closed. Public rooms must never allow Dash Roles activation.
