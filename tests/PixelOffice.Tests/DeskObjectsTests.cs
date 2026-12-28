using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class DeskObjectsTests
{
    private const int Seeds = 200;
    private const int LargestSize = 10;

    private static readonly DeskObject[] Kinds = Enum.GetValues<DeskObject>();

    [Fact]
    public void Smallest_office_has_four_to_six_different_objects()
    {
        var seen = new HashSet<DeskObject>();
        for (var seed = 0; seed < Seeds; seed++)
        {
            var kinds = Arrange(Create(seed), 3).OfType<DeskObject>().ToArray();
            Assert.InRange(kinds.Length, 4, 6);
            Assert.Equal(kinds.Length, kinds.Distinct().Count());
            seen.UnionWith(kinds);
        }

        Assert.Equal(8, Kinds.Length);
        Assert.Equal(Kinds, seen.Order());
    }

    [Fact]
    public void Forty_to_seventy_percent_of_the_desks_have_an_object()
    {
        for (var seed = 0; seed < Seeds; seed++)
        {
            var objects = Create(seed);
            var previous = 0;
            for (var size = 3; size <= LargestSize; size++)
            {
                var count = Arrange(objects, size).Count(kind => kind is not null);
                AssertProportion(count, size * size);
                if (size > 3)
                {
                    // Também só entre as mesas que o crescimento trouxe.
                    AssertProportion(count - previous, (2 * size) - 1);
                }

                previous = count;
            }
        }
    }

    [Fact]
    public void Neighbors_never_have_the_same_object()
    {
        // Metade das oito vizinhas basta: as outras são os mesmos pares, vistos do outro lado.
        (int Row, int Column)[] neighbors = [(0, 1), (1, -1), (1, 0), (1, 1)];
        for (var seed = 0; seed < Seeds; seed++)
        {
            var desks = Arrange(Create(seed), LargestSize);
            for (var desk = 0; desk < desks.Length; desk++)
            {
                var (row, column) = Math.DivRem(desk, LargestSize);
                foreach (var (down, right) in neighbors)
                {
                    var (otherRow, otherColumn) = (row + down, column + right);
                    if (desks[desk] is { } kind && otherRow < LargestSize && otherColumn is >= 0 and < LargestSize)
                    {
                        Assert.NotEqual(kind, desks[(otherRow * LargestSize) + otherColumn]);
                    }
                }
            }
        }
    }

    [Fact]
    public void Desks_keep_their_objects_in_any_order_of_growth()
    {
        for (var seed = 0; seed < Seeds; seed++)
        {
            var growing = Create(seed);
            var smallest = Arrange(growing, 3);
            for (var size = 4; size < LargestSize; size++)
            {
                Arrange(growing, size);
            }

            var expected = Arrange(growing, LargestSize);
            Assert.Equal(smallest, Arrange(growing, 3));

            // Direto na última mesa, e depois as outras de trás para a frente.
            var jumping = Create(seed);
            var backwards = new DeskObject?[expected.Length];
            for (var desk = expected.Length - 1; desk >= 0; desk--)
            {
                backwards[desk] = jumping.At(desk / LargestSize, desk % LargestSize);
            }

            Assert.Equal(expected, backwards);
        }
    }

    [Fact]
    public void Each_opening_has_another_arrangement()
    {
        var arrangements = Enumerable.Range(0, Seeds).Select(seed => Arrange(Create(seed), 3)).ToArray();
        var different = arrangements.Zip(arrangements.Skip(1)).Count(pair => !pair.First.SequenceEqual(pair.Second));
        Assert.InRange(different, (int)Math.Ceiling((Seeds - 1) * 0.9), Seeds - 1);
    }

    [Fact]
    public void Every_object_stands_on_the_desk_with_its_own_shape()
    {
        var seat = new Point(10, 30);
        var shapes = Kinds.Select(kind =>
        {
            var canvas = new Canvas(80, 60);
            DeskObjects.Draw(canvas, kind, seat);
            var painted = PaintedIn(canvas);
            Assert.NotEmpty(painted);
            Assert.All(painted, i => Assert.True(IsInObjectArea(i, canvas.Width, seat), $"{kind} sai do lugar"));

            // Apoiado: a linha logo acima do tampo tem algum pixel.
            Assert.Contains(painted, i => i / canvas.Width == seat.Y - 1);
            return string.Join(',', painted);
        });

        Assert.Equal(Kinds.Length, shapes.Distinct().Count());
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(10)]
    public void Only_the_place_of_the_objects_changes_in_the_scene(int size)
    {
        var seats = new Agent?[size * size];
        foreach (var scenario in Scenario.All)
        {
            var calm = new OfficePainter(size, scenario);
            calm.Paint(seats, 1);
            for (var seed = 0; seed < 3; seed++)
            {
                var objects = Create(seed);
                var painter = new OfficePainter(size, scenario, objects);
                painter.Paint(seats, 1);
                var changes = Enumerable.Range(0, calm.Pixels.Length)
                    .Where(i => calm.Pixels[i] != painter.Pixels[i])
                    .ToHashSet();

                // A cena esperada é a de antes, com cada objeto por cima da sua mesa.
                var expected = new Canvas(calm.Width, calm.Height);
                calm.Pixels.CopyTo(expected.Pixels, 0);
                for (var desk = 0; desk < seats.Length; desk++)
                {
                    if (objects.At(desk / size, desk % size) is { } kind)
                    {
                        var seat = calm.SeatAt(desk);
                        DeskObjects.Draw(expected, kind, seat);
                        Assert.NotEqual(0, changes.RemoveWhere(i => IsInObjectArea(i, calm.Width, seat)));
                    }
                }

                // Não sobra mudança fora dos objetos, nem nas mesas sem um.
                Assert.Empty(changes);
                Assert.True(expected.Pixels.AsSpan().SequenceEqual(painter.Pixels));
            }
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void Objects_never_cover_people_or_monitors(int size)
    {
        // Em cada cena, todos mudam de personagem ou de estado, até cada lugar ter visto todos os pares.
        var states = Enum.GetValues<AgentState>();
        var looks = states.Length * Agent.CharacterCount;
        double[] poseSeconds = [0.2, 1, double.PositiveInfinity];
        var stages = Scenario.All.Select((scenario, i) => new Stage(size, scenario, Create(i))).ToArray();
        for (var scene = 0; scene < looks; scene++)
        {
            var seats = Enumerable.Range(0, size * size)
                .Select(i =>
                {
                    var (character, state) = Math.DivRem((scene + (i * 7)) % looks, states.Length);
                    return (Agent?)new Agent($"{i}", "", "", false, states[state], default)
                    {
                        Character = character,
                        Variant = i % Agent.VariantCount,
                    };
                })
                .ToArray();

            // Quem está parado faz carinho no gato; nas outras mesas, ele passa.
            var (row, column) = Math.DivRem(scene % seats.Length, size);
            var cat = seats[scene % seats.Length]!.IsResting
                ? At(CatPose.Petted, row, column, 24)
                : At(CatPose.Walking, row, column, 37);
            for (var i = 0; i < poseSeconds.Length; i++)
            {
                stages[scene % stages.Length].AssertObjectsStayBehind(seats, poseSeconds[i], scene + i, cat);
            }
        }
    }

    [Fact]
    public void Objects_never_cover_the_cat()
    {
        const int Size = 4;
        var seats = new Agent?[Size * Size];
        for (var i = 0; i < Scenario.All.Count; i++)
        {
            var objects = Create(i);
            var stage = new Stage(Size, Scenario.All[i], objects);
            for (var desk = 0; desk < seats.Length; desk++)
            {
                var (row, column) = Math.DivRem(desk, Size);
                if (objects.At(row, column) is null)
                {
                    continue;
                }

                foreach (var pose in Enum.GetValues<CatPose>())
                {
                    // Perto da ponta direita da mesa, o gato fica bem na frente do objeto.
                    var covered = new[] { 32, 36, 40 }.Sum(x =>
                        stage.AssertObjectsStayBehind(seats, double.PositiveInfinity, x, At(pose, row, column, x)));

                    // No meio do pulo, ele pode passar por cima dos objetos mais baixos sem tocá-los.
                    Assert.True(covered > 0 || pose == CatPose.Jumping, $"{pose} não encobre a mesa {desk}");
                }
            }
        }
    }

    [Theory]
    [InlineData("new-year", Fireworks.Duration)]
    [InlineData("carnival", Confetti.Duration)]
    public void Objects_never_hide_the_effect_of_who_left(string id, double duration)
    {
        const int Size = 4;
        var objects = Create(0);
        var calm = new OfficePainter(Size, Scenario.Find(id));
        var decorated = new OfficePainter(Size, Scenario.Find(id), objects);
        var before = PaintDepartures(calm).ToArray();
        var decoratedBefore = PaintDepartures(decorated).ToArray();
        for (var desk = 0; desk < Size * Size; desk++)
        {
            var (row, column) = Math.DivRem(desk, Size);
            for (var step = 1; step < 8; step++)
            {
                var departure = new Departure(row, column, duration * step / 8);
                var expected = PaintDepartures(calm, departure);
                var actual = PaintDepartures(decorated, departure);
                var effect = Enumerable.Range(0, before.Length).Where(i => expected[i] != before[i]).ToArray();
                Assert.NotEmpty(effect);

                // Um traço fraco se mistura com o objeto da mesa ao lado, mas ainda aparece sobre ele.
                Assert.DoesNotContain(effect, i => actual[i] != expected[i] && actual[i] == decoratedBefore[i]);
            }
        }
    }

    [Fact]
    public void Effect_of_who_left_is_painted_over_the_object()
    {
        // Os fogos e o confete não chegam ao objeto da própria mesa; este efeito cobre todo o lugar dele.
        const int Size = 4;
        var objects = Create(0);
        var painter = new OfficePainter(Size, new Covering(), objects);
        for (var desk = 0; desk < Size * Size; desk++)
        {
            var (row, column) = Math.DivRem(desk, Size);
            if (objects.At(row, column) is not null)
            {
                var pixels = PaintDepartures(painter, new Departure(row, column, 1));
                var area = Enumerable.Range(0, pixels.Length)
                    .Where(i => IsInObjectArea(i, painter.Width, painter.SeatAt(desk)));
                Assert.All(area, i => Assert.Equal(Covering.Effect, pixels[i]));
            }
        }
    }

    [Fact]
    public void Objects_stay_still()
    {
        // Com paredes lisas e ninguém no escritório, só os objetos poderiam se mexer.
        var seats = new Agent?[16];
        for (var seed = 0; seed < 4; seed++)
        {
            var painter = new OfficePainter(4, new Plain(Color.White), Create(seed));
            painter.Paint(seats, 0);
            var first = painter.Pixels.ToArray();
            for (var frame = 1; frame <= OfficePainter.AnimationsPerSecond * 4; frame++)
            {
                painter.Paint(seats, frame);
                Assert.True(first.AsSpan().SequenceEqual(painter.Pixels));
            }
        }
    }

    private static DeskObjects Create(int seed) => new(new Random(seed));

    private static DeskObject?[] Arrange(DeskObjects objects, int size) =>
        [.. Enumerable.Range(0, size * size).Select(desk => objects.At(desk / size, desk % size))];

    private static void AssertProportion(int count, int desks) => Assert.InRange(count * 10, desks * 4, desks * 7);

    private static int[] PaintedIn(Canvas canvas) =>
        [.. Enumerable.Range(0, canvas.Pixels.Length).Where(i => canvas.Pixels[i].A > 0)];

    private static bool IsInObjectArea(int pixel, int width, Point seat)
    {
        var (y, x) = Math.DivRem(pixel, width);
        return x >= seat.X + 38 && x <= seat.X + 45 && y >= seat.Y - 10 && y <= seat.Y - 1;
    }

    /// <summary>Pinta o escritório vazio, com quem acabou de sair.</summary>
    private static Color[] PaintDepartures(OfficePainter painter, params Departure[] departures)
    {
        var seats = new Agent?[16];
        painter.Paint(seats, [.. seats.Select(_ => double.PositiveInfinity)], 0, [], cat: null, departures);
        return painter.Pixels;
    }

    // No pulo e no susto, na metade do movimento.
    private static Cat At(CatPose pose, int row, int column, double x)
    {
        var spot = new CatSpot(row, column, x);
        return new Cat(pose, spot, spot, pose is CatPose.Jumping or CatPose.Startled ? 0.5 : 0, false);
    }

    /// <summary>Paredes pretas e um efeito de saída que ocupa todo o lugar do objeto.</summary>
    private sealed class Covering : Scenario
    {
        public static readonly Color Effect = Color.Magenta;

        public override string Id => "covering";

        public override string Name => "";

        public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time) =>
            canvas.Rect(0, 0, canvas.Width, canvas.Height, Color.Black);

        public override void DrawDeparture(Canvas canvas, Point seat, Departure departure) =>
            canvas.Rect(seat.X + 38, seat.Y - 10, 8, 10, Effect);
    }

    /// <summary>A mesma cena com e sem objetos, e as paredes lisas que mostram onde há móveis, pessoas e gato.</summary>
    private sealed class Stage
    {
        private readonly OfficePainter _white;
        private readonly OfficePainter _black;
        private readonly OfficePainter _calm;
        private readonly OfficePainter _decorated;
        private readonly int[] _objectPixels;

        public Stage(int size, Scenario scenario, DeskObjects objects)
        {
            _white = new OfficePainter(size, new Plain(Color.White));
            _black = new OfficePainter(size, new Plain(Color.Black));
            _calm = new OfficePainter(size, scenario);
            _decorated = new OfficePainter(size, scenario, objects);

            var canvas = new Canvas(_calm.Width, _calm.Height);
            for (var desk = 0; desk < size * size; desk++)
            {
                if (objects.At(desk / size, desk % size) is { } kind)
                {
                    DeskObjects.Draw(canvas, kind, _calm.SeatAt(desk));
                }
            }

            _objectPixels = PaintedIn(canvas);
        }

        /// <returns>Quantos pixels dos objetos ficaram encobertos.</returns>
        public int AssertObjectsStayBehind(Agent?[] seats, double poseSeconds, int frame, Cat cat)
        {
            double[] seconds = [.. seats.Select(_ => poseSeconds)];
            foreach (var painter in new[] { _white, _black, _calm, _decorated })
            {
                painter.Paint(seats, seconds, frame, [], cat);
            }

            for (var i = 0; i < _calm.Pixels.Length; i++)
            {
                if (IsInFront(i) && _calm.Pixels[i] != _decorated.Pixels[i])
                {
                    var (y, x) = Math.DivRem(i, _calm.Width);
                    Assert.Fail($"Objeto por cima de alguém em ({x}, {y}), no quadro {frame}");
                }
            }

            return _objectPixels.Count(IsInFront);
        }

        private bool IsInFront(int pixel) => _white.Pixels[pixel] == _black.Pixels[pixel];
    }
}
