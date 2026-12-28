namespace PixelOffice.Art;

/// <summary>Uma pessoa que foi embora há pouco.</summary>
/// <param name="Row">Fileira do lugar que ela deixou.</param>
/// <param name="Column">Coluna do lugar que ela deixou.</param>
/// <param name="Seconds">Segundos desde o início da saída.</param>
internal readonly record struct Departure(int Row, int Column, double Seconds);
