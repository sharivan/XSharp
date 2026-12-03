namespace XSharp.Engine.Players;

/// <summary>Shared arithmetic verified in X1:82:FAD3/82:8174 and
/// X3:39:B6AD/02:D6F8. Game-specific initialization, art and ownership stay local.</summary>
internal static class CapsuleParticleMotion
{
    internal static (int YRaw, short Velocity, bool Retire) Advance(int yRaw, ushort targetY, short velocity)
    {
        bool retire = (yRaw >> 8) >= targetY;
        velocity = unchecked((short)(velocity - 0x40));
        return ((yRaw - velocity) & 0xFFFFFF, velocity, retire);
    }
}
