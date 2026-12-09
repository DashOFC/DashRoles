using BepInEx;
using BepInEx.Unity.IL2CPP;
using DashRoles.Core;

namespace DashRoles;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "com.dashofc.dashroles";
    public const string PluginName = "Dash Roles";
    public const string PluginVersion = "0.1.0";

    public override void Load()
    {
        DashRolesRuntime.Initialize();
        Log.LogInfo($"Dash Roles {PluginVersion} carregado. Feito por Dash.");
        Log.LogInfo("Framework inicializado; integração com lobby e habilidades ainda depende dos hooks do jogo.");
    }
}
