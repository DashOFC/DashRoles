using BepInEx;
using BepInEx.Unity.IL2CPP;
using DashRoles.Core;
using DashRoles.UI;

namespace DashRoles;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "com.dashofc.dashroles";
    public const string PluginName = "Dash Roles";
    public const string PluginVersion = "0.2.0";

    public override void Load()
    {
        DashRolesRuntime.Initialize();
        DashRolesBehaviour.Register();
        AddComponent<DashRolesBehaviour>();

        Log.LogInfo($"Dash Roles {PluginVersion} carregado. Feito por Dash.");
        Log.LogInfo("Menu host-only registrado: F1 abre/fecha e Esc fecha.");
        Log.LogWarning("Atribuição da Metavíbora, habilidades e handshake de rede ainda estão bloqueados até os adapters de jogo serem concluídos.");
    }
}
