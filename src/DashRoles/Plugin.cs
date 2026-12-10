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
        Log.LogInfo("Painel exclusivo do Host: F1 abre/fecha e Esc fecha.");
        Log.LogInfo("Modelo desejado: somente o Host instala o mod; clientes vanilla entram normalmente.");
        Log.LogWarning("O toggle da Metavibora ainda é configuração de interface; a habilidade real e a sincronização com clientes vanilla ainda precisam ser implementadas e testadas.");
    }
}
