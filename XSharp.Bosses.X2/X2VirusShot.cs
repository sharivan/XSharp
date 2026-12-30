using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Surface = XSharp.Enemies.Common.Native.Cx4Wireframe;

namespace XSharp.Bosses.X2;

// $2C and $2D both live in the eight-slot projectile pool. The column
// carries only contact, while its owner updates the horizontal window.
public sealed class X2VirusShot : Sprite, INativeProjectileContact, IMovieActorState
{
    private EntityReference<X2SigmaVirus>? owner;
    private X2HunterAnimation.Cursor cursor;
    private bool column, waiting;
    private int heading, timer;
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => column ? (byte)0x2D : (byte)0x2C;
    public byte? ShieldResponse => 0;
    protected override byte? OriginalObjectQueue => 0;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() => X2HunterArt.PrecacheFinal(Engine);

    internal static EntityReference<X2VirusShot>? Column(X2SigmaVirus body) =>
        Launch(body, body.PixelOrigin + (0, 64), 0, true);

    internal static void LaunchPair(X2SigmaVirus body)
    {
        var control = body.Control;
        var point = Surface.ProjectPoint(control.Pitch, control.Yaw, control.Roll, control.Scale, 0, 40, -32);
        var origin = body.PixelOrigin + (point.X, point.Y);
        Launch(body, origin, (control.Heading + 32) & 511, false);
        Launch(body, origin, (control.Heading - 32) & 511, false);
    }

    private static EntityReference<X2VirusShot>? Launch(X2SigmaVirus body, Vector origin, int heading, bool column)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<X2VirusShot>(out var created))
            return null;
        var shot = created.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked X2 virus projectile slot became unavailable.");
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.NativeSlot = slot.Address;
        shot.column = column;
        shot.heading = heading;
        shot.Origin = slot.ApplyFractions(origin);
        shot.Spawn();
        if (!column) Engine.PlayNativeSound(OriginalGame.X2, 0x2F, "Sigma", typeof(X2VirusShot).FullName, "Common");
        return created;
    }

    internal void Follow(int x)
    {
        if (!Alive || MarkedToRemove) return;
        PlaceWithoutCollision(Origin + (x - PixelOrigin.X.Floor(), 0));
        Visible = true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = X2HunterArt.VirusOrb;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        timer = 0;
        waiting = false;
    }

    protected override Box GetHitbox() => column ? new(-8, -64, 16, 128) : new(-8, -8, 16, 16);
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            !column && body.Control.State >= X2SigmaVirusControl.Phase.Defeat)
        {
            Kill();
            return;
        }
        if (timer == 0)
        {
            timer = 50;
            if (!column)
            {
                cursor = X2HunterArt.Get(Engine, SpriteSheetName).Select(0);
                SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
                Visible = true;
            }
            return;
        }
        if (!column)
        {
            if (waiting)
            {
                if (--timer == 0)
                {
                    Summon();
                    Kill();
                    return;
                }
            }
            else
            {
                var v = X2Cx4Geometry.Velocity(heading, 768);
                Velocity = new(v.X, -v.Y);
                PlaceWithoutCollision(Origin + Velocity);
                int x = Origin.X.Floor(), y = Origin.Y.Floor();
                int clippedX = System.Math.Clamp(x, 3616, 3808);
                int clippedY = System.Math.Clamp(y, 3360, 3512);
                if (x <= 3616 || x > 3808 || y <= 3360 || y > 3512 || --timer == 0)
                {
                    PlaceWithoutCollision(Origin + (clippedX - x, clippedY - y));
                    Velocity = Vector.NULL_VECTOR;
                    timer = 15;
                    waiting = true;
                }
            }
            cursor = X2HunterArt.Get(Engine, SpriteSheetName).Advance(cursor);
            SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        }
        if (Engine.Player is { Alive: true, Dying: false } player)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, column ? 6 : 4);
        }
    }

    // $29:CF64 indexes $06:E1FE by the draw and the side of the player.
    private void Summon()
    {
        int draw = Engine.RNG.NextValue() & 3;
        if (Engine.Player is not { Alive: true, Dying: false } player || player.Health <= 0) return;
        bool right = player.PixelOrigin.X >= PixelOrigin.X;
        ushort id = draw switch { 0 => 9, 1 => 0x3F, 2 => 0x19, _ => 0x58 };
        ushort subtype = draw == 3 ? (ushort)1 : right && draw < 2 ? (ushort)0x40 : (ushort)0;
        if (!Engine.Content.TryCreate(OriginalGame.X2, id, Engine, subtype, PixelOrigin, out var actor) || actor == null)
            return;
        actor.Unplace();
        if (Engine.UseOriginalObjectSlots && !Engine.Content.AdmitCameraEnemy(Engine, actor))
        {
            actor.Spawn();
            actor.Kill();
            return;
        }
        actor.Spawn();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!column)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        // $0972 enables the color window for the 72 lines below 120.
        int phase = (int)(ILogicClockSource.GetTick(this) & 15);
        int intensity = 16 - System.Math.Abs(8 - phase);
        var top = new Vector(PixelOrigin.X - 8, Engine.Camera.LeftTop.Y + 120);
        Engine.FillAdditiveWindow(top + new Box(0, 0, 17, 72), new Color(intensity * 8, 0, 0, 255), FadingControl);
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "projectile", dispatch = NativeProjectileId, NativeSlot, heading, timer, waiting, cursor
    };
}
