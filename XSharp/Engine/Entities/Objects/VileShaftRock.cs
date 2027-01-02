using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X3 $3F:EFBB. The fixed generator and its falling rocks share the eight projectile records.</summary>
internal sealed class VileShaftRock : Enemy, INativeProjectileContact
{
    private static ReadOnlySpan<byte> Delays => [30, 45, 60, 90];
    private static ReadOnlySpan<byte> Images => [4, 5, 7, 5, 4, 6, 4, 5];
    private static ReadOnlySpan<byte> Columns => [80, 93, 106, 119, 132, 145, 158, 171];

    private EntityReference<VileLift> lift;
    private bool samePass, retiring, quiet, weaponHit;
    internal bool Generator { get; private set; }
    internal int Delay { get; private set; }
    internal int Image { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x16;
    public bool ExcludeFromShieldScan => Generator;
    public byte? ShieldResponse => (byte)(Generator ? 1 : 3);
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override BombReaction ParasiticBombReaction => BombReaction.Seek;
    protected override bool UsesSingleHitFlash => false;
    public override bool InitializeInCurrentUpdate => samePass;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override byte? OriginalObjectPalette => 4;
    public override byte? OriginalObjectPriority => 2;
    protected override byte? OriginalObjectQueue => 4;

    [Precache]
    internal new static void Precache() => Engine.PrecacheEntityAssets<VileRockFragment>();

    internal static void RequestGenerator(VileLift parent, Vector home)
    {
        if (!TryAllocate(parent, home, out var source)) return;
        source.Generator = true;
        source.Spawn();
    }

    private static bool TryAllocate(VileLift parent, Vector origin, out VileShaftRock shot)
    {
        shot = null;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(Engine);
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VileShaftRock>(out var reference))
            return false;
        shot = reference.Target;
        shot.lift = Engine.Entities.GetReferenceTo(parent);
        shot.Origin = origin;
        pool?.ReserveX3Projectile(shot);
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        KillOnOffscreen = MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(X3CrawfishFloorFragment);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = false;
        Invincible = Generator;
        ContactDamage = Generator ? 0 : 1;
        Health = 3;
        Delay = 1;
        if (samePass) InitializeRock();
    }

    private void InitializeRock()
    {
        Velocity = (0, 4);
        Image = Images[(Engine.RNG.NextValue() >> 8) & 7];
        SetCurrentAnimationByName("Original", Image - 4);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Generator ? Box.EMPTY_BOX : new(-8, -8, 16, 16);

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            if (!quiet) VileRockFragment.Emit(this);
            if (weaponHit) Engine.EmitX3SmallExplosion(Origin, nameof(VileShaftRock));
            Kill();
            return;
        }
        if (lift?.Target is not { Alive: true, MarkedToRemove: false } parent)
        {
            Kill();
            return;
        }
        if (FrameCounter == 0 && !samePass)
        {
            if (!Generator) InitializeRock();
            return;
        }
        if (Generator)
        {
            if (--Delay == 0) Generate(parent);
            return;
        }

        // $3F:F08E submits before moving. Leaving the window selects
        // mode 4/4, which skips the four small-effect requests.
        var camera = Engine.Camera;
        if (!X3WeaponArea.Contains(Origin, Engine.WorldCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32))
        {
            quiet = true;
            Visible = false;
            Retire();
            return;
        }
        Visible = CheckTouchingEntities = true;
        Vector before = Origin;
        Origin += Velocity;
        if (Engine.Player is { Alive: true, Dying: false, MarkedToRemove: false } player)
        {
            var victim = player.MountedVehicle ?? player;
            if (victim.Alive && !victim.MarkedToRemove && (victim != player || player.CheckTouchingEntities) &&
                X3BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, ContactDamage);
        }
        if (retiring) return;
        CheckFirstX3Weapon();
        if (retiring || WeaponHoldsActor) return;
        if (System.Math.Abs(parent.Origin.X.Floor() - Origin.X.Floor()) < 48 &&
            System.Math.Abs(parent.Origin.Y.Floor() - 48 - Origin.Y.Floor()) < 3)
        {
            Retire();
            return;
        }
        var terrain = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, before, Velocity, GetHitbox(), 0);
        Origin = terrain.Position;
        if ((terrain.Flags & 0x7F) != 0) Retire();
    }

    private void Generate(VileLift parent)
    {
        Delay = 1;
        if (Engine.Player is not { } player ||
            player.Origin.X.Floor() - Origin.X.Floor() is < -80 or >= 80 ||
            Origin.Y.Floor() - player.Origin.Y.Floor() is < 96 or >= 672)
            return;

        // $3F:F0C9 only draws a column after reservation. The cooldown
        // draw follows even on exhaustion. A later slot can initialize
        // this visit, an earlier slot waits for the next projectile pass.
        var spawn = new Vector(Engine.WorldCameraLeftTop.X.Floor(), player.Origin.Y.Floor() - 128);
        if (TryAllocate(parent, spawn, out var rock))
        {
            rock.Origin += (Columns[Engine.RNG.NextValue() & 7], 0);
            rock.samePass = CameraEventSlotAddress == 0 || rock.CameraEventSlotAddress > CameraEventSlotAddress;
            rock.Spawn();
        }
        Delay = Delays[(Engine.RNG.NextValue() >> 8) & 3];
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } attack)
        {
            byte response = X3BusterDamageData.Receiver03[attack.NativeWeaponIndex];
            return response == 0x82 ? 0 : response;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle)) Retire();
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        // $3F:F0B7 also removes the rock when the drill leaves one HP.
        weaponHit = true;
        Retire();
    }

    protected override bool OnBreak()
    {
        Retire();
        return false;
    }

    private void Retire()
    {
        retiring = Invincible = true;
        CheckTouchingEntities = false;
        ContactDamage = 0;
    }
}

internal sealed class VileRockFragment : X3WeaponFragment
{
    [Precache] internal new static void Precache() { }
    protected override string Sheet => nameof(X3CrawfishFloorFragment);
    protected override int Image => Selector < 4 ? Selector + 2 : Selector - 4;
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette => 4;
    public override byte? OriginalObjectPriority => 2;

    internal static void Emit(VileShaftRock rock)
    {
        ReadOnlySpan<byte> selectors = [2, 3, 6, 7];
        foreach (var selector in selectors)
        {
            if (!SnesObjectPoolController.TryGetEffectPool(Engine, 0x1818, 32, 40, out var pool)
                || !Engine.Entities.TryCreate<VileRockFragment>(out var reference)) break;
            var piece = reference.Target;
            if (pool != null)
            {
                if (!pool.TryAllocate(piece.Index, out var slot))
                    throw new InvalidOperationException("Rock fragment slot changed during allocation.");
                piece.NativeSlot = slot;
            }
            piece.Selector = selector;
            piece.AlternateSlot = (selector & 1) != 0;
            piece.Origin = piece.NativeSlot.ApplyFractions(rock.Origin);
            piece.Layer = rock.Layer;
            piece.InitialDirection = Direction.LEFT;
            piece.Spawn();
        }
    }
}
