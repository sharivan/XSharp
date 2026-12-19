using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct CannonDriverLaunch(byte Id, Vector Origin, short Horizontal);

/// <summary>Stationary heavy and light cannon controls at $03:8EC6..8FBD.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverBodyMotion : ICannonDriverProjectileOwner
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal byte HeavySelector { get; set; } = 2;
    internal byte MovementSelector
    {
        get; set;
    }
    internal byte DirectionByte
    {
        get; private set;
    }
    internal short Horizontal
    {
        get; private set;
    }
    /// <summary>The selected native control writes HP=40 during this update.</summary>
    internal bool ResetsHealth
    {
        get; private set;
    }
    internal CannonDriverDeployment Deployment { get; }
    internal byte HeavyStep
    {
        get; private set;
    }
    internal byte HeavyCount
    {
        get; private set;
    }
    internal byte HeavyTimer { get; private set; } = 1;
    internal byte LightCount
    {
        get; private set;
    }
    internal byte LightTimer { get; private set; } = 1;
    /// <summary>Native byte $35: 0/2/6 are no-ops; 4 dispatches the light weapon.</summary>
    internal byte LightSelector
    {
        get; set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal CannonDriverBodyMotion(Vector origin, Direction facing, CannonDriverDeployment deployment)
    {
        // $06:C2A0 and $06:C2A3 select different no-op entries at $03:8D90.
        LightSelector = deployment switch
        {
            CannonDriverDeployment.Stationary => 0,
            CannonDriverDeployment.AlternateStationary => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(deployment), "Only stationary deployments use the active controller.")
        };
        Origin = origin;
        Facing = facing;
        Deployment = deployment;
        Set(0);
    }

    /// <summary>Allocation is explicit: failed allocation consumes the attempt timer but emits no cue or count.</summary>
    internal void Advance(Func<CannonDriverLaunch, bool> allocate, Action<byte> sound, byte tick = 0, Vector player = default)
    {
        ResetsHealth = false;
        if (HeavySelector is not (2 or 4 or 6))
            throw new InvalidOperationException("Invalid active Cannon Driver heavy selector.");
        if (HeavySelector is 4 or 6)
            ResetsHealth = true;
        else
            switch (HeavyStep)
            {
                case 0:
                    ResetsHealth = true;
                    HeavyCount = 0;
                    HeavyTimer = 20;
                    Set(0);
                    HeavyStep = 2;
                    break;
                case 2:
                    if (HeavyCount < 6)
                    {
                        Set(14);
                        HeavyStep = 4;
                    }
                    break;
                case 4:
                    if ((Animation.Flags & 64) != 0)
                    {
                        int y = (Animation.Flags & 1) != 0 ? -9 : -21;
                        // $1E is independent of the resource facing bit. The movement
                        // control updates it after firing, for the following update.
                        if (HeavyCount < 6 && allocate(new(1, Origin.RoundToFloor() + (DirectionByte == 0 ? -30 : 30, y), (short) (DirectionByte == 0 ? -640 : 640))))
                        {
                            HeavyCount++;
                            sound(0x24);
                        }
                        else
                        {
                            Set(0);
                            HeavyStep = 2;
                        }
                    }
                    break;
                default:
                    throw new InvalidOperationException("Invalid Cannon Driver heavy control step.");
            }
        // Table $8D90 belongs to $35. Table $8D98 belongs to $36, whose
        // stationary entry is a no-op. Neither stationary deployment enables light fire.
        if (LightSelector is not (0 or 2 or 4 or 6))
            throw new InvalidOperationException("Invalid Cannon Driver light selector.");
        if (LightSelector == 4 && LightCount < 3 && --LightTimer == 0 && allocate(new(2, Origin.RoundToFloor() + (-8, -40), 0)))
        {
            LightCount++;
            LightTimer = 10;
            sound(1);
        }
        if (MovementSelector is not (0 or 2))
            throw new InvalidOperationException("Invalid Cannon Driver movement selector.");
        if (MovementSelector == 2)
        {
            // $03:8FC1 samples unsigned integer X only once per 64 native ticks.
            if ((tick & 63) == 0)
            {
                bool right = unchecked((ushort) Origin.X.Floor()) < unchecked((ushort) player.X.Floor());
                DirectionByte = right ? (byte) 1 : (byte) 0;
                Facing = right ? Direction.RIGHT : Direction.LEFT;
                Horizontal = (short) (right ? 256 : -256);
            }
            // $00:D9E3 adds signed 8.8 velocity to the 24-bit coordinate.
            Origin = (FixedSingle.FromRawValue(unchecked(((Origin.X.RawValue >> 8) + Horizontal) << 8)), Origin.Y);
        }
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }

    /// <summary>Native cleanup decrements the owner's live-projectile count, not a lifetime shot count.</summary>
    internal void ReleaseProjectile(byte id)
    {
        if (id == 1)
            HeavyCount = unchecked((byte) (HeavyCount - 1));
        else if (id == 2)
            LightCount = unchecked((byte) (LightCount - 1));
        else
            throw new ArgumentOutOfRangeException(nameof(id));
    }
    void ICannonDriverProjectileOwner.ReleaseProjectile(byte id)
    {
        ReleaseProjectile(id);
    }

    private void Set(int selector)
    {
        var data = CannonDriver.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
}
