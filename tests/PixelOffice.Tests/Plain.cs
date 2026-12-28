using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Scenarios;

namespace PixelOffice.Tests;

/// <summary>
/// Cenário de paredes lisas. Onde duas cores de parede dão o mesmo pixel, há um móvel, uma pessoa ou o gato.
/// </summary>
internal sealed class Plain(Color wall) : Scenario
{
    public override string Id => "plain";

    public override string Name => "";

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time) =>
        canvas.Rect(0, 0, canvas.Width, canvas.Height, wall);

    public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
    {
    }
}
