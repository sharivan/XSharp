using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum RockBackdrop { Empty, Cavern }

/// <summary>X3 $34. The intact rock is terrain. Priority $0C submits no sprite.</summary>
public sealed class HangingRock : Enemy, IX3WeaponTarget
{
    public RockBackdrop Backdrop { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    bool IX3WeaponTarget.Submitted => X3ProjectileSlots.InDrawWindow(Origin);

    private int remaining;
    private int step;

    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<GansekiCarrierRock>();
        Engine.CallPrecacheAction<FallingRock>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = nameof(GansekiCarrierRock);
        SetAnimationNames("Rock");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = false;
        ContactDamage = 0;
        Health = 5;
        remaining = step = 0;
    }

    protected override Box GetHitbox() => new(-23, -18, 46, 36);
    protected override void DoPhysics() { }

    // $06:E6FF, receiver 08. Only the field activates the support, never its ground bolts.
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (remaining == 0 && damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0x12 })
        {
            remaining = 64;
            KillOnOffscreen = false;
            damage = 1;
            return true;
        }
        if (remaining == 0 && damage > 0 && attacker is Weapon weapon &&
            attacker is not INativeWeaponAttack { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 8 or 12 or 17 or 21 or 30 })
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (remaining == 0 && step == 4)
        {
            Unplace();
            Kill();
            return;
        }
        if (remaining == 0)
        {
            if (X3ProjectileSlots.InDrawWindow(Origin)) CheckOriginalWeapons();
            return;
        }

        // $3C:AA92. A full projectile bank skips the falling body only.
        if (remaining == 58 && X3ProjectileSlots.TryCreate<FallingRock>(Origin, out var rock))
        {
            rock.Backdrop = Backdrop;
            rock.Spawn();
        }
        if ((remaining & 7) == 0)
        {
            int dy = step == 4 ? 0 : 16 - step * 16;
            for (int dx = -16; dx <= 16; dx += 16)
                Engine.EmitX3SmallExplosion(PixelOrigin + (dx, dy), nameof(HangingRock));
            if ((remaining & 15) == 0)
            {
                int map = Backdrop == RockBackdrop.Empty ? 0 : step == 3 ? 0x2C : 0x2D;
                PatchRow(PixelOrigin + (-16, dy), map, map, map);
                step++;
            }
        }
        remaining--;
    }

    internal static void PatchRow(Vector start, int left, int middle, int right)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 7) return;
        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < 3; i++)
        {
            var position = start + (16 * i, 0);
            if (layout.GetSceneFrom(position) != null)
                layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", i == 0 ? left : i == 1 ? middle : right));
        }
    }
}

/// <summary>Projectile $17. Terrain contact arms a final movement update before the landing patch.</summary>
public sealed class FallingRock : Enemy, IEnemyProjectile
{
    public RockBackdrop Backdrop { get; set; }
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    private bool landed, retiring;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<GansekiCarrierRock>();

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(GansekiCarrierRock);
        SetAnimationNames("Rock");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        landed = retiring = false;
    }

    protected override Box GetHitbox() => new(-16, -20, 32, 40);
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        Velocity += (0, FixedSingle.FromSubpixels(64));
        if (!landed)
        {
            var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, Velocity, GetHitbox(), 0);
            Origin = hit.Position;
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
            landed = hit.Flags != 0;
            if (Origin.Y >= Engine.World.ForegroundLayout.Height)
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        Origin += Velocity;
        bool cavern = Backdrop == RockBackdrop.Cavern;
        HangingRock.PatchRow(PixelOrigin + (-16, -32), cavern ? 0x37 : 0x26, cavern ? 0x0E : 0x19, cavern ? 0x38 : 0x27);
        HangingRock.PatchRow(PixelOrigin + (-16, -16), 0x10, 0x11, 0x12);
        HangingRock.PatchRow(PixelOrigin + (-16, 0), cavern ? 0x39 : 0x28, cavern ? 0x14 : 0x1E, cavern ? 0x3A : 0x29);
        RockFragment.Emit(this);
        X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }
}

public sealed class RockFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $02:E514 is shared by the carried rock and the three independent placements.
    internal static bool Blink(Sprite rock, int remaining)
    {
        if ((remaining & 31) == 0) Emit(rock, randomOrientation: true);
        int period = remaining >= 32 ? 2 : remaining >= 16 ? 4 : 8;
        return remaining % period == 0 && X3ProjectileSlots.InDrawWindow(rock.Origin);
    }

    internal static void Emit(Sprite source, bool randomOrientation = false) =>
        EmitPieces<RockFragment>(source, [0, 1, 2, 3, 0, 1, 2, 3], randomOrientation);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // The sheet stores the first two fragments flipped in both axes.
        if (CurrentAnimation?.CurrentFrame < 2)
        {
            Direction = Direction.Oposite();
            UpsideDown = !UpsideDown;
        }
    }
}
