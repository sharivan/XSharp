using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$02:DD9F. The emitter and this projectile use different slot banks.</summary>
internal sealed class X2LavaProjectile : Enemy, INativeProjectileContact
{
    private static readonly int[] horizontalSpeeds = [-512, -256, 128, 256, -640, -384, 256, 256];
    private SnesObjectSlot slot;
    private int sequence, elapsed;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x0F;
    public override byte? OriginalObjectPalette => 6;
    public override int ControllerPriority => slot.Address == 0 ? 0 : -100 + (slot.Address - 0x1318) / 64;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    internal static void Emit(X2LavaVent vent)
    {
        IX2ProjectileSlotSource pool = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!pool.HasFreeProjectileSlot || !Engine.Entities.TryCreate<X2LavaProjectile>(out var reference)) return;
        var shot = reference.Target;
        if (!pool.ReserveProjectile(shot, out shot.slot))
            throw new InvalidOperationException("Checked lava projectile slot is no longer available.");
        shot.Origin = shot.slot.ApplyFractions(vent.Origin.RoundToFloor());
        shot.Layer = vent.Layer;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(X2LavaVent.Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = X2LavaVent.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 2;
        ContactDamage = 1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (sequence == 0)
        {
            int horizontal = horizontalSpeeds[Engine.RNG.NextValue() >> 1 & 7];
            // $02:DDE8 caps all eight upward candidates at $0100.
            Engine.RNG.NextValue();
            sequence = 1 + (Engine.RNG.NextValue() & 1);
            Velocity = (FixedSingle.FromSubpixels(horizontal), -1);
            Show(true);
            return;
        }

        if (Origin.Y.Floor() >= 1664)
        {
            Kill();
            return;
        }
        elapsed++;
        Velocity += (0, FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        if (Velocity.Y > 2) Velocity = (Velocity.X, 2);
        long tick = ILogicClockSource.GetTick(this);
        if ((tick & 31) == 0) OfferChip();
        Show((tick & 1) != 0);
    }

    private void OfferChip()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || !Engine.Entities.TryCreate<X2EnemyDebris>(out var reference)) return;
        var chip = reference.Target;
        if (!pool.TryAllocate(chip.Index, out var record))
            throw new InvalidOperationException("Checked lava debris slot is no longer available.");
        chip.AssignNativeSlot(record);
        chip.FragmentSubtype = (byte)(0x60 + (Engine.RNG.NextValue() & 3));
        chip.Origin = Origin.RoundToFloor();
        chip.Layer = Layer;
        chip.Spawn();
    }

    private void Show(bool requested)
    {
        if (CurrentAnimation != null)
        {
            SetCurrentAnimationByName("Original", sequence == 1 ? 3 + (elapsed / 6 & 1) : 5);
            Animating = false;
        }
        Visible = requested && X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        DiskBoy08.NativeDamage(attacker, 0x06F40A) is byte amount && amount < 128
            ? (FixedSingle)amount : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, NativeWeaponIndex: 7 }) return;
        if (damage > 0)
        {
            OnExplode();
            Kill();
        }
    }
}
