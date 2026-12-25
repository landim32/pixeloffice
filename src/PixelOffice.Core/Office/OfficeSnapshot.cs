namespace PixelOffice.Core.Office;

public enum DataStatus
{
    Loading,
    Ready,
    Unavailable,

    /// <summary>Nenhuma ferramenta está ativada.</summary>
    Disabled,
}

/// <summary>Retrato imutável do escritório, lido pela thread de renderização.</summary>
/// <param name="Seats">Lugares, uma fileira após a outra.</param>
/// <param name="Size">Quantidade de fileiras e de colunas.</param>
public sealed record OfficeSnapshot(IReadOnlyList<Agent?> Seats, int Size, DataStatus Status)
{
    public static OfficeSnapshot Loading { get; } =
        new(new Agent?[SeatMap.MinSize * SeatMap.MinSize], SeatMap.MinSize, DataStatus.Loading);
}
