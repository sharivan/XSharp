using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Agile's blade is an independent projectile. Its contacts
/// continue on the half of the visits without an object submission.</summary>
public sealed class AgileBlade : Sprite, INativeProjectileContact, IMovieActorState
{
    private EntityReference<X2HunterEncounter>? owner;
    private bool inRange;
    public AgileBladeControl Control { get; private set; } = new();
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x18;
    public byte? ShieldResponse => 0;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    public static bool Launch(X2HunterEncounter body, bool low)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) ||
            !Engine.Entities.TryCreate<AgileBlade>(out var shot)) return false;
        var blade = shot.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, blade, out var slot))
            throw new InvalidOperationException("The checked Agile projectile slot became unavailable.");
        blade.owner = Engine.Entities.GetReferenceTo(body);
        blade.NativeSlot = slot.Address;
        blade.Origin = slot.ApplyFractions(new Vector(body.Agile.X, body.Agile.Y));
        blade.Control.Launch(body.Agile.X, body.Agile.Y, body.Agile.FacingRight, low);
        blade.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Blade;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        inRange = true;
    }

    protected override void DoPhysics() { }

    protected override Box GetHitbox()
    {
        // Entity.Hitbox performs the facing transform for the sprite.
        var shape = Control.Shape;
        int x = Control.FacingRight ? -shape.OffsetX : shape.OffsetX;
        return new(x - shape.RadiusX, shape.OffsetY - shape.RadiusY, shape.RadiusX * 2, shape.RadiusY * 2);
    }

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            body.Agile.State >= AgileControl.Phase.WaitForFloor)
        {
            Kill();
            return;
        }
        var step = Control.Advance(X2HunterArt.Get(Engine, X2HunterArt.Blade), unchecked((int)ILogicClockSource.GetTick(this)), inRange);
        if (step.Retire)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Origin + new Vector(Control.X, Control.Y) - PixelOrigin);
        Velocity = new Vector(FixedSingle.FromSubpixels(Control.Horizontal), 0);
        if (step.Scan && Engine.Player is { Alive: true, Dying: false } player)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 1);
        }
        if (step.Submit)
        {
            var delta = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
            inRange = (ushort)(delta.X.Floor() + 32) < 320 && (ushort)(delta.Y.Floor() + 16) < 256;
        }
        Visible = step.Submit && inRange;
        SetCurrentAnimationByName(X2HunterArt.Original, Control.Cursor.Pose);
        Animating = false;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "projectile", dispatch = NativeProjectileId, NativeSlot, inRange,
        Control.Low, Control.Initialized, Control.Moving, Control.Receiver, Control.Cursor
    };
}
