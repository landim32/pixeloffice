using PixelOffice.Core.Office;

namespace PixelOffice.Art;

/// <summary>Pessoa que está entrando ou saindo.</summary>
/// <param name="Offset">Distância da cadeira, em lugares; negativa à esquerda.</param>
/// <param name="Seated">De 0, em pé ou sob a mesa, a 1, sentado.</param>
/// <param name="FromBelow">Se sobe e desce por baixo da mesa, em vez de caminhar.</param>
internal readonly record struct Mover(
    Agent Agent,
    int Seat,
    double Offset,
    double Seated,
    bool FacesLeft,
    double Abduction = 0,
    bool FromBelow = false);
