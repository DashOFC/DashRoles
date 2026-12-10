# Dash Roles

Dash Roles is a PC-only in-game role mod for Among Us. It is independent from SunDash and is not an external overlay.

## Current status (0.2.0 development)

Implemented in this branch:
- BepInEx IL2CPP plugin entry point.
- In-game Unity IMGUI window named **Dash Roles**.
- Host-only F1 open/close behavior; non-host clients do not receive a menu.
- Escape closes the menu.
- Reflection-based host/private-lobby detection that fails closed when the game state cannot be confirmed.
- Metavíbora timing controls with defaults of 30s shapeshift cooldown, 10s shapeshift duration, and 10s body dissolve time, plus reset.

Not yet implemented:
- Authoritative network synchronization of role activation and settings.
- Actual Metavíbora assignment.
- Combining Viper kill/dissolve behavior with Shapeshifter ability.
- Applying the timing values to the live Among Us ability systems.
- Session-bound compatibility handshake and automatic kick of clients without a compatible mod.

The menu intentionally does not claim that Metavíbora is active until those gameplay and network systems exist. Do not distribute this development build as a playable role release.

## Build prerequisites

- .NET SDK 6.0.
- BepInEx 6 IL2CPP core assemblies from the same installation used for testing.
- Generated Among Us interop assemblies in `Among Us/BepInEx/interop`, including `Assembly-CSharp.dll`, `UnityEngine.CoreModule.dll`, and `UnityEngine.IMGUIModule.dll`.

Example PowerShell build:

```powershell
dotnet build .\src\DashRoles\DashRoles.csproj -p:AmongUsDir="C:\Program Files (x86)\Steam\steamapps\common\Among Us"
```

The plugin must be built against the exact game/BepInEx version used in testing. This repository change has not yet been compiled or tested in-game.
