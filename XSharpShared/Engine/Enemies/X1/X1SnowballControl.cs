using System;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

public readonly record struct X1SnowballStep(bool HardLanding = false, bool Explode = false, bool Retired = false);
public readonly record struct X1SnowballDebris(int Slot, byte Image, short Horizontal, short Upward);

/// <summary>USA87:E037..E239. Native signed8.8 motion and ordered enemy terrain
/// probes; no generic gravity, animation timer, renderer or audio dependency.</summary>
[Serializable]
public sealed class X1SnowballControl
{
    [Serializable]
    public readonly record struct State(Vector Origin, short Horizontal, short Upward, byte Phase,
        byte GroundTick, byte GrowthStep, byte Size, byte Contact, byte Below, byte Side,
        byte Airborne, byte Gravity, byte Image, byte Remaining, bool Alive, bool Visible);
    public State Snapshot { get; private set; }
    public Vector Origin => Snapshot.Origin;
    public Vector Velocity => new(FixedSingle.FromSubpixels(Snapshot.Horizontal), FixedSingle.FromSubpixels(-Snapshot.Upward));
    public int DebrisCount => 6 + 2 * (Snapshot.GrowthStep & 3);
    public static X1TerrainCollider Collider(int size) => size switch
    {
        0 => new(0, 8, 8, 8, 8), 1 => new(0, 4, 11, 11, 8), 2 => new(0, 0, 14, 14, 8),
        _ => throw new ArgumentOutOfRangeException(nameof(size))
    };
    public void Initialize(Vector origin) => Snapshot = new(Wrap(origin), -128, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 64, 0, 3, true, false);
    public void Restore(State value)
    {
        if (value.Size > 2 || value.Phase is not (0 or 2 or 4) || value.Image / 3 != value.Size || value.Remaining is < 1 or > 5)
            throw new ArgumentException("Invalid native Snowball state.", nameof(value));
        Snapshot = value;
    }
    public void SelectSize(byte size)
    {
        _ = Collider(size);
        Snapshot = Snapshot with { Size = size, GrowthStep = size, GroundTick = 0, Image = (byte)(size * 3), Remaining = (byte)(size == 2 ? 4 : 3) };
    }
    public static bool CanInitialize(int x, int playerX) => unchecked((ushort)x) >= unchecked((ushort)playerX);

    /// <param name="dust">Allocate the small-pool helper at the supplied integer
    /// position. Failed allocation does not change motion and consumes no RNG.</param>
    public X1SnowballStep Advance(Func<X1TerrainSample, byte> sample, int cameraX, int cameraY,
        Action<Vector> dust = null, int viewportWidth = 256, int viewportHeight = 224, bool retireOffscreen = true)
    {
        ArgumentNullException.ThrowIfNull(sample);
        var s = Snapshot;
        if (!s.Alive) return default;
        if (s.Phase == 4)
        {
            Snapshot = s with { Alive = false, Visible = false };
            return new(Explode: true);
        }
        Vector previous = s.Origin;
        bool hardLanding = false, resized = false;
        if (s.GroundTick == 28)
        {
            byte growth = unchecked((byte)(s.GrowthStep + 1));
            s = s with { GroundTick = 0, GrowthStep = growth };
            if (growth is 1 or 2)
            {
                // REP21 clears carry before SBC03/07: subtract four/eight.
                s = s with { Origin = (s.Origin.X, s.Origin.Y - (growth == 1 ? 4 : 8)),
                    Size = growth, Image = (byte)(growth * 3), Remaining = (byte)(growth == 2 ? 4 : 3) };
                resized = true;
            }
        }
        if (!resized)
        {
            if (s.Phase == 0)
            {
                short vy = s.Upward;
                if (vy < 0 && unchecked((ushort)vy) < 0xF800) vy = unchecked((short)0xF840);
                vy = unchecked((short)(vy - s.Gravity));
                s = s with { Upward = vy, Origin = Move(s.Origin, s.Horizontal, vy) };
                if (vy < 0 && (s.Contact & 4) != 0)
                {
                    // The move above uses the falling velocity, before bounce.
                    short next = unchecked((ushort)vy) >= 0xFC00 ? (short)0 : (short)(-vy >> 1);
                    hardLanding = vy < -768;
                    s = s with { Phase = 2, Upward = next };
                }
            }
            else
            {
                short vx = s.Horizontal;
                if (unchecked((ushort)vx) < 0xFC00) vx = unchecked((short)0xFC18);
                vx = unchecked((short)(vx - 12));
                short vy = unchecked((short)(s.Upward - s.Gravity));
                s = s with { Horizontal = vx, Upward = vy, Origin = Move(s.Origin, vx, vy) };
                if ((s.Contact & 4) == 0) s = s with { Phase = 0 };
                else
                {
                    if (vy < 0) s = s with { Upward = 0 };
                    if ((s.GroundTick & 3) == 0) dust?.Invoke((s.Origin.X.Floor() + 16, s.Origin.Y.Floor() + 4));
                    s = s with { GroundTick = unchecked((byte)(s.GroundTick + 1)) };
                }
            }
            byte remaining = unchecked((byte)(s.Remaining - 1)), image = s.Image;
            if (remaining == 0)
            {
                image = (byte)(s.Size * 3 + (image % 3 + 1) % 3);
                remaining = (byte)(s.Size == 2 ? image % 3 == 1 ? 5 : 4 : image % 3 == 1 ? 4 : 3);
            }
            s = s with { Image = image, Remaining = remaining };
        }
        var terrain = X1EnemyTerrain.Resolve(s.Origin, unchecked((ushort)previous.X.Floor()),
            unchecked((ushort)previous.Y.Floor()), s.Upward, s.Gravity, s.Airborne, false,
            Collider(s.Size), sample, s.Below, s.Side);
        s = s with { Origin = terrain.Origin, Contact = terrain.Contact, Below = terrain.Below,
            Side = terrain.Side, Airborne = terrain.Airborne, Gravity = terrain.Gravity };
        if ((s.Contact & 2) != 0)
        {
            Snapshot = s with { Phase = 4, Visible = false };
            return new(HardLanding: hardLanding);
        }
        bool inside = unchecked((ushort)(s.Origin.X.Floor() - cameraX + 64)) < viewportWidth + 128
            && unchecked((ushort)(s.Origin.Y.Floor() - cameraY + 64)) < viewportHeight + 128;
        bool alive = !retireOffscreen || inside;
        bool visible = alive && unchecked((ushort)(s.Origin.X.Floor() - cameraX + 32)) < viewportWidth + 64
            && unchecked((ushort)(s.Origin.Y.Floor() - cameraY + 16)) < viewportHeight + 32;
        Snapshot = s with { Alive = alive, Visible = visible };
        return new(HardLanding: hardLanding, Retired: !alive);
    }

    /// <summary>RNG returns the native full accumulator, not only the stored seed.
    /// Reserve first; the source stops at the first allocation failure.</summary>
    public void EmitDebris(Func<int?> allocate, Func<ushort> random, Action<X1SnowballDebris> emit)
    {
        ArgumentNullException.ThrowIfNull(allocate); ArgumentNullException.ThrowIfNull(random); ArgumentNullException.ThrowIfNull(emit);
        for (int i = 0, count = DebrisCount; i < count; i++)
        {
            int? slot = allocate(); if (!slot.HasValue) break;
            byte image = (byte)(9 + ((random() >> 8) & 3));
            ushort bits = (ushort)(random() & 0x7FF);
            short vx = (short)(bits >> 1); if ((bits & 1) != 0) vx = (short)-vx;
            short vy = (short)((random() & 0x3FF) + 0x200);
            emit(new(slot.Value, image, vx, vy));
        }
    }
    private static Vector Move(Vector p, short vx, short vy) => Wrap(p + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)));
    private static Vector Wrap(Vector p) => new(FixedSingle.FromRawValue(unchecked((p.X.RawValue >> 8) << 8)), FixedSingle.FromRawValue(unchecked((p.Y.RawValue >> 8) << 8)));
}
