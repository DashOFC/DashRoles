using System;
using DashRoles.Game;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace DashRoles.UI;

/// <summary>
/// Host-only configuration screen. Gameplay adapters are still required before
/// the toggle can affect the live role system.
/// </summary>
public sealed class DashRolesBehaviour : MonoBehaviour
{
    private readonly DashRolesMenuState _menu = new();
    private Rect _window = new(0, 0, 470, 390);
    private bool _positioned;

    public DashRolesBehaviour(IntPtr ptr) : base(ptr) { }

    public static void Register() => ClassInjector.RegisterTypeInIl2Cpp<DashRolesBehaviour>();

    private void Update()
    {
        if (!GameContext.TryGetHostState(out var isHost) || !isHost)
        {
            _menu.Close();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F1))
            _menu.HandleF1(true, isHost);

        if (Input.GetKeyDown(KeyCode.Escape))
            _menu.HandleEscape(true);
    }

    private void OnGUI()
    {
        if (!_menu.IsOpen)
            return;

        if (!_positioned)
        {
            _window.x = (Screen.width - _window.width) / 2f;
            _window.y = (Screen.height - _window.height) / 2f;
            _positioned = true;
        }

        _window = GUILayout.Window(730241, _window, (GUI.WindowFunction)DrawWindow,
            "Dash Roles", GUILayout.Width(470), GUILayout.Height(390));
    }

    private void DrawWindow(int id)
    {
        GUILayout.Label("Painel exclusivo do Host");
        GUILayout.Space(8);

        var hostKnown = GameContext.TryGetHostState(out var isHost);
        var lobbyKnown = GameContext.TryGetPrivateLobbyState(out var isPrivate);
        GUILayout.Label(hostKnown && isHost ? "Host confirmado" : "Host não confirmado");
        GUILayout.Label(lobbyKnown
            ? (isPrivate ? "Sala privada detectada" : "Sala pública detectada")
            : "Não foi possível confirmar o tipo da sala");

        GUILayout.Space(12);
        GUILayout.Label("METAMORFO COM PODER DE VÍBORA");
        GUILayout.Label("Somente o Host precisa ter o Dash Roles instalado.");
        GUILayout.Label("Os demais jogadores entram com o Among Us normal.");

        var canConfigure = hostKnown && isHost && lobbyKnown && isPrivate;
        var requested = GUILayout.Toggle(_menu.IsMetaviboraEnabled,
            "Ativar: Metamorfo também dissolve o corpo como a Víbora");
        if (requested != _menu.IsMetaviboraEnabled)
            _menu.TrySetMetavibora(requested, true, lobbyKnown && isPrivate, isHost);

        if (!canConfigure)
            GUILayout.Label("Ativação disponível somente para o Host em sala privada.");

        if (_menu.IsMetaviboraEnabled)
        {
            GUILayout.Space(8);
            var settings = _menu.MetaviboraSettings;
            DrawSetting("Recarga do Metamorfo", settings.ShapeshiftCooldownSeconds,
                MetaviboraSettings.MinCooldownSeconds, MetaviboraSettings.MaxCooldownSeconds,
                value => _menu.TrySetShapeshiftCooldown(value, isHost));
            DrawSetting("Duração do Metamorfo", settings.ShapeshiftDurationSeconds,
                MetaviboraSettings.MinDurationSeconds, MetaviboraSettings.MaxDurationSeconds,
                value => _menu.TrySetShapeshiftDuration(value, isHost));
            DrawSetting("Dissolução do corpo", settings.BodyDissolveSeconds,
                MetaviboraSettings.MinDissolveSeconds, MetaviboraSettings.MaxDissolveSeconds,
                value => _menu.TrySetBodyDissolveTime(value, isHost));

            if (GUILayout.Button("Restaurar padrões (30 / 10 / 10)"))
                _menu.ResetMetaviboraSettings(isHost);
        }

        GUILayout.Space(8);
        GUILayout.Label("F1: abrir/fechar     Esc: fechar");
        GUI.DragWindow();
    }

    private void DrawSetting(string label, float value, float min, float max, Action<float> set)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label($"{label}: {value:0}s", GUILayout.Width(250));
        if (GUILayout.Button("-", GUILayout.Width(38)))
            set(Mathf.Clamp(value - 1f, min, max));
        if (GUILayout.Button("+", GUILayout.Width(38)))
            set(Mathf.Clamp(value + 1f, min, max));
        GUILayout.EndHorizontal();
    }
}
