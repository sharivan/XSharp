using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed class VoltKurageilShot : Enemy, INativeProjectileContact
{
    private EntityReference<VoltKurageil> owner;
    private bool rightPort;
    private NativeSpriteAnimation returningAnimation = new();
    public KurageilShotControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x1A;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => Control.Kind == KurageilShot.Spiral;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static bool Fire(VoltKurageil boss, Vector origin, KurageilShot kind, int index, int aim)
    {
        if (!X3BossProjectiles.TryCreate(origin, out VoltKurageilShot shot)) return false;
        shot.owner = Engine.Entities.GetReferenceTo(boss);
        shot.rightPort = boss.Control.Port is KurageilPort.UpperRight or KurageilPort.LowerRight;
        if (kind == KurageilShot.Returning)
            aim = BlastHornetControl.Aim(origin + (shot.rightPort ? 62 : -60, -16), Engine.Player.Origin);
        shot.Control = new();
        shot.Control.Start(kind, shot.rightPort, origin, index, aim);
        shot.Origin = shot.Control.Origin;
        shot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = VoltKurageil.Parts;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Direction = Control.Kind == KurageilShot.Returning ? (rightPort ? Direction.LEFT : Direction.RIGHT)
            : rightPort ? Direction.RIGHT : Direction.LEFT;
        ContactDamage = Control.Kind switch { KurageilShot.Homing => 4, KurageilShot.Spiral => 8, _ => 6 };
        InitializeHealth(Control.Kind == KurageilShot.Homing ? 1 : 6);
        HitResponse = Control.Kind == KurageilShot.Spiral ? HitResponse.IGNORE : HitResponse.ACCEPT;
        Velocity = Control.Velocity;
        if (Control.Kind == KurageilShot.Returning)
            returningAnimation.Set(VoltKurageilControl.LowerScript, 1, VoltKurageil.Read);
        SetCurrentAnimationByName("Original", Control.Pose);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => Control.Kind switch
    {
        KurageilShot.Homing => new(-6, -6, 12, 12),
        KurageilShot.Spiral => new(-5, -5, 10, 10),
        _ => new(-10, -10, 20, 20)
    };
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Control.Fighting: true } boss ||
            Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }
        Control.Advance(player.Origin, player.X3LogicCounter,
            static p => Engine.World.ForegroundLayout.GetMapFrom(p + Consts.WORLD_OFFSET)?.CollisionData.IsSolid() != false);
        if (Control.Done || Control.Kind == KurageilShot.Homing &&
            !X3ProjectileWindow.Contains(Control.Origin, Engine.WorldCameraLeftTop))
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        if (Control.Kind == KurageilShot.Returning)
        {
            if (Control.Timer == 40)
                returningAnimation.Set(VoltKurageilControl.LowerScript, 1, VoltKurageil.Read);
            else if (Control.Timer == 0)
                returningAnimation.Advance(0x3F0000, VoltKurageil.Read);
            CurrentAnimation.CurrentFrame = 19 + returningAnimation.Frame;
        }
        else CurrentAnimation.CurrentFrame = Control.Pose;
        if (Control.Kind != KurageilShot.Spiral && CheckFirstX3Weapon()) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }

    protected override void OnDeath()
    {
        if (Control.Kind == KurageilShot.Returning) owner?.Target?.NotifyReturn();
        base.OnDeath();
    }
}
