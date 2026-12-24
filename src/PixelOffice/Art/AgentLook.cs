using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;
using PixelOffice.Localization;

namespace PixelOffice.Art;

/// <summary>Nome, cor e ícone de cada estado; o estado nunca depende só da cor.</summary>
internal static class AgentLook
{
    public static string[] IconOf(AgentState state) => state switch
    {
        AgentState.Editing => [".....##", "....###", "...###.", "..###..", ".###...", "###....", "##....."],
        AgentState.Reading => [".###...", "#...#..", "#...#..", "#...#..", ".###...", "....##.", ".....##"],
        AgentState.Planning => ["..###..", ".#####.", ".#####.", ".#####.", "..###..", ".......", "..###.."],
        AgentState.Running => ["#......", ".#.....", "..#....", ".#.....", "#......", ".......", "...####"],
        AgentState.Working => ["...#...", ".#.#.#.", "..###..", "###.###", "..###..", ".#.#.#.", "...#..."],
        AgentState.Error => ["#.....#", ".#...#.", "..#.#..", "...#...", "..#.#..", ".#...#.", "#.....#"],
        AgentState.WaitingPermission or AgentState.WaitingAnswer =>
            ["..###..", "..###..", "..###..", "..###..", ".......", "..###..", "..###.."],
        AgentState.Idle => [".......", "#####..", "#####.#", "#####.#", "######.", "#####..", "......."],
        _ => ["#######", ".....#.", "....#..", "...#...", "..#....", ".#.....", "#######"],
    };

    public static string NameOf(AgentState state) => state switch
    {
        AgentState.Editing => Texts.StateEditing,
        AgentState.Reading => Texts.StateReading,
        AgentState.Planning => Texts.StatePlanning,
        AgentState.Running => Texts.StateRunning,
        AgentState.Working => Texts.StateWorking,
        AgentState.Error => Texts.StateError,
        AgentState.WaitingPermission => Texts.StateWaitingPermission,
        AgentState.WaitingAnswer => Texts.StateWaitingAnswer,
        AgentState.Idle => Texts.StateIdle,
        _ => Texts.StateSleeping,
    };

    public static Color ColorOf(AgentState state) => state switch
    {
        AgentState.Editing => new Color(130, 230, 130),
        AgentState.Reading => new Color(130, 200, 255),
        AgentState.Planning => new Color(214, 170, 255),
        AgentState.Running => new Color(120, 240, 210),
        AgentState.Error => new Color(255, 130, 120),
        AgentState.WaitingPermission or AgentState.WaitingAnswer => new Color(255, 214, 90),
        AgentState.Idle or AgentState.Sleeping => new Color(176, 168, 204),
        _ => new Color(220, 226, 240),
    };
}
