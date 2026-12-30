using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Collision = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Bosses.X3;

/// <summary>$07:F71E. The damage band and lower solid have independent
/// lifetimes. Both sample the effective camera limits, not the viewport.</summary>
[XSharp.Serialization.Serializable]
public sealed class DopplerSurfaceControl
{
    public int Action { get; private set; }
    public int Timer { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool Submitted { get; private set; }
    public Vector Center => (X, Y);

    // A true result requests $04:CB31 on this visit. It sees the previous
    // submission bit but the current position, including the last decrement.
    public bool Advance(bool solid, int left, int top, int playerX, Vector camera)
    {
        if (Action == 4) return false;
        X = (left + 128) & 65535;
        if (Action == 0)
        {
            Action = 2;
            Y = (top + (solid ? 240 : 444)) & 65535;
            Timer = solid ? 0 : 248;
            return false;
        }

        if (Timer > 0)
        {
            Timer--;
            Y = (Y - 1) & 65535;
        }
        else Y = (top + (solid ? 240 : 196)) & 65535;
        if ((playerX & 65535) >= 0x900)
        {
            Action = 4;
            return false;
        }

        bool scan = Submitted;
        Submitted = !solid && ((X - camera.X.Floor() + 32) & 65535) < 320 &&
            ((Y - camera.Y.Floor() + 32) & 65535) < 288;
        return scan;
    }

    // $07:F821 resolves the old rectangle first. Only the rider gets
    // the integer movement of the new rectangle at $04:C07F.
    public static Collision.BodyResolution ResolveSolid(Vector previous, Vector current, Vector player, Box box)
    {
        var target = new Collision.Rectangle(
            (short)(box.Center.X.Floor() - player.X.Floor()), (short)(box.Center.Y.Floor() - player.Y.Floor()),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
        var contact = Collision.Intersect((ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            new(0, 0, 128, 16), (ushort)player.X.Floor(), (ushort)player.Y.Floor(), target);
        var push = Collision.Resolve(contact, suppressCrush: true);
        var delta = push.Rider ? current - previous : Vector.NULL_VECTOR;
        Direction side = push.PlayerFlags switch
        {
            1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
        };
        return new(unchecked((short)(push.DeltaX + delta.X.Floor())), unchecked((short)(push.DeltaY + delta.Y.Floor())),
            new(side) { CarriesUp = delta.Y < 0 }, push.Rider, false);
    }
}

public sealed class DopplerSigmaSurface : Enemy, INativeRecoilContact, IPlayerSolidContactSource, IMovieActorState
{
    private Direction blocking;
    private bool lifts;
    public bool SolidBand { get; private set; }
    public DopplerSurfaceControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame RecoilGame => OriginalGame.X3;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "enemies", dispatch = 0x2E, subId = SolidBand ? 1 : 0,
        Control.Action, Control.Timer, Control.X, Control.Y, Control.Submitted, blocking, lifts
    };

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(blocking) { CarriesUp = lifts } : default;

    [Precache]
    internal static void Precache() { }

    internal static void Request(DopplerSigmaSurface parent = null)
    {
        if (!Engine.X3RiseAvailable) return;
        var bounds = Engine.CameraConstraintsBox;
        var position = parent == null ? Vector.NULL_VECTOR : bounds.LeftTop + (128, 240);
        if (!CameraEventSpawner.TryCreateX3Enemy(position, out DopplerSigmaSurface actor)) return;
        actor.SolidBand = parent != null;
        actor.Control = new();
        // $00:DCC0 walks upwards. A lower free record has already
        // been visited. A later record gets its setup on this pass.
        if (parent != null && (actor.CameraEventSlotAddress == 0 ||
            actor.CameraEventSlotAddress > parent.CameraEventSlotAddress))
            actor.Control.Advance(true, bounds.Left.Floor(), bounds.Top.Floor(), 0, default);
        actor.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Visible = Animating = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(1);
        ContactDamage = SolidBand ? 0 : 1;
        blocking = Direction.NONE;
        lifts = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        blocking = Direction.NONE;
        lifts = false;
        if (Control.Action == 4 || Engine.Player is not { Alive: true, Dying: false, MarkedToRemove: false } player)
        {
            Kill();
            return;
        }
        bool setup = Control.Action == 0;
        if (setup && !SolidBand) Request(this);
        var bounds = Engine.CameraConstraintsBox;
        var previous = Control.Center;
        bool scan = Control.Advance(SolidBand, bounds.Left.Floor(), bounds.Top.Floor(),
            player.PixelOrigin.X.Floor(), Engine.WorldCameraLeftTop);
        PlaceWithoutCollision(Control.Center + (Origin - PixelOrigin));
        if (!Engine.X3RiseAvailable || !SolidBand && player.IsDamageImmune)
        {
            player.EndEncounterHold(this);
            return;
        }
        if (SolidBand)
        {
            if (setup || player.IsCaptured || player.NoClip || !player.CheckCollisionWithSolidSprites ||
                player.MountedVehicle != null || player.PlayerSpawning) return;
            var step = DopplerSurfaceControl.ResolveSolid(previous, Control.Center, player.Origin, player.Hitbox);
            blocking = step.Contact.BlockingSides;
            lifts = step.Contact.CarriesUp;
            if (step.DeltaX != 0 || step.DeltaY != 0) player.Origin += (step.DeltaX, step.DeltaY);
            return;
        }

        if (scan && player.CheckTouchingEntities &&
            X3BusterControl.Intersects(new Box(Control.Center, (-128, -16), (128, 16)), player.Hitbox))
            Hurt(player, ContactDamage);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player player) player.EndEncounterHold(this);
    }

    protected override void OnDeath()
    {
        Engine.Player?.EndEncounterHold(this);
        base.OnDeath();
    }
}
