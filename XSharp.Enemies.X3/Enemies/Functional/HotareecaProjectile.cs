using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile $30, $3D:FCEA..FF1D. Uses Hotareeca's shared assembly.</summary>
public sealed class HotareecaProjectile : ContentEnemy, INativeProjectileContact
{
    // $3D:FD5E and $3D:FDA7
    public override bool IgnoresTriadThunderField => true;

    internal static string ShotPalette => Hotareeca.Data.Key + ".Shot";
    public override EnemyDefinition Definition => Hotareeca.Data;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => 0;
    public override bool UsesGenericController => false;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public override int ControllerAge => elapsed;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x30;
    public EntityReference<Hotareeca> Owner { get; set; }
    public bool Homing { get; set; }
    internal bool OwnerDefeated { get; set; }

    private int elapsed, heading, steeringTime;
    private bool cruising, drifting, retiring;

    [Precache]
    internal static void Precache()
    {
        // The owner prepares the sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        Layer = 1;
        PaletteName = ShotPalette;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        elapsed = heading = 0;
        steeringTime = 60;
        cruising = drifting = retiring = false;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = true;
        ContactDamage = Homing ? 2 : 3;
        Health = Homing ? 1 : 2;
        Velocity = LaunchVelocity;
        ShowShot(Homing ? 22 : 24);
    }

    private void ShowShot(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-5, -5, 10, 10);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DropItems() { }
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        elapsed++;
        if (OwnerDefeated)
        {
            Impact();
            return;
        }
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }

        if (Homing && !cruising)
        {
            // $3D:FE24 moves before the two-update steering check and ignores terrain.
            Origin += Velocity;
            if (--steeringTime < 0)
                cruising = true;
            else if ((steeringTime & 1) == 0 && Engine.Player is { } player)
                Steer(Hotareeca.Aim(Origin, player.Origin));
            Submit();
            return;
        }

        if (Homing)
            SetSpeed(2);
        else if (!drifting)
            Velocity += (0, FixedSingle.FromSubpixels(64));

        Vector destination = Origin + Velocity;
        if (!Homing && Velocity.Y > FixedSingle.FromSubpixels(336))
        {
            // $3D:FEF8 stops gravity at terminal descent, then bleeds horizontal speed.
            drifting = true;
            if (Velocity.X != 0)
                Velocity += (FixedSingle.FromSubpixels(Velocity.X > 0 ? -16 : 16), 0);
        }
        // Both variants use $06:F391 and set +2F, disabling the floor lookahead.
        var terrain = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, destination,
            GetCollisionBox(), 0, risingOnEqualY: Velocity.Y < 0, floorLookahead: 0);
        Origin = terrain.Position;
        if (terrain.Flags != 0)
            Impact();
        else
            Submit();
    }

    private void Submit()
    {
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        // $3D:FDE3 reads the submission flag for ballistic fire only.
        // Guided fire at $3D:FE0C can leave the window and steer back.
        if (!Visible)
        {
            if (!Homing && (CameraEventSlotAddress != 0 || KillOnOffscreen))
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (!retiring && !MarkedToRemove) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private void Steer(int target)
    {
        if (target == heading)
        {
            SetSpeed(2);
            steeringTime = 0;
        }
        else
        {
            // $02:E11F takes the shorter path with a positive step at an exact half-turn.
            int distance = (target - heading) & 31;
            heading = (heading + (distance > 16 ? -1 : 1)) & 31;
            SetSpeed(1);
        }

        int angle = heading & 30;
        Direction = angle is >= 2 and < 16 ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = angle is >= 10 and < 24;
        ShowShot((angle & 15) switch { 0 => 22, 8 => 19, _ => 20 });
    }

    private void SetSpeed(int scale)
    {
        Velocity = new Vector(FixedSingle.FromSubpixels(scale * Component(heading)),
            FixedSingle.FromSubpixels(-scale * Component(heading + 8)));
    }

    private static int Component(int heading)
    {
        // First quadrant of the signed X3 vector table at $06:E18E.
        ReadOnlySpan<int> speeds = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int index = heading & 15;
        int value = speeds[index <= 8 ? index : 16 - index];
        return (heading & 16) == 0 ? value : -value;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle)) Impact();
    }

    protected override bool OnBreak()
    {
        if (CameraEventSlotAddress == 0) return base.OnBreak();
        Impact();
        return false;
    }

    private void Impact()
    {
        if (retiring || MarkedToRemove) return;
        // Both variants emit the blast now and decrement the live count
        // on the next dispatch ($3D:FE79).
        HitResponse = HitResponse.IGNORE;
        OnExplode();
        X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }
}
