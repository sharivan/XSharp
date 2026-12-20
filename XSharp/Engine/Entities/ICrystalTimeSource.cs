using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities;

/// <summary>Room-owned crystal effects. The dispatch latch and the scanline clock are independent.</summary>
public interface ICrystalTimeSource
{
    bool HoldNextPlayerPass { get; }
    X2CrystalHunterWarpControl Distortion { get; }
}
