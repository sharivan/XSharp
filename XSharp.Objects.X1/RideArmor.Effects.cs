using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

internal enum RideArmorEmission : byte
{
    None, StartDash, Dash, RecoilDust, Board,
    Land = 11, Jump = 12, Hit = 13
}

public sealed partial class RideArmor
{
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte dashDustCount;

    private void EmitVehicleEffects()
    {
        switch (Control.Emission)
        {
            case RideArmorEmission.Board:
                RideArmorEffect.Emit(this, RideArmorEmission.Land);
                break;
            case RideArmorEmission.Land:
                // $83:82F3 visits $CD41 before $CD6C. Even a single
                // remaining record belongs to the trail, with no RNG draw.
                RideArmorEffect.Emit(this, RideArmorEmission.Land);
                RideArmorDust.EmitPair(this);
                break;
            case RideArmorEmission.Hit:
                dashDustCount = 0; // $83:88F1
                RideArmorEffect.Emit(this, RideArmorEmission.Hit);
                break;
            case RideArmorEmission.Jump:
                RideArmorEffect.Emit(this, RideArmorEmission.Jump);
                break;
            case RideArmorEmission.StartDash:
                dashDustCount = 0; // $83:83D3
                goto case RideArmorEmission.Dash;
            case RideArmorEmission.Dash:
                TryCenteredDust(Origin);
                break;
            case RideArmorEmission.RecoilDust:
                // $83:892F samples after $82:820B integrates the recoil
                // and gravity, before terrain correction. +1C is cleared
                // on every grounded recoil visit.
                TryCenteredDust(Origin + (FixedSingle.FromSubpixels(Control.MovementX),
                    FixedSingle.FromSubpixels(RideArmorControl.Gravity)));
                break;
        }
    }

    private void TryCenteredDust(Vector position)
    {
        // $83:CDB3 samples the gameplay clock and increments +31 only
        // when the new record was admitted. A failed attempt can retry.
        if (dashDustCount < 4 && (Engine.Player?.X1LogicPhase ?? (int)(Engine.FrameCounter & 3)) == 0 &&
            RideArmorDust.EmitCentered(this, position))
            dashDustCount++;
    }
}

public sealed partial class RideArmorDust
{
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT; // $81:F00C clears the flip for $09/00.
    }

    private static bool InMud(Vector position)
    {
        var layout = Engine.World.ForegroundLayout;
        return layout.GetMapFrom(position + (0, 34))?.CollisionData == CollisionData.MUD ||
            layout.GetMapFrom(position + (0, 16))?.CollisionData == CollisionData.MUD;
    }

    internal static bool EmitCentered(RideArmor armor, Vector position)
    {
        position = position.RoundToFloor();
        return !InMud(position) &&
            Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is int slot &&
            TryEmit(armor, position + (0, 32), slot);
    }

    private static bool TryEmit(Sprite armor, Vector position, int slot)
    {
        // $83:CD7C and $CDCD write only the pixel words. Applying an
        // Origin initializer during OnPostSpawn would erase both fractions.
        RideArmorDust dust = Engine.Entities.Create<RideArmorDust>();
        if (dust == null) return false;
        dust.Origin = position;
        dust.Layer = armor.Layer;
        dust.NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
        return true;
    }

    protected override void OnDeath()
    {
        // $81:F001 writes +1E as a byte. Both old speeds and +1F survive.
        if (RideArmorEffect.OwnedRecord(Index) is { } pool)
        {
            pool.WriteRetainedWord(Index, 0x0A, 9);
            if (Alive)
            {
                pool.WriteRetainedByte(Index, 0x11, 0x24);
                pool.WriteRetainedByte(Index, 0x12, 0xFF);
                pool.WriteRetainedByte(Index, 0x13, (byte)Remaining);
                pool.WriteRetainedWord(Index, 0x14, (ushort)Cursor);
                pool.WriteRetainedWord(Index, 0x16, (ushort)(0x17 | (Image | 0x80) << 8));
                pool.WriteRetainedByte(Index, 0x18, 0);
                pool.WriteRetainedByte(Index, 0x1E, 0x78);
            }
        }
        base.OnDeath();
    }
}

/// <summary>Stationary landing trail ($10/0B) and body followers ($2C/0C, $2C/0D).
/// The two assemblies select the same $AF:C2CE table. Their used images are
/// already present in the vehicle atlas, independent of enemy content.</summary>
public sealed class RideArmorEffect : Sprite, IX1SmallPoolEffect, IX1VehicleTiming, IMovieActorState
{
    private const ushort VehicleRecord = 0x0E18;
    private EntityReference<RideArmor> source;
    private int age;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public int NativeSlot { get; private set; }
    public int Selector { get; private set; }
    private bool Attached => Selector != 11;
    private byte Sheet => Attached ? (byte)0x4F : (byte)0x4A;
    protected override byte? OriginalObjectQueue => 0;
    private int Duration => Attached ? 2 : 4;
    private int Step => age / Duration;
    public int Image => Selector switch
    {
        11 => 29 + System.Math.Min(Step, 4),
        12 => 34,
        _ => 35 + System.Math.Min(Step, 9) % 5
    };
    public int Remaining => Duration - age % Duration;
    public int Cursor => (Selector switch { 11 => 0xC3D1, 12 => 0xC3E5, _ => 0xC3ED }) + 3 * Step;
    public int Flags => age == (Selector == 12 ? 2 : 20) ? 0x80 : 0;

    // $83:CD18 links only the followers. A stationary landing keeps
    // the prior owner's +$0C, even when its coordinates match the armor.
    object IMovieActorState.DescribeMovieActor() => new
    {
        parameter = Selector, source = Attached ? VehicleRecord : (ushort?)null,
        Sheet, Image, Remaining, Cursor, Flags
    };

    void IX1VehicleTiming.Measure(ref X1VehicleMainWork work, int x, int y)
    {
        if (Selector == 13 && age > 0)
            work.DamageFlash(Image, x, Visible);
    }

    internal static ContentObjectSlotPool? OwnedRecord(int owner)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1) return null;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
        return pool.TryGetOwnedSlot(owner, out _) ? pool : null;
    }

    internal static void Emit(RideArmor armor, RideArmorEmission emission)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        RideArmorEffect effect = Engine.Entities.Create<RideArmorEffect>();
        if (effect == null) return;
        effect.source = Engine.Entities.GetReferenceTo(armor);
        effect.NativeSlot = slot;
        effect.Selector = (int)emission;
        effect.Layer = armor.Layer;
        effect.Origin = armor.Origin.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(effect, slot);
        // $83:CD18 writes a parent address, leaving the previous integer
        // position in place until $83:FA16 runs on the second dispatch.
        if (effect.Attached && OwnedRecord(effect.Index) is { } pool)
            effect.Origin += new Vector(pool.ReadRetainedWord(effect.Index, 5), pool.ReadRetainedWord(effect.Index, 8))
                - effect.Origin.RoundToFloor();
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RideArmor.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = Visible = false;
        if (source?.Target is { } armor)
        {
            Direction = armor.Direction;
            PaletteName = armor.PaletteName;
            // $83:F9FA loads $49 directly. $82:EDA5 resolves it through
            // $86:DD4D for the landing trail. Both keep armor facing.
            if (X1ObjectSlotResources.TryGetVehicleEffect(Engine, out byte tile, out byte flags) &&
                OwnedRecord(Index) is { } pool && pool.ReadRetainedByte(Index, 1) == 0)
            {
                if (Direction == Direction.RIGHT) flags |= 0x40;
                pool.WriteRetainedByte(Index, 0x11, flags);
                pool.WriteRetainedByte(Index, 0x18, tile);
            }
        }
        CurrentAnimation.CurrentFrame = Image;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (Attached)
        {
            if (source?.Target is not { Alive: true, MarkedToRemove: false } armor)
            {
                Kill();
                return;
            }
            Origin += armor.Origin.RoundToFloor() - Origin.RoundToFloor();
        }
        // $83:FA26 and $82:EDE6 test the previous marker. The marker
        // cell itself is submitted once and retained through removal.
        if (Flags != 0)
        {
            Kill();
            return;
        }
        age++;
        CurrentAnimation.CurrentFrame = Image;
        Visible = InX1Viewport();
    }

    protected override void OnDeath()
    {
        if (OwnedRecord(Index) is { } pool)
        {
            pool.WriteRetainedWord(Index, 0x0A, (ushort)((Attached ? 0x2C : 0x10) | Selector << 8));
            if (Attached)
                pool.WriteRetainedWord(Index, 0x0C, VehicleRecord);
            if (Alive)
            {
                pool.WriteRetainedByte(Index, 0x12, 0);
                pool.WriteRetainedByte(Index, 0x13, (byte)Remaining);
                pool.WriteRetainedWord(Index, 0x14, (ushort)Cursor);
                pool.WriteRetainedWord(Index, 0x16, (ushort)(Sheet | (Image | 0x80) << 8));
            }
        }
        base.OnDeath();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
