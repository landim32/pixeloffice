using Microsoft.Xna.Framework;
using PixelOffice.Localization;

namespace PixelOffice.Art.Scenarios;

/// <summary>O escritório de todos os dias.</summary>
internal sealed class CommonOffice : Scenario
{
    public override string Id => "common";

    public override string Name => Texts.ScenarioCommon;

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time)
    {
        Background.DrawWall(canvas);
        Background.DrawWindow(canvas, 0, time);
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
                Background.DrawWindow(canvas, x + 2, time);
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
}
