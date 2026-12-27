using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Foreground service at $00:A1F0 through the common point loader.
/// First entry shares the command's admitted pass. A false return leaves
/// the clock at the next display edge, with NMI work owned by the caller.
/// True resumes at $A1F6 in the current pass.
/// </summary>
public interface IX2OpeningPointLoader
{
    bool Advance(SnesNtscCpuClock clock);
    bool AdmittedPass { get; }
    bool BusyNmi { get; }
    ReadOnlySpan<ushort> PendingUploads { get; }
    ReadOnlySpan<byte> PendingTiles { get; }
    bool PendingPalette { get; }
    ushort CameraY { get; }
    ushort BackgroundX { get; }
}
