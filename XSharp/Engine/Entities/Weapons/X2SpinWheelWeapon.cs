using System;
using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2SpinWheelWeapon : Weapon, INativeWeaponAttack, IX2SpinWheelTerrain
{
    [Precache]
    internal new static void Precache()
    {
        Engine.PrecacheSpinWheelArt();
        Engine.PrecacheEntityAssets<X2SpinWheelDust>();
    }
    private X2SpinWheelControl wheel = new();
    private X2ChargedSpinWheelControl charge = new();
    private EntityReference<X2SpinWheelDust> dust;
    private SnesObjectSlot weaponSlot;
    private SnesObjectSlot dustSlot;
    private long initializedFrame;

    internal void SpawnInSlot(SnesObjectPoolController slots)
    {
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(this, out weaponSlot))
                throw new InvalidOperationException("Spin Wheel slot changed during allocation.");
            Origin = weaponSlot.ApplyFractions(Origin);
        }
        Spawn();
    }

    private byte floorMaterial;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public bool Charged { get; set; }
    public Direction? InitialDirection { get; set; }
    public int FragmentNumber { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => Charged ? (byte)0x13 : (byte)0x0A;
    public override WeaponAttackIdentity AttackIdentity=>new("spin_wheel",Charged?"charged":"normal");
    public X2SpinWheelControl.State OrdinaryState => wheel.Snapshot;
    public X2ChargedSpinWheelControl.State ChargedState => charge.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => 2;
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.SpinWheelSheet; SetAnimationNames("Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter;
        if (FragmentNumber is < 0 or > 8 || FragmentNumber != 0 && !Charged) throw new InvalidOperationException("Invalid Spin Wheel fragment.");
        DefaultDirection = Direction.LEFT;
        Direction = Charged ? Direction.LEFT : InitialDirection ?? PlayerOwner.Direction;
        Layer = PlayerOwner.Layer; KillOnOffscreen = false; floorMaterial = 0;
        CheckCollisionWithWorld = !Charged; CheckCollisionWithSolidSprites = false; AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X2;
        if (Charged)
        {
            if (FragmentNumber == 0) charge.Begin(Origin, weaponSlot.FractionX, weaponSlot.FractionY);
            else charge.BeginFragment(FragmentNumber, Origin, weaponSlot.FractionX, weaponSlot.FractionY);
            if (charge.SoundRequested is { } cue) PlayCue(cue);
        }
        else wheel.Begin(Origin, Direction == Direction.RIGHT, weaponSlot.FractionX, weaponSlot.FractionY);
        Sync();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
        {
            int cx = Engine.Camera.Left.Floor(), cy = Engine.Camera.Top.Floor();
            if (Charged)
            {
                charge.Step(cx, cy, Engine.Entities.OfType<Weapon>().Count(w => w.Shooter == PlayerOwner && !w.MarkedToRemove && (w.Alive || w.Spawning)));
                if (charge.BurstRequested) Engine.EmitSpinFragments(this);
            }
            else
            {
                wheel.Step(this, cx, cy, Engine.FrameCounter);
                if (wheel.SoundRequested is { } cue) PlayCue(cue);
                UpdateDust();
            }
        }
        Sync(); if (!(Charged ? charge.Alive : wheel.Alive)) Kill();
    }
    private void Sync()
    {
        Origin = Charged ? charge.Origin : wheel.Origin;
        Velocity = Charged ? charge.Velocity : wheel.Velocity;
        if (!Charged) Direction = wheel.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Damage = (Charged ? charge.CanDamage : wheel.CanDamage) ? BaseDamage : 0;
        Visible = Charged ? charge.Visible : wheel.Visible;
        if (!Charged && Engine.FrameCounter == initializedFrame)
            Visible = (Origin.X - Engine.Camera.Left + 32) >= 0 && (Origin.X - Engine.Camera.Left + 32) < 320 &&
                (Origin.Y - Engine.Camera.Top + 16) >= 0 && (Origin.Y - Engine.Camera.Top + 16) < 256;
        SetCurrentAnimationByName("Original", Charged ? charge.Image : wheel.Image);
        Animating = false; PaletteName = BaseEngine.SpinWheelSheet;
    }
    private void PlayCue(byte cue) => Engine.PlayNativeSound(OriginalGame.X2, cue, "Spin Wheel", GetType().FullName);
    protected override Box GetHitbox() => Charged ? charge.Hitbox : wheel.Hitbox;
    // $06:B754 has distinct receiver and terrain geometry: damage half-size9,
    // terrain half-size8, and side inset8. $08:CE4C consequently tests the
    // horizontal centerline, not the entire foot band against a rising slope.
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-8, -8), (8, 8));
    protected override FixedSingle GetCollisionBoxHeadHeight() => 8;
    protected override FixedSingle GetCollisionBoxLegsHeight() => 7; // One engine pixel at native center Y after WORLD_OFFSET.
    protected internal override bool UseInclusiveWorldFloorProbes => true;
    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    // The native receiver includes the bottom/right contact edges. The generic
    // half-open touching test would discard a wheel resting exactly on a block.
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy ? !enemy.OwnsWeaponCollisionPass && CanHit(enemy) : base.CheckTouching(entity);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage); if (Charged) charge.Hit(); else wheel.Hit();
    }
    public override void Reflect() { if (Charged) charge.Hit(); else wheel.Hit(); PlayReflectionSound(); }
    protected override void DoPhysics() { }
    byte IX2SpinWheelTerrain.MaterialAt(Vector point) => Material(point);
    private byte Material(Vector point)
    {
        var layout = Engine.World.ForegroundLayout; point += Consts.WORLD_OFFSET;
        if (point.X < 0 || point.Y < 0 || point.X >= layout.Width || point.Y >= layout.Height) return 0;
        return (byte)((int)(layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE) & 127);
    }
    int IX2SpinWheelTerrain.SlopeAccelerationIndex(Vector position, short speed, bool right) => X2SpinWheelControl.SlopeClass(floorMaterial, speed, right);
    X2SpinWheelContact IX2SpinWheelTerrain.Resolve(Vector requested, Vector velocity, bool falling)
    {
        Velocity = velocity;
        var collider = WorldCollider;
        Origin += Move(collider, requested - Origin, true, !falling);
        bool floor = collider.Landed;
        floorMaterial = Material(Origin + (0, 8));
        return new(Origin, floor, collider.BlockedLeft || collider.BlockedRight, floorMaterial, requested.Y.Floor());
    }
    private void UpdateDust()
    {
        if (wheel.GroundEffectRequested && Engine.Entities.Count < Consts.MAX_ENTITIES)
        {
            // $07:85C1 attempts a small actor only on landing. A full effects
            // list must not block the wheel or defer the dust until a later frame.
            var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12) : null;
            if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
            dust = Engine.Entities.Create<X2SpinWheelDust>(new { Direction = Direction, Layer = Layer });
            if (slots != null && !slots.TryReserveUntilDeath(dust.Target, out dustSlot))
                throw new InvalidOperationException("Spin Wheel dust slot changed during allocation.");
            dust.Target.Origin = dustSlot.ApplyFractions(wheel.GroundEffectSpawnOrigin);
            dust.Target.Spawn();
        }
        if (dust?.Target is not { } current) return;
        if (wheel.GroundEffectReleaseRequested) { current.Kill(); dust = null; return; }
        if (wheel.GroundEffectSyncRequested) current.Origin = dustSlot.ApplyFractions(wheel.GroundEffectOrigin);
        current.Direction = wheel.FacingRight ? Direction.RIGHT : Direction.LEFT;
        current.DrawEnabled = wheel.GroundEffectVisible;
        if (wheel.GroundEffectAnimationRequested) current.RequestSelector(wheel.GroundEffectAnimation);
    }
    protected override void OnDeath() { dust?.Target?.Kill(); dust = null; base.OnDeath(); }
}
