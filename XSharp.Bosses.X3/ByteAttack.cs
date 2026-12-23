using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 USA $05:B333. The magnet and both invisible player carriers share projectile $1F.</summary>
public sealed class ByteAttack : Enemy, INativeProjectileContact
{
    private EntityReference<ByteOfficer> owner;
    private NativeSpriteAnimation animation = new();
    private int timer;
    public ByteAction Action { get; private set; }
    public bool Attached => timer > 0 && Action == ByteAction.Magnet;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => SoundGame;
    public byte NativeProjectileId => 0x1F;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static void Fire(ByteOfficer boss, Player player, ByteAction action)
    {
        bool magnet = action == ByteAction.Magnet;
        if (!magnet && (player.GodMode || player.NoClip || player.Dying)) return;
        Vector at = magnet ? boss.Origin + (boss.Control.Right ? 28 : -28, -2) : player.Origin;
        if (!X3BossProjectiles.TryCreate(at, out ByteAttack shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(boss);
        shot.Action = action;
        shot.Spawn();
        shot.Direction = boss.Direction;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = ByteOfficer.Sheet + ".Shot";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        HitResponse = HitResponse.IGNORE;
        Visible = Action == ByteAction.Magnet;
        int sign = Direction == Direction.RIGHT ? 1 : -1;
        if (Visible)
        {
            Velocity = (4 * sign, 0);
            animation.Set(ByteControl.Script, 11, ByteOfficer.Read);
            SetCurrentAnimationByName("Original", animation.Frame);
        }
        else
        {
            Velocity = Action == ByteAction.Lift ? (0, -8) : (sign * 6, 0);
        }
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Action == ByteAction.Magnet) return;
        // TryCapture requires a live owner. OnSpawn still runs in the pending list.
        var player = Engine.Player;
        if (Action == ByteAction.Slam && player.CaptureOwner is ByteAttack lift && lift.owner?.Target == owner.Target)
            player.ReleaseCaptureIntoFall(lift);
        if (!player.TryCapture(this)) { Kill(); return; }
        PlaceWithoutCollision(player.Origin);
    }

    protected override Box GetHitbox() => Action == ByteAction.Magnet ? new(-8, -8, 16, 16) : new(-16, -16, 32, 32);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } boss || !boss.Control.Fighting ||
            Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }
        if (Action == ByteAction.Magnet) UpdateMagnet(boss, player);
        else UpdateCarrier(boss, player);
    }

    private void UpdateMagnet(ByteOfficer boss, Player player)
    {
        bool right = Direction == Direction.RIGHT;
        if (!Attached)
        {
            PlaceWithoutCollision(Origin + Velocity);
            int x = (Origin.X - boss.Room.X).Floor();
            if (right ? x >= 248 : x <= 8)
            {
                PlaceWithoutCollision((boss.Room.X + (right ? 248 : 8), Origin.Y));
                Velocity = Vector.NULL_VECTOR;
                timer = 0x1E0;
                animation.Set(ByteControl.Script, 12, ByteOfficer.Read);
            }
        }
        else if (--timer == 0 || boss.Control.Phase == BytePhase.Impact)
        {
            Kill();
            return;
        }
        else if (!player.IsCaptured && !player.NoClip && !player.InputLocked && player.MountedVehicle == null)
        {
            int delta = ByteControl.Repulsion(right, (player.Origin.X - boss.Room.X).Floor(), player.X3LogicCounter);
            if (delta != 0) player.Origin += (delta, 0);
        }
        animation.Advance(0x3F0000, ByteOfficer.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    private void UpdateCarrier(ByteOfficer boss, Player player)
    {
        if (player.CaptureOwner != this || player.GodMode || player.NoClip) { Kill(); return; }
        if (timer > 0)
        {
            if (--timer == 0) Kill();
            return;
        }
        bool lift = Action == ByteAction.Lift;
        if (lift) Velocity += (0, FixedSingle.FromSubpixels(16));
        var next = Origin + Velocity;
        var probe = next + (lift ? (0, -16) : (Velocity.X > 0 ? 16 : -16, 0));
        var local = probe - boss.Room;
        bool hit = local.Y < 0 || local.Y >= 224 || local.X < 0 || local.X >= 256 ||
            Engine.World.ForegroundLayout.GetMapFrom(probe)?.CollisionData.IsSolidBlock() == true;
        if (!hit)
        {
            PlaceWithoutCollision(next);
            player.SetCapturedPose(this, Origin, false, false, Velocity);
            return;
        }
        player.DamageCaptured(this, 2);
        Velocity = Vector.NULL_VECTOR;
        player.SetCapturedPose(this, Origin, false, false, Velocity);
        if (lift) timer = 20;
        else Kill();
    }
}
