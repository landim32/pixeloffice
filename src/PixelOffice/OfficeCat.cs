using PixelOffice.Art;
using PixelOffice.Core.Office;

namespace PixelOffice;

/// <summary>
/// Decide aonde o gato vai e o que faz: passeia devagar sobre as mesas, cochila em lugares diferentes, para
/// para receber carinho de quem está parado e foge correndo quando um agente passa a ter erro.
/// </summary>
internal sealed class OfficeCat(Random random)
{
    // Pontas da mesa em que o gato cabe inteiro, e os lugares dela em que ele para.
    private const double LeftEnd = 6;
    private const double RightEnd = 40;
    private const double PettingX = 24;
    private const double RestingX = 32;

    private const double PixelsPerSecond = 8;
    private const double FleeingFactor = 6;
    private const double SecondsToJump = 0.7;
    private const double SecondsToJumpFleeing = 0.25;
    private const double SecondsStartled = 0.65;
    private const int DesksToFlee = 3;

    // Depois deste tempo sem carinho, o gato procura alguém parado.
    private const double SecondsMissingPetting = 90;

    private readonly Dictionary<CatSpot, double> _visits = [];
    private readonly Queue<CatSpot> _lastNaps = [];
    private IReadOnlyList<Agent?> _seats = [];
    private int _size;

    private CatPose _pose = CatPose.Sitting;
    private CatSpot _spot = new(0, 0, CatSpot.CabinetX);
    private CatSpot _target;
    private double _duration = 3;
    private double _elapsed;
    private bool _facesLeft;

    private double _clock;
    private double _sleepyAt = Between(random, 20, 40);
    private double _lastPetting;
    private CatSpot? _goal;
    private bool _rowsFirst;

    // Pulou de fileira e ainda não andou nem parou; não pula duas fileiras em seguida.
    private bool _hasJustChangedRow;

    // Agentes que já estavam com erro; nulo enquanto não houver uma leitura para comparar.
    private HashSet<string>? _failing;
    private (int Row, int Column) _threat;
    private bool _isFleeing;
    private bool _isStartlePending;
    private int _desksLeft;
    private bool _hasFledToAnotherRow;

    /// <summary>O gato neste instante.</summary>
    public Cat Current => new(
        _pose,
        _spot,
        _pose == CatPose.Jumping ? _target : _spot,
        _pose is CatPose.Jumping or CatPose.Startled ? Math.Min(1, _elapsed / _duration) : 0,
        _facesLeft);

    /// <summary>Esquece os erros já vistos, porque os próximos agentes vêm de outra origem.</summary>
    public void ForgetErrors() => _failing = null;

    /// <param name="seats">Quem está sentado em cada lugar.</param>
    /// <param name="isReady">Se os agentes puderam ser consultados.</param>
    /// <param name="elapsed">Segundos desde a chamada anterior.</param>
    public void Update(IReadOnlyList<Agent?> seats, int size, bool isReady, double elapsed)
    {
        _seats = seats;
        if (size != _size)
        {
            Resize(size);
        }

        NoticeErrors(isReady);
        if ((_pose == CatPose.Sleeping && IsSomeoneWaiting) || (_pose == CatPose.Petted && !IsSomeoneRestingAt(_spot)))
        {
            Start(CatPose.Sitting, _pose == CatPose.Sleeping ? 1 : 0);
        }

        // Depois de uma pausa longa, como a suspensão do computador, continua de onde estava.
        Advance(Math.Min(elapsed, 1));
    }

    private bool IsSomeoneWaiting => _seats.Any(agent => agent is { IsWaiting: true });

    private bool CanNapHere =>
        !IsSomeoneWaiting
        && !_lastNaps.Contains(PlaceOf(_spot))
        && (_spot.IsOnCabinet || AgentAt(_spot)?.State != AgentState.Error);

    private bool IsSomeoneRestingAt(CatSpot spot) =>
        !spot.IsOnCabinet && AgentAt(spot) is { IsResting: true };

    private Agent? AgentAt(CatSpot spot) => _seats[(spot.Row * _size) + spot.Column];

    private static double Between(Random random, double from, double to) => from + (random.NextDouble() * (to - from));

    private void Resize(int size)
    {
        _size = size;
        if (_pose == CatPose.Jumping)
        {
            _spot = _target;
        }

        // O gabinete, e a passagem dele para a mesa, acompanham a última fileira.
        var isByCabinet = _spot.X < LeftEnd - 0.01;
        _spot = _spot with
        {
            Row = isByCabinet ? size - 1 : Math.Min(_spot.Row, size - 1),
            Column = Math.Min(_spot.Column, size - 1),
        };
        _goal = null;
        if (_pose is CatPose.Walking or CatPose.Jumping)
        {
            Start(CatPose.Sitting, 0);
        }
    }

    private void NoticeErrors(bool isReady)
    {
        if (!isReady)
        {
            _failing = null;
            return;
        }

        var failing = Enumerable.Range(0, _seats.Count).Where(seat => _seats[seat]?.State == AgentState.Error).ToArray();
        var threats = failing
            .Where(seat => _failing?.Contains(_seats[seat]!.Key) == false)
            .Select(seat => Math.DivRem(seat, _size))
            .ToArray();
        _failing = [.. failing.Select(seat => _seats[seat]!.Key)];
        if (threats.Length == 0 || _isFleeing)
        {
            return;
        }

        _threat = threats.MinBy(threat => DistanceTo(threat, _spot.Row, _spot.Column));
        _isFleeing = true;
        _desksLeft = DesksToFlee;
        _hasFledToAnotherRow = false;
        _goal = null;
        if (_pose == CatPose.Jumping)
        {
            // Termina o pulo, agora rápido, e se assusta ao cair.
            _isStartlePending = true;
            _elapsed *= SecondsToJumpFleeing / _duration;
            _duration = SecondsToJumpFleeing;
        }
        else
        {
            Start(CatPose.Startled, SecondsStartled);
        }
    }

    private static int DistanceTo((int Row, int Column) threat, int row, int column) =>
        Math.Abs(threat.Row - row) + Math.Abs(threat.Column - column);

    private void Advance(double elapsed)
    {
        while (true)
        {
            var step = Math.Min(elapsed, _duration - _elapsed);
            _elapsed += step;
            _clock += step;
            elapsed -= step;
            if (_pose == CatPose.Walking)
            {
                var distance = step * PixelsPerSecond * (_isFleeing ? FleeingFactor : 1);
                _spot = _spot with { X = _spot.X + (_facesLeft ? -distance : distance) };
            }

            if (_elapsed < _duration)
            {
                return;
            }

            Finish();
            if (_isFleeing)
            {
                Flee();
            }
            else
            {
                Wander();
            }
        }
    }

    private void Finish()
    {
        if (_pose is CatPose.Walking or CatPose.Jumping)
        {
            _spot = _target;
        }

        _visits[PlaceOf(_spot)] = _clock;
    }

    /// <summary>A mesa, ou o gabinete, sem a posição exata.</summary>
    private static CatSpot PlaceOf(CatSpot spot) => spot with { X = spot.IsOnCabinet ? CatSpot.CabinetX : 0 };

    private void Wander()
    {
        if (_pose == CatPose.Sleeping)
        {
            Start(CatPose.Sitting, 2);
        }
        else if (_clock >= _sleepyAt && CanNapHere)
        {
            Nap();
        }
        else
        {
            _goal ??= ChooseGoal();
            Approach(_goal.Value);
        }
    }

    private void Nap()
    {
        if (WalkTo(_spot.IsOnCabinet ? CatSpot.CabinetX : RestingX))
        {
            return;
        }

        _lastNaps.Enqueue(PlaceOf(_spot));
        if (_lastNaps.Count > 2)
        {
            _lastNaps.Dequeue();
        }

        Start(CatPose.Sleeping, Between(random, 24, 50));
        _sleepyAt = _clock + _duration + Between(random, 30, 50);
    }

    private CatSpot ChooseGoal()
    {
        // Sempre outro lugar, para não emendar um carinho no outro.
        _rowsFirst = random.Next(2) == 0;
        var resting = Enumerable.Range(0, _seats.Count)
            .Where(seat => _seats[seat] is { IsResting: true } && Math.DivRem(seat, _size) != (_spot.Row, _spot.Column))
            .ToArray();
        if (resting.Length > 0 && (_clock - _lastPetting > SecondsMissingPetting || random.Next(2) == 0))
        {
            var (row, column) = Math.DivRem(resting[random.Next(resting.Length)], _size);
            return new CatSpot(row, column, PettingX);
        }

        // Entre metade dos lugares, o que o gato não visita há mais tempo.
        CatSpot[] places =
        [
            new(_size - 1, 0, CatSpot.CabinetX),
            .. Enumerable.Range(0, _size * _size).Select(seat => new CatSpot(seat / _size, seat % _size, RestingX)),
        ];
        random.Shuffle(places);
        return places
            .Where(place => PlaceOf(place) != PlaceOf(_spot))
            .Take((places.Length + 1) / 2)
            .MinBy(place => _visits.GetValueOrDefault(PlaceOf(place), -1));
    }

    private void Approach(CatSpot goal)
    {
        var (rows, columns) = (goal.Row - _spot.Row, goal.Column - _spot.Column);
        if (rows != 0 && (columns == 0 || (_rowsFirst && !_hasJustChangedRow)))
        {
            if (_hasJustChangedRow)
            {
                WalkTo(LeftEnd);
                return;
            }

            // Pula na frente dos monitores, e não do rosto das pessoas.
            if (!WalkTo(RestingX))
            {
                Jump(_spot with { Row = _spot.Row + Math.Sign(rows) });
            }
        }
        else if (columns != 0)
        {
            Cross(Math.Sign(columns));
        }
        else if (!WalkTo(goal.X))
        {
            _goal = null;
            if (goal.X == PettingX && IsSomeoneRestingAt(_spot))
            {
                // De costas para a pessoa, que fica à esquerda.
                _facesLeft = false;
                _lastPetting = _clock;
                Start(CatPose.Petted, Between(random, 4, 8));
            }
            else
            {
                Start(CatPose.Sitting, Between(random, 2, 5));
            }
        }
    }

    /// <summary>Corre mesa a mesa, sempre aumentando a distância do erro, e troca de fileira uma só vez.</summary>
    private void Flee()
    {
        if (_isStartlePending)
        {
            _isStartlePending = false;
            Start(CatPose.Startled, SecondsStartled);
            return;
        }

        if (_desksLeft == 0)
        {
            _isFleeing = false;
            Start(CatPose.Sitting, Between(random, 3, 6));
            return;
        }

        var side = Math.Sign(_spot.Column - _threat.Column);
        if (side == 0)
        {
            var nearest = _spot.X < (LeftEnd + RightEnd) / 2 ? -1 : 1;
            side = IsInside(_spot.Column + nearest) ? nearest : -nearest;
        }

        var up = Math.Sign(_spot.Row - _threat.Row);
        if (up == 0)
        {
            up = _spot.Row > 0 ? -1 : 1;
        }

        // Do gabinete, sai para a fileira de cima se o erro for na mesa encostada nele.
        var isCornered = _spot.IsOnCabinet && _threat == (_spot.Row, _spot.Column);
        if (IsInside(_spot.Column + side) && !isCornered)
        {
            Cross(side);
        }
        else if (IsInside(_spot.Row + up) && !_hasFledToAnotherRow)
        {
            if (_hasJustChangedRow)
            {
                WalkTo(FarthestEnd);
                return;
            }

            _hasFledToAnotherRow = true;
            Jump(_spot with { Row = _spot.Row + up, X = Math.Clamp(_spot.X, LeftEnd, RightEnd) });
        }
        else
        {
            // Já está o mais longe possível: corre até a outra ponta da mesa.
            _desksLeft = 0;
            WalkTo(FarthestEnd);
        }
    }

    private double FarthestEnd => _spot.X < (LeftEnd + RightEnd) / 2 ? RightEnd : LeftEnd;

    private bool IsInside(int index) => index >= 0 && index < _size;

    private void Cross(int side)
    {
        if (!WalkTo(side > 0 ? RightEnd : LeftEnd))
        {
            Jump(new CatSpot(_spot.Row, _spot.Column + side, side > 0 ? LeftEnd : RightEnd));
        }
    }

    /// <returns>Se ainda não estava lá.</returns>
    private bool WalkTo(double x)
    {
        var distance = Math.Abs(x - _spot.X);
        if (distance < 0.01)
        {
            return false;
        }

        _facesLeft = x < _spot.X;
        _target = _spot with { X = x };
        Start(CatPose.Walking, distance / (PixelsPerSecond * (_isFleeing ? FleeingFactor : 1)));
        return true;
    }

    private void Jump(CatSpot target)
    {
        if (target.Column != _spot.Column)
        {
            _facesLeft = target.Column < _spot.Column;
        }

        _hasJustChangedRow = target.Row != _spot.Row;
        _target = target;
        if (_isFleeing)
        {
            _desksLeft--;
        }

        Start(CatPose.Jumping, _isFleeing ? SecondsToJumpFleeing : SecondsToJump);
    }

    private void Start(CatPose pose, double seconds)
    {
        if (pose is not (CatPose.Jumping or CatPose.Startled))
        {
            _hasJustChangedRow = false;
        }

        _pose = pose;
        _duration = seconds;
        _elapsed = 0;
    }
}
