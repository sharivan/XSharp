using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Subtype 0, $03:8D9C..8EC5. Scene activation and native terrain are host inputs.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverIntroMotion : ICannonDriverProjectileOwner
{
    internal Vector Origin
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal byte HeavyTimer { get; private set; } = 1;
    internal byte HeavyCount
    {
        get; private set;
    }
    internal short Horizontal
    {
        get; private set;
    }
    internal short Upward
    {
        get; private set;
    }
    internal byte Gravity
    {
        get; private set;
    }
    internal bool InitializesHealthAndCollider
    {
        get; private set;
    }
    internal bool ClearsResourceFlags
    {
        get; private set;
    }
    internal bool RequestsShake
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal CannonDriverIntroMotion(Vector origin)
    {
        Origin = origin;
        Set(0);
    }

    /// <summary>Reviewed C2B0 terrain path; scene/allocator/RNG inputs remain external.</summary>
    internal void AdvanceOnTerrain(byte tick, bool sceneActivated, Func<byte, bool> allocatePiece,
        Func<bool> allocateAmbient, Func<ushort> random, Action<Vector> ambient, Action<Vector> burst,
        Func<Vector, byte> terrain, Func<CannonDriverLaunch, bool> allocateShot, Action<byte> sound,
        bool facingRight = false, bool airborne = false)
    {
        var previous = Origin;
        Advance(tick, sceneActivated, allocatePiece, allocateAmbient, random, ambient, burst, moved =>
        {
            var result = CannonDriverIntroTerrain.Resolve(previous, moved, Upward, facingRight, airborne, terrain);
            Origin = result.Origin;
            return (result.Contact & 4) != 0 ? Origin.Y : null;
        }, allocateShot, sound);
    }

    internal void Advance(byte tick, bool sceneActivated, Func<byte, bool> allocatePiece,
        Func<bool> allocateAmbient, Func<ushort> random, Action<Vector> ambient, Action<Vector> burst,
        Func<Vector, FixedSingle?> floorOriginY, Func<CannonDriverLaunch, bool> allocateShot, Action<byte> sound)
    {
        InitializesHealthAndCollider = ClearsResourceFlags = RequestsShake = false;
        switch (Step)
        {
            case 0:
                InitializesHealthAndCollider = true;
                Step = 2;
                break;
            case 2:
                // The native source tests $1F53 for nonzero. Its producer belongs
                // to the level context; do not replace this with distance-to-X.
                if (sceneActivated)
                {
                    ClearsResourceFlags = true;
                    Timer = 0;
                    Step = 4;
                }
                break;
            case 4:
                do
                {
                    allocatePiece((byte) (0x8B + Timer));
                    Timer++;
                } while (Timer < 8);
                Horizontal = Upward = 512;
                Gravity = 64;
                Timer = 0;
                Set(1);
                Step = 6;
                break;
            case 6:
                CannonDriverEffects.Ambient(Origin, tick, allocateAmbient, random, ambient);
                CannonDriverEffects.Burst(Origin, tick, random, burst, sound);
                Upward = unchecked((short) (Upward - Gravity));
                Origin = (FixedSingle.FromRawValue(unchecked(((Origin.X.RawValue >> 8) + Horizontal) << 8)),
                    FixedSingle.FromRawValue(unchecked(((Origin.Y.RawValue >> 8) - Upward) << 8)));
                var floor = floorOriginY(Origin);
                if (floor.HasValue)
                {
                    Origin = (Origin.X, floor.Value);
                    Horizontal = Upward = 0;
                    Gravity = 0;
                    RequestsShake = true;
                    Timer = 120;
                    Step = 8;
                }
                break;
            case 8:
                CannonDriverEffects.Ambient(Origin, tick, allocateAmbient, random, ambient);
                if (--Timer == 0)
                {
                    HeavyTimer = 45;
                    Step = 10;
                }
                break;
            case 10:
                CannonDriverEffects.Ambient(Origin, tick, allocateAmbient, random, ambient);
                if (HeavyCount != 1 && --HeavyTimer == 0 && allocateShot(new(1, Origin.RoundToFloor() + (-32, -15), -640)))
                {
                    HeavyCount++;
                    HeavyTimer = 45;
                    Set(2);
                    sound(0x24);
                }
                else if ((Animation.Flags & 128) != 0)
                    Set(1);
                break;
            default:
                throw new InvalidOperationException("Invalid Cannon Driver introductory control step.");
        }
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }

    internal void ReleaseHeavyProjectile()
    {
        HeavyCount = unchecked((byte) (HeavyCount - 1));
    }

    void ICannonDriverProjectileOwner.ReleaseProjectile(byte id)
    {
        if (id != 1)
            throw new ArgumentOutOfRangeException(nameof(id));
        ReleaseHeavyProjectile();
    }
    private void Set(int selector)
    {
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
}
