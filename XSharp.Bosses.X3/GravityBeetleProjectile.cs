using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Bosses.X3;

/// <summary>One X3 $1318 slot. Projectile $22 dispatches to capture, orb or field.</summary>
public sealed partial class GravityBeetleProjectile : Enemy, INativeProjectileContact
{
    private EntityReference<GravityBeetle> owner;
    private Body.ShotKind kind;
    private Vector launchOrigin, launchVelocity;
    private bool launchRight;

    public GravityBeetle? Owner => owner?.Target;
    public Body.Projectile Shot => new(kind, launchOrigin, launchVelocity, true);
    public GravityBeetleOrbControl? Orb { get; private set; }
    public GravityBeetleFieldControl? Field { get; private set; }

    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x22;
    // $13:F949 selects +$11 = $2B ($6B mirrored) and leaves +$12 at zero.
    // The projectile pool's controller order breaks ties within this list.
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 5;
    public bool ExcludeFromShieldScan => kind is Body.ShotKind.DashContact or Body.ShotKind.Field;
    public byte? ShieldResponse => 2; // Orb +$28 stays constant through both growth steps.
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<GravityBeetleFieldEffect>();

    internal void Launch(GravityBeetle body, Body.Projectile shot)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        kind = shot.Kind;
        launchOrigin = Origin = shot.Origin;
        launchVelocity = shot.Velocity;
        launchRight = body.Control.FacingRight;
        if (kind == Body.ShotKind.Field)
        {
            Field = new();
            Field.Initialize(shot, launchRight);
        }
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        if (!GravityBeetleAtlas.Available) return;
        SpriteSheetName = GravityBeetleAtlas.Sheet;
        PaletteName = GravityBeetleAtlas.ShotPalette;
        SetAnimationNames("Orb", "Field");
        InitialAnimationName = "Orb";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0; // Each controller owns its player pass.
        InitializeHealth(Field?.Health ?? 2);
        if (GravityBeetleAtlas.Available && kind != Body.ShotKind.DashContact)
            SetCurrentAnimationByName(Field == null ? "Orb" : "Field", 0);
        Visible = Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (kind == Body.ShotKind.DashContact) OnCarrySpawn();
    }

    protected override void OnDeath()
    {
        if (kind == Body.ShotKind.DashContact) ReleaseCarry();
        base.OnDeath();
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }

    protected override Box GetHitbox()
    {
        if (kind == Body.ShotKind.DashContact) return new(-20, -18, 40, 36);
        if (Field != null)
        {
            var hit = Field.Hitbox;
            var box = hit.Origin + new Box(-hit.HalfWidth, -hit.HalfHeight,
                hit.HalfWidth * 2, hit.HalfHeight * 2) - Field.Origin;
            return Direction == DefaultDirection ? box : box.Mirror(Vector.NULL_VECTOR);
        }
        int r = Orb?.Radius ?? 4;
        return new(-r, -r, r * 2, r * 2);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var body = Owner;
        if (body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }

        bool defeated = body.Exploding || body.Control.State == Body.Phase.Defeated;
        if (kind == Body.ShotKind.DashContact)
        {
            if (defeated) Kill();
            // $08:A607 initializes the capture. Motion starts on the following dispatch.
            else if (FrameCounter != 0) AdvanceCarry();
        }
        else if (Field != null)
            AdvanceField(body, defeated);
        else
            AdvanceOrb(defeated);
    }

    private void AdvanceOrb(bool defeated)
    {
        if (Orb == null)
        {
            // $08:A62C does not move, test terrain or contact the player.
            Orb = new(launchOrigin, launchVelocity, launchRight);
        }
        else
        {
            Orb.Advance(Engine.WorldCameraLeftTop, ProbeOrb, defeated);
            PlayCue(Orb.Cue);
            if (Orb.Retired)
            {
                if (Orb.Explode)
                {
                    PlayCue(0x23);
                    if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                        Engine.SpawnExplosion(Orb.Origin, ExplosionEffectSound.NONE, OriginalGame.X3);
                }
                Kill();
                return;
            }
        }
        Present(Orb.Origin, Orb.Velocity, Orb.FacingRight, Orb.Frame, Orb.Visible);
        // $08:A6E6 uses current visibility even on the last active dispatch.
        if (Orb.Visible) TouchPlayer(Orb.ContactDamage);
    }

    private void AdvanceField(GravityBeetle body, bool defeated)
    {
        bool affectsPlayer = !defeated && Field.State == GravityBeetleFieldControl.Phase.Anchored;
        var result = Field.Advance(new(Engine.WorldCameraLeftTop, defeated), ProbeField);
        PlayCue(result.Cue);
        if (!Field.Active)
        {
            Kill();
            return;
        }
        if (result.SpawnEffect) GravityBeetleFieldEffect.TryStart(body, Field.Center);
        Present(Field.Origin, Field.Velocity, Field.Right, Field.Frame, Field.Visible);
        if (affectsPlayer)
            Engine.AfterPlayerMotion(result.CheckPlayer ? PullAndTouch : Pull);
    }

    private void PullAndTouch(Player player)
    {
        Pull(player);
        TouchPlayer(Field.Damage);
    }

    // $04:DBC6 uses the completed player sweep. Only the later $04:CB31
    // tests the field's previous visibility. Keep the velocity untouched.
    private static void Pull(Player player)
    {
        if (player.Dying || player.GodMode || player.NoClip) return;
        // Boarding requests $AC at $03:A149. The player dispatches action $2C.
        int state = player.MountedVehicle != null ? 0x2C :
            player.WallJumpingToLeft || player.WallJumpingToRight ? 0x10 :
            player.WallSliding ? 0x12 : player.IsGroundArmFiring ? 0x4A : 0;
        var dy = GravityBeetleFieldControl.Displacement(new(default, PlayerHealth: player.Health.Floor(),
            PlayerState: state, Grounded: player.Landed, Ceiling: player.BlockedUp));
        if (dy != 0) player.Origin += (0, dy);
    }

    private void Present(Vector origin, Vector velocity, bool right, int frame, bool visible)
    {
        PlaceWithoutCollision(origin);
        Velocity = velocity;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        if (CurrentAnimation != null) CurrentAnimation.CurrentFrame = frame;
        Visible = visible;
    }

    private void TouchPlayer(int damage)
    {
        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false, MarkedToRemove: false, GodMode: false, NoClip: false })
            return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox))
            Hurt(victim, damage);
    }

    internal static void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(OriginalGame.X3, command, "Gravity Beetle projectile",
                typeof(GravityBeetleProjectile).FullName, command == 0x23 ? "Common" : GravityBeetle.Overlay);
    }

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private static GravityBeetleOrbControl.Contact ProbeOrb(Vector proposed, Vector velocity, int radius)
    {
        var hit = GravityBeetleTerrain.ResolveOrb(proposed, velocity, radius, MaterialAt);
        return new(hit.Position, hit.Flags);
    }

    private GravityBeetleTerrain.Contact ProbeField(Vector proposed) =>
        GravityBeetleTerrain.ResolveField(proposed, Field.Velocity, MaterialAt);
}
