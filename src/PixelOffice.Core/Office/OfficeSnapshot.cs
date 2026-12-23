namespace PixelOffice.Core.Office;

public enum DataStatus
{
    Loading,
    Ready,
    Unavailable,
}

/// <summary>Retrato imutável do escritório, lido pela thread de renderização.</summary>
public sealed record OfficeSnapshot(IReadOnlyList<Agent?> Seats, int Overflow, DataStatus Status)
{
    public static OfficeSnapshot Loading { get; } =
        new(new Agent?[SeatMap.MaxVisibleAgents], 0, DataStatus.Loading);
}
