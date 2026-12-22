using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.TunnelRhinoControl;
using Contact = XSharp.Bosses.X3.TunnelRhinoContact;

namespace XSharp.Bosses.X3;

public sealed class TunnelRhinoDrill : Enemy, INativeProjectileContact
{
    private EntityReference<TunnelRhino> owner;
    public TunnelRhino? Owner => owner?.Target;
    public Drill Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x26;
    public bool ExcludeFromShieldScan => Control?.Kind == DrillKind.Carry;
    public byte? ShieldResponse => Control?.Kind is DrillKind.Line or DrillKind.Spread ? (byte)0x0D : null;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { } // The body owns the shared sheet.

    internal static void Launch(TunnelRhino body, Drill control)
    {
        if (!X3BossProjectiles.TryCreate(control.Origin, out TunnelRhinoDrill shot)) return;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Control = control;
        control.Origin = shot.Origin;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = TunnelRhino.Sheet;
        PaletteName = TunnelRhino.DrillPalette;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = Animating = false;
        SetCurrentAnimationByName("Body", Control.Pose);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Control == null ? default : Contact.DrillHitbox(Control);
    protected override Box GetCollisionBox() => Control == null ? default : Contact.DrillCollisionBox(Control);

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false, Exploding: false } body)
        {
            Kill();
            return;
        }

        // $08:ABEF and $08:AD51 check weapons and the player against
        // the previous $0E before $02:D636 submits the new position.
        bool submitted = Visible;
        bool initialized = Control.Initialized;
        var effect = Control.Tick(new()
        {
            ProbeTerrain = static drill => TunnelRhinoTerrain.ResolveDrill(drill, TunnelRhino.MaterialAt),
            ResolveHit = ScanWeapons,
            Offscreen = !submitted
        });
        if (Control.PulseRequested) body.PlayCue(0x73);
        if (effect == DrillEffect.Release)
        {
            // $08:AE02 frees the body reservation now. $08:AE15 clears
            // the projectile slot on the following dispatch.
            body.Control.NotifyDrillRemoved();
        }
        else if (Control.Removed)
        {
            Kill();
            return;
        }

        var player = Engine.Player;
        if (effect == DrillEffect.MovePlayer && player is { Alive: true, Dying: false, GodMode: false, NoClip: false })
        {
            // $08:AD22 moves only the integer position. The drill does not own input.
            player.Origin = Control.Origin.RoundToFloor() + (player.Origin - player.Origin.RoundToFloor());
        }
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        // The release handler returns to the common submission tail. A
        // receding camera pulse can admit the last pose again for one tick.
        if ((!Control.Initialized && effect != DrillEffect.Release) || Control.Kind == DrillKind.Carry) return;
        if (!initialized) InitializeHealth(Control.Health);
        CurrentAnimation.CurrentFrame = Control.Pose;
        ContactDamage = Control.ContactDamage;
        Visible = X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (!submitted || Control.Removed) return;
        var victim = player.MountedVehicle ?? player;
        if (!player.IsCaptured && X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }

    // $0D has no positive damage responses.
    private bool ScanWeapons(Drill drill)
    {
        PlaceWithoutCollision(drill.Origin);
        HitResponse = HitResponse.ACCEPT;
        try { X3BossProjectiles.OfferFirstShot(this); }
        finally { HitResponse = HitResponse.IGNORE; }
        return false;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (attacker is Weapon weapon)
        {
            if (TunnelRhino.Column(attacker) is byte column && Contact.Response(0x0D, column) == Contact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }
}
