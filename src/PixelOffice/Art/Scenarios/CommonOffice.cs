using Microsoft.Xna.Framework;
using PixelOffice.Localization;

namespace PixelOffice.Art.Scenarios;

/// <summary>O escritório de todos os dias.</summary>
internal sealed class CommonOffice : Scenario
{
    public override string Id => "common";

    public override string Name => Texts.ScenarioCommon;

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows)
    {
        Background.DrawWall(canvas);
        DrawWindow(canvas, 0);
        Background.DrawDartboard(canvas, 29);
        Background.DrawNotes(canvas, 38);
        Background.DrawBooks(canvas, 43);
        Background.DrawHats(canvas, 72);
        Background.DrawPlant(canvas, 90);
        Background.DrawInvader(canvas, 100);

        var hasWindow = true;
        foreach (var x in Background.ExtraWalls(canvas))
        {
            if (hasWindow)
            {
                DrawWindow(canvas, x + 2);
                Background.DrawBooks(canvas, x + 31);
            }
            else
            {
                Background.DrawDartboard(canvas, x + 2);
                Background.DrawHats(canvas, x + 14);
                Background.DrawPlant(canvas, x + 35);
            }

            hasWindow = !hasWindow;
        }

        Background.DrawWhiteboard(canvas);
        Background.DrawLamps(canvas);
    }

    private static void DrawWindow(Canvas canvas, int left) =>
        Background.DrawWindow(canvas, left, 0x5a3a6c, 0x8a4a6c, 0xc0645c, 0xe08a58);
}
