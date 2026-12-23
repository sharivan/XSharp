using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 USA $39:AA84, projectile $2A. All three selectors share Bit's OBJ bank.</summary>
public sealed class BitProjectile : Enemy, INativeProjectileContact
{
    private EntityReference<BitOfficer> owner;
    private NativeSpriteAnimation animation = new();
    private int cycle, timer, delay, angle, turns, presses, height, drift;
    private Keys last;
    private enum RingPhase { Form, Outward, Drop, Bounce, Capture }
    private RingPhase ring;
    public BitAttack Attack { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => SoundGame;
    public byte NativeProjectileId => 0x2A;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => false;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static void Fire(BitOfficer boss, BitAttack attack)
    {
        if (!X3BossProjectiles.TryCreate(boss.Origin, out BitProjectile shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(boss);
        shot.Attack = attack;
        shot.cycle = boss.Control.Cycle;
        shot.Direction = boss.Direction;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BitOfficer.Sheet + ".Shot";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        int sign = Direction == Direction.RIGHT ? 1 : -1;
        HitResponse = Attack == BitAttack.Dash ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (Attack != BitAttack.Dash) PlaceWithoutCollision(Origin - (0, 24));
        Velocity = Attack == BitAttack.Dash ? Vector.NULL_VECTOR : new Vector(sign * 2, Attack == BitAttack.Ring ? 2 : 0);
        angle = sign > 0 ? 8 : 24;
        delay = 20;
        timer = 4;
        turns = 30;
        InitializeHealth(Attack == BitAttack.Ring ? 16 : Attack == BitAttack.Dash ? 3 : 4);
        animation.Set(BitControl.Script, Attack switch { BitAttack.Ring => 11, BitAttack.Dash => 13, _ => 8 }, BitOfficer.Read);
        ShowPose();
    }

    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override Box GetHitbox() => Attack switch
    {
        BitAttack.Ring when ring == RingPhase.Bounce => new(-6, -8, 12, 16),
        BitAttack.Ring => new(-16, -8, 32, 16),
        BitAttack.Dash => new((Direction == Direction.RIGHT ? -17 : 17) - 14, -20, 28, 28),
        _ => new(-10, -10, 20, 20)
    };
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override void OnDeath()
    {
        if (ring == RingPhase.Capture && owner?.Target is { } boss) Engine.Player?.ReleaseCaptureIntoFall(boss);
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } boss || !boss.Control.Fighting ||
            !X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop))
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        switch (Attack)
        {
            case BitAttack.Ring:
                AdvanceRing(boss, player);
                break;
            case BitAttack.Dash:
                if (boss.Control.Phase != BitPhase.Dash) { Kill(); return; }
                PlaceWithoutCollision(boss.Origin);
                if (!CheckFirstX3Weapon() && X3BusterControl.Intersects(Hitbox, player.Hitbox)) Hurt(player, 3);
                break;
            case BitAttack.Fireball:
                AdvanceFireball(player);
                if (X3BusterControl.Intersects(Hitbox, player.Hitbox)) Hurt(player, 4);
                break;
        }
        if (MarkedToRemove) return;
        animation.Advance(0x3F0000, BitOfficer.Read);
        ShowPose();
    }

    private void AdvanceRing(BitOfficer boss, Player player)
    {
        if (cycle != boss.Control.Cycle) { Kill(); return; }
        if (ring == RingPhase.Form)
        {
            if ((animation.Flags & 128) != 0) ring = RingPhase.Outward;
            return;
        }
        if (ring == RingPhase.Capture)
        {
            if (player.CaptureOwner != boss) { Kill(); return; }
            if ((player.PhysicalKeys & ~last) != 0) presses++;
            last = player.PhysicalKeys;
            if (--timer == 0)
            {
                if (presses >= 6) { Kill(); return; }
                timer = 30;
                presses = 0;
            }
            if (height < -10 || height >= 10) drift = -drift;
            height += drift;
            PlaceWithoutCollision(player.Origin + (0, height));
            return;
        }
        if (ring == RingPhase.Drop)
        {
            if (Origin.Y >= boss.Room.Y + boss.Control.FloorY - 8)
            {
                Velocity = (-Velocity.X, 0);
                ring = RingPhase.Bounce;
                turns = 2;
            }
            else PlaceWithoutCollision(Origin + (0, 2));
            return;
        }
        PlaceWithoutCollision(Origin + (Velocity.X, 0));
        if (X3BusterControl.Intersects(Hitbox, player.Hitbox) && player.CaptureOwner == null && player.TryCapture(boss))
        {
            ring = RingPhase.Capture;
            timer = 30;
            drift = 4;
            last = player.PhysicalKeys;
            Velocity = Vector.NULL_VECTOR;
            PlaceWithoutCollision(player.Origin);
            return;
        }
        int x = (Origin.X - boss.Room.X).Floor();
        if (x > 16 && x < 240) return;
        if (ring == RingPhase.Outward) ring = RingPhase.Drop;
        else if (--turns == 0) Kill();
        else Velocity = (-Velocity.X, 0);
    }

    private void AdvanceFireball(Player player)
    {
        if (delay > 0) { delay--; return; }
        PlaceWithoutCollision(Origin + Velocity);
        if (turns == 0 || --timer != 0) return;
        timer = 4;
        turns--;
        int target = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor());
        if (target == angle)
        {
            timer = 16;
            Velocity = X3BossProjectiles.DirectionVector(angle);
        }
        else
        {
            angle = (angle + (((target - angle) & 31) <= 16 ? 1 : -1)) & 31;
            Velocity = X3BossProjectiles.DirectionVector(angle) / 2;
        }
    }
}
