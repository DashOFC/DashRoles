# Dash Roles

Dash Roles is the PC-first in-game role framework for Among Us.

## Product direction

- Dash Roles runs inside Among Us; it is not a separate game or external overlay.
- Pressing **F1** opens the **Dash Roles** screen, where the host selects and enables roles. Pressing F1 again toggles the screen closed; **Esc** closes it.
- There is no in-game button or screen named "Dash Mods" in this design. **Dash Mods** is reserved for a separate, future feature and is not part of the current role-selection flow.
- The first planned role is **Metavíbora**: an Impostor role with Viper-style killing and Shapeshifter abilities.
- Only the host of a private room may enable roles.
- When a role is active, every player must have a compatible Dash Roles installation. Clients that cannot prove compatibility must be rejected by the host.

## Current implementation status

This repository was created empty. The current foundation establishes the plugin project, role metadata, UI-independent menu state (including the F1/Esc behavior), room rules, and a versioned compatibility-handshake contract.

**Not yet implemented or verified:** the actual F1 input hook, rendered Unity Dash Roles screen, game-specific lobby hooks, actual Metavíbora assignment and Viper kill/shapeshift behavior, Hazel/network handshake integration, and automatic kick through the Among Us networking API. Those pieces depend on the exact Among Us 2026.11.3 / BepInExFusion assemblies and method signatures used by the target PC installation. The current repository does not contain those SDK/game references, so this foundation must not be described as a playable release yet.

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

- `src/DashRoles/Core`: role definitions, activation rules, compatibility protocol.
- `src/DashRoles/UI`: Dash Roles menu state and keyboard behavior.
- `src/DashRoles/Plugin.cs`: BepInEx IL2CPP entry point.

## Safety and compatibility rules

The host is authoritative. A client-side launcher toggle is not proof that a player has loaded the plugin. The eventual lobby handshake must be performed by the game plugin, tied to the current room/session, and validated by the host before the player is allowed to remain in a role-enabled room. Missing, invalid, or incompatible responses must fail closed. Public rooms must never allow Dash Roles activation.
