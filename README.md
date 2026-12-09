# Dash Roles

Dash Roles is the PC-first in-game role framework for Among Us.

## Product direction

- Dash Roles runs inside Among Us; it is not a separate game or external overlay.
- **Only the host** can press **F1** to open the **Dash Roles** screen. Non-host players cannot open it; F1 does nothing for them.
- Pressing F1 again toggles the host screen closed; **Esc** closes it.
- There is no in-game button or screen named "Dash Mods" in this design. **Dash Mods** is reserved for a separate, future feature.
- The host can enable **Metavíbora** only in a private room.
- While Metavíbora is enabled, the host can configure the shapeshift cooldown, shapeshift duration, and Viper body-dissolve time. Initial values are 30, 10, and 10 seconds respectively, with bounded validation and a reset-to-defaults operation.
- Metavíbora is an Impostor role with Viper-style killing and Shapeshifter abilities.
- When a role is active, every player must have a compatible Dash Roles installation. Clients that cannot prove compatibility must be rejected by the host.

## Current implementation status

The repository foundation now includes role metadata, host-only F1 menu state, private-room activation rules, and a host-only Metavíbora settings model with default values, range validation, and reset behavior.

**Not yet implemented or verified:** the actual F1 input hook, rendered Unity Dash Roles screen and controls, game-specific lobby hooks, actual Metavíbora assignment and Viper kill/shapeshift behavior, applying these timing settings to Among Us' real ability systems, Hazel/network handshake integration, and automatic kick through the Among Us networking API. Those pieces depend on the exact Among Us 2026.11.3 / BepInExFusion assemblies and method signatures used by the target PC installation. This repository must not be described as a playable release yet.

## Build prerequisites

- .NET SDK 6.0 or the compatible SDK used by the installed BepInExFusion runtime.
- BepInEx 6 IL2CPP / BepInExFusion reference assemblies from the target PC installation.
- Set the MSBuild property `BepInExCoreDir` to the BepInExFusion core directory. Game assemblies will be added as references when the game-specific hooks are implemented.

Example:

```powershell
dotnet build .\src\DashRoles\DashRoles.csproj -p:BepInExCoreDir="C:\Among Us\BepInEx\core"
```

Do not mix reference assemblies from different Among Us or BepInExFusion versions.

## Planned structure

- `src/DashRoles/Core`: role definitions, activation rules, compatibility protocol, role settings.
- `src/DashRoles/UI`: Dash Roles menu state and keyboard behavior.
- `src/DashRoles/Plugin.cs`: BepInEx IL2CPP entry point.

## Safety and compatibility rules

The host is authoritative. A client-side launcher toggle is not proof that a player has loaded the plugin. The eventual lobby handshake must be performed by the game plugin, tied to the current room/session, and validated by the host before the player is allowed to remain in a role-enabled room. Missing, invalid, or incompatible responses must fail closed. Public rooms must never allow Dash Roles activation.
