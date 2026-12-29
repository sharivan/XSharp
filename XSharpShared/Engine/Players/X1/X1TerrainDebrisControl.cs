using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

public readonly record struct X1TerrainDebrisEmission(int Stage, byte Variant, Vector Origin, short Vx, short Vy);

/// <summary>USA X1 terrain actor2B ($83:F945). No renderer, audio, ROM or host dependency.</summary>
[Serializable]
public sealed class X1TerrainDebrisControl
{
    private byte stage;
    private int x, y;
    private short vx, vy;
    public bool Alive
    {
        get; private set;
    }
    public bool Visible
    {
        get; private set;
    }
    public byte Variant
    {
        get; private set;
    }
    public byte Parity { get; private set;
    }
    public byte Tick { get; private set;
    }
    public byte Sheet => X1TerrainDebrisData.Get(Variant).Sheet;
    private X1TerrainDebrisData.Animation Animation => X1TerrainDebrisData.Script(Sheet, X1TerrainDebrisData.Get(Variant).Selector);
    public byte Image => Animation.Image;
    public byte Remaining { get; private set;
    }
    public ushort Script => Animation.Address;
    public byte Flags => Animation.Flags;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public int AtlasCell => Variant == 0 ? 0 : stage == 2 ? 1 + Variant - 0x2E : 5 + (stage - 3) * 4 + Variant - 0x32;

    /// <summary>Call only after reserving a free slot. Failed allocation consumes no RNG.</summary>
    public static X1TerrainDebrisEmission Emit(int stage, bool boots, bool right, Vector player, Func<ushort> random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if (stage < 0 || stage >= 13)
            throw new ArgumentOutOfRangeException(nameof(stage));
        byte sub = X1TerrainDebrisData.Variants[stage * 4 + (random() & 3)];
        short sx = X1TerrainDebrisData.Vx[(random() & 12) >> 2], sy = X1TerrainDebrisData.Vy[(random() & 12) >> 2];
        return new(stage, sub, new Vector(player.X.Floor() + (right ? 1 : -1) * (boots ? 16 : 8), player.Y.Floor() + (boots ? 8 : -19)), sx, sy);
    }

    /// <param name="origin">Complete native position, including any explicitly retained slot fractions.</param>
    public void Initialize(int sourceStage, byte sub, int slot, Vector origin, short velocityX, short velocityY)
    {
        if (slot < 0 || slot >= 31)
            throw new ArgumentOutOfRangeException(nameof(slot));
        if (sourceStage < 0 || sourceStage >= 13 || !X1TerrainDebrisData.Variants.AsSpan(sourceStage * 4, 4).Contains(sub))
            throw new ArgumentException("Fragment variant does not belong to the source stage.");
        InitializeCore(sourceStage, sub, slot, origin, velocityX, velocityY);
    }
    /// <summary>Snowball emits the same actor2B with variants48..4B. Its caller
    /// chooses slot capacity; use Image, rather than the terrain-only AtlasCell.</summary>
    public void InitializeSnowball(byte size, int slot, Vector origin, short velocityX, short velocityY)
    {
        if(size>3 || slot<0)throw new ArgumentOutOfRangeException(nameof(size));
        InitializeCore(7,(byte)(0x4B-size),slot,origin,velocityX,velocityY);
    }
    // $88:9B12 walks the selector list backwards. A failed allocation
    // ends the burst before either random value is consumed.
    public static X1TerrainDebrisEmission EmitMineCart(int index, Vector cart, Func<ushort> random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException(nameof(index));
        return new(3, X1TerrainDebrisData.CartVariants[7 - index], cart.RoundToFloor(),
            X1TerrainDebrisData.CartVx[(random() & 6) >> 1], X1TerrainDebrisData.CartVy[(random() & 6) >> 1]);
    }

    // $87:BFE5 supplies actor $2B with a different assembly and gravity from
    // ordinary stage-four armor fragments. Only call after securing the slot.
    public static X1TerrainDebrisEmission EmitPillar(int index, Vector pillar, Func<ushort> random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if ((uint)index >= 5) throw new ArgumentOutOfRangeException(nameof(index));
        return new(4, X1TerrainDebrisData.PillarVariants[4 - index], pillar.RoundToFloor() + (0, -37),
            X1TerrainDebrisData.PillarVx[(random() & 6) >> 1], X1TerrainDebrisData.PillarVy[(random() & 6) >> 1]);
    }

    public void InitializePillar(byte variant, int slot, Vector origin, short velocityX, short velocityY)
    {
        if (variant is < 0x36 or > 0x38) throw new ArgumentOutOfRangeException(nameof(variant));
        if (slot < 0) throw new ArgumentOutOfRangeException(nameof(slot));
        InitializeCore(4, variant, slot, origin, velocityX, velocityY);
    }

    // $83:BEC3 selects one row before trying any of its four effects.
    // Columns allocate in descending order with no additional random draw.
    public static X1TerrainDebrisEmission CaveFragment(int row, int column, Vector center)
    {
        if ((uint)row >= 4) throw new ArgumentOutOfRangeException(nameof(row));
        if ((uint)column >= 4) throw new ArgumentOutOfRangeException(nameof(column));
        int index = 4 * row + column;
        return new(2, (byte)(4 + ((row + column) & 3)), center.RoundToFloor(),
            X1TerrainDebrisData.CaveVx[index], X1TerrainDebrisData.CaveVy[index]);
    }

    public void InitializeCave(byte variant, int slot, Vector origin, short velocityX, short velocityY)
    {
        if (variant is < 4 or > 7) throw new ArgumentOutOfRangeException(nameof(variant));
        if (slot < 0) throw new ArgumentOutOfRangeException(nameof(slot));
        InitializeCore(2, variant, slot, origin, velocityX, velocityY);
    }

    // $87:FC92 chooses the subtype after each successful allocation.
    // $83:F984 draws both velocities later, on the fragment's own turn.
    public void InitializeBarrier(byte variant, int slot, Vector origin, Func<ushort> random)
    {
        if (variant is < 0xC4 or > 0xC7)
            throw new ArgumentOutOfRangeException(nameof(variant));
        if (slot < 0)
            throw new ArgumentOutOfRangeException(nameof(slot));
        ArgumentNullException.ThrowIfNull(random);
        short vx = X1TerrainDebrisData.BarrierVx[(random() & 14) >> 1];
        short vy = X1TerrainDebrisData.BarrierVy[(random() & 14) >> 1];
        InitializeCore(2, variant, slot, origin, vx, vy);
    }

    public void InitializeMineCart(byte variant, int slot, Vector origin, short velocityX, short velocityY)
    {
        if (variant > 3) throw new ArgumentOutOfRangeException(nameof(variant));
        if ((uint)slot >= 31) throw new ArgumentOutOfRangeException(nameof(slot));
        InitializeCore(3, variant, slot, origin, velocityX, velocityY);
    }

    // $87:EE1C consumes these five fields only after a successful
    // small-slot search. The caller retains the chosen slot's fractions.
    public static X1TerrainDebrisEmission EmitCapsuleWall(int index, Vector source)
    {
        if ((uint)index >= 20) throw new ArgumentOutOfRangeException(nameof(index));
        return new(9, X1TerrainDebrisData.WallVariants[index],
            source.RoundToFloor() + (X1TerrainDebrisData.WallDx[index], X1TerrainDebrisData.WallDy[index]),
            X1TerrainDebrisData.WallVx[index], X1TerrainDebrisData.WallVy[index]);
    }

    public void InitializeCapsuleWall(byte variant, int slot, Vector origin, short velocityX, short velocityY)
    {
        if (variant is < 0x67 or > 0x6B) throw new ArgumentOutOfRangeException(nameof(variant));
        if (slot < 0) throw new ArgumentOutOfRangeException(nameof(slot));
        InitializeCore(9, variant, slot, origin, velocityX, velocityY);
    }

    private void InitializeCore(int sourceStage, byte sub, int slot, Vector origin, short velocityX, short velocityY)
    {
        _ = X1TerrainDebrisData.Get(sub);
        stage = (byte) sourceStage;
        Variant = sub;
        Parity = (byte) ((slot & 1) * 32);
        x = Wrap(origin.X.RawValue >> 8);
        y = Wrap(origin.Y.RawValue >> 8);
        vx = velocityX;
        vy = velocityY;
        Tick = 0;
        Remaining = Animation.Duration;
        Alive = true;
        Visible = false;
    }
    public void Advance(int cameraX, int cameraY)
    {
        Visible = false;
        if (!Alive)
            return;
        Tick = unchecked((byte) (Tick + 1));
        // Native bounds are tested before movement, with unsigned 16-bit wrap.
        if (unchecked((ushort) ((x >> 8) - cameraX + 64)) >= 384 || unchecked((ushort) ((y >> 8) - cameraY + 64)) >= 352)
        {
            Alive = false;
            return;
        }
        // $83:BEF3, $87:E225, $87:BFE5 and $88:9B35 supply $40. Armor fragments use $30.
        bool heavy = Variant is >= 4 and <= 7 or >= 0x36 and <= 0x38 or >= 0x48 and <= 0x4B or >= 0x67 and <= 0x6B || stage == 3 && Variant <= 3;
        vy = unchecked((short) (vy - (heavy ? 0x40 : 0x30)));
        x = Wrap(x + vx);
        y = Wrap(y - vy);
        if (--Remaining == 0)
            Remaining = Animation.Duration;
        Visible = (Tick & 1) != (Parity >> 5) && unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 && unchecked((ushort) ((y >> 8) - cameraY + 16)) < 256;
    }
    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
