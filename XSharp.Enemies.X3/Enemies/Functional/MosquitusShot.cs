using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The three floor hazards reserve a cell only in their setup
/// pass. A failed allocation consumes neither a cell nor a turn delay.</summary>
public sealed class MosquitusShot : Enemy, INativeProjectileContact, ICaptureActionPolicy
{
    internal const string Sheet = "X3.Mosquitus.Hazard";
    private EntityReference<Mosquitus> body;
    private MosquitusAttack kind;
    private int index;
    private bool started, right;
    private Keys previous;
    private Vector anchor;
    public MosquitusShotControl Control { get; private set; } = new();
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x28;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => kind == MosquitusAttack.Returning ? (byte)4 : (byte)5;
    protected override byte? OriginalObjectQueue => kind switch
    {
        MosquitusAttack.Returning => 6,
        MosquitusAttack.Drop => 4,
        _ => 2
    };
    bool ICaptureActionPolicy.AllowsPlayerActions => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void OnExplode() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => Control.Region;

    [Precache]
    internal static void Precache() { }

    internal static void Allocate(Mosquitus owner, MosquitusAttack attack)
    {
        if (!X3ProjectileSlots.TryCreate<MosquitusShot>(owner.PixelOrigin, out var shot)) return;
        shot.body = Engine.Entities.GetReferenceTo(owner);
        shot.Layer = owner.Layer;
        shot.right = owner.Control.FacingRight;
        shot.kind = attack;
        shot.index = owner.Control.Cell;
        shot.anchor = attack == MosquitusAttack.Returning ? owner.PixelOrigin : owner.Control.CellCenter;
        shot.SpriteSheetName = shot.PaletteName = attack == MosquitusAttack.Returning ? Mosquitus.Sheet : Sheet;
        shot.Spawn();
    }

    private void LaunchDrops()
    {
        for (int i = 3; i >= 0; i--)
        {
            if (!X3ProjectileSlots.TryCreate<MosquitusShot>(PixelOrigin, out var shot)) continue;
            shot.body = body;
            shot.Layer = Layer;
            shot.kind = MosquitusAttack.Drop;
            shot.index = i;
            shot.anchor = PixelOrigin;
            shot.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = KillOnOffscreen = Animating = started = false;
        CanGoOutOfMapBounds = true;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        Control = new();
        previous = Engine.Player?.PhysicalKeys ?? Keys.NONE;
        Direction = kind == MosquitusAttack.Returning && right ? Direction.RIGHT : Direction.LEFT;
        Health = kind == MosquitusAttack.Returning ? 8 : kind == MosquitusAttack.Drop ? 2 : 4;
    }

    private (Vector, int) Resolve(Vector position, Vector delta)
    {
        var contact = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout,
            position - delta, delta, Control.Region, 4);
        return (contact.Position, contact.Flags);
    }

    private bool Capture(Vector position)
    {
        var player = Engine.Player;
        return player is { Landed: true } &&
            X3BusterControl.Intersects(Control.Region + position.RoundToFloor(), player.Hitbox) &&
            player.TryCapture(this);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Control.Retiring || body?.Target is not { Alive: true, MarkedToRemove: false } owner ||
            owner.Control.Phase == MosquitusPhase.Defeat || Engine.Player is not { } player)
        {
            Kill();
            return;
        }
        bool pressed = (player.PhysicalKeys & ~previous & Keys.MOVEMENT_KEYS) != 0;
        previous = player.PhysicalKeys;
        if (!started)
        {
            started = true;
            if (kind == MosquitusAttack.Drop)
                Control.StartDrop(anchor, Origin - PixelOrigin, index, (byte)Engine.RNG.NextValue(), Mosquitus.Read);
            else
            {
                bool returning = kind == MosquitusAttack.Returning;
                int interval = returning ? owner.Control.NextTurnDelay() : 0;
                Control.Start(anchor, Origin - PixelOrigin, kind, right, interval, owner.Control.LastType, Mosquitus.Read);
                if (!returning) owner.Control.SetCell(index, 0);
            }
        }
        else if (kind == MosquitusAttack.Returning)
        {
            if (Control.Fly(player.PixelOrigin, owner.PixelOrigin, Resolve, _ => false,
                point => X3BusterControl.Intersects(Control.Region + point.RoundToFloor(), owner.Hitbox), Mosquitus.Read))
                owner.Control.Returned();
        }
        else if (kind == MosquitusAttack.Drop)
        {
            bool held = Control.Holding;
            Control.AdvanceDrop(pressed, Resolve, Capture, player.Origin, Mosquitus.Read);
            if (Control.Holding)
                player.SetCapturedPose(this, Control.HeldPlayer + (player.Origin - player.PixelOrigin), false, true);
            else if (held) player.ReleaseCapture(this);
        }
        else
        {
            Control.AdvanceCell(Mosquitus.Read);
            if (Control.CreateDrops) LaunchDrops();
            if (Control.Restore) owner.Control.SetCell(index, (byte)Control.CellType);
        }

        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        ContactDamage = Control.Damage;
        CheckTouchingEntities = Control.Touching;
        if (CheckTouchingEntities && ContactDamage > 0) X3EnemyContact.CheckPlayer(this, Hitbox);
        Visible = Control.Submitted && X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCapture(this);
        base.OnDeath();
    }
}
