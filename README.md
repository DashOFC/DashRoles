# Dash Roles

Dash Roles is a PC-only in-game role mod for Among Us. It is independent from SunDash and is not an external overlay.

## Design target

- Only the room Host installs and runs Dash Roles.
- Other players join with the unmodified/vanilla Among Us client.
- No compatibility handshake and no automatic kick for players without the mod.
- The Host opens the configuration panel with F1; Esc closes it.
- The custom ability is intended to make the vanilla Shapeshifter/Metamorfo use the Viper-style body dissolve on kill.
- The feature is restricted to private rooms and host authority.

## Development status

The current branch contains:
- BepInEx IL2CPP plugin entry point.
- Host-only Unity IMGUI configuration window.
- A host-only Metavíbora enable toggle in the menu.
- Timing controls: 30s shapeshift cooldown, 10s shapeshift duration, and 10s body dissolve default values.

Still required before this is a playable release:
- Implement actual role/ability behavior against the exact Among Us build.
- Verify that the host can trigger the vanilla Viper dissolve behavior for the Metamorfo.
- Verify that vanilla clients receive the resulting kill/body state correctly without installing Dash Roles.
- Apply settings to the live game systems and test in a private multiplayer room.

Important: the menu toggle and settings are configuration state only at this stage. They do not yet activate the gameplay ability. The code has not been compiled or tested in-game; do not distribute this development build as a playable release.

## Build prerequisites

- .NET SDK 6.0.
- BepInEx 6 IL2CPP core assemblies from the same installation used for testing.
- Generated Among Us interop assemblies in `Among Us/BepInEx/interop`, including `Assembly-CSharp.dll`, `UnityEngine.CoreModule.dll`, and `UnityEngine.IMGUIModule.dll`.

Example PowerShell build:

```powershell
dotnet build .\src\DashRoles\DashRoles.csproj -p:AmongUsDir="C:\Program Files (x86)\Steam\steamapps\common\Among Us"
```
