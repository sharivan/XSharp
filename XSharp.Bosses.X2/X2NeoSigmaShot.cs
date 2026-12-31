using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>$2A:EA40. Projectiles own their fractional bytes and run before
/// the parent, so the second arrival can release a pair on this visit.</summary>
public sealed class X2NeoSigmaShot : Sprite, IMovieActorState
{
    private EntityReference<X2NeoSigma>? owner;
    private int mode, ordinal, age;
    private bool done, immediate, right;
    private X2HunterAnimation.Cursor cursor;
    public ushort NativeSlot { get; private set; }
    public int Mode => mode;
    public int Ordinal => ordinal;
    public override bool InitializeInCurrentUpdate => immediate;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);
    public override byte? OriginalObjectPalette => mode == 12 ? (byte)4 : base.OriginalObjectPalette;
    protected override byte? OriginalObjectQueue => mode == 0 ? (byte)0 : (byte)6;

    [Precache]
    internal static void Precache() => X2HunterArt.PrecacheFinal(Engine);

    internal static void Launch(X2NeoSigma body, int mode, int ordinal, X2NeoSigmaShot? parent = null)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<X2NeoSigmaShot>(out var created))
            return;
        var shot = created.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked X2 Sigma projectile slot became unavailable.");
        shot.NativeSlot = slot.Address;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        // Both dispatchers post their children before the body hides
        // itself one page above the launch point.
        var origin = parent?.PixelOrigin ?? new Vector(body.Control.X, body.Control.Y + (mode is 6 or 8 ? 256 : 0));
        shot.Origin = slot.ApplyFractions(origin);
        shot.immediate = parent != null && slot.Address > parent.NativeSlot;
        shot.right = parent?.right ?? body.Control.Right;
        shot.mode = mode;
        shot.ordinal = ordinal;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Sigma;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        age = 0;
        done = false;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        // A higher record is still ahead of $00:CECA. The engine completes
        // its spawn after this dispatch, without a second actor pass.
        if (immediate)
        {
            age = 1;
            BeginSide(X2HunterArt.Get(Engine, X2HunterArt.Sigma));
            Show(false);
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        if (done || owner?.Target is not { Alive: true, MarkedToRemove: false } body || body.Control.State >= Phase.Defeat)
        {
            Kill();
            return;
        }
        var bank = X2HunterArt.Get(Engine, X2HunterArt.Sigma);
        var control = body.Control;
        bool first = age++ == 0;
        bool blink = false;
        switch (mode)
        {
            case 2:
                if (first)
                {
                    cursor = bank.Select(4);
                    return;
                }
                if (age == 11)
                {
                    done = true;
                    Visible = false;
                    return;
                }
                blink = true;
                break;
            case 6:
            case 8:
                // $2A:EB19 posts on the second and seventeenth visits.
                // Each child still competes for its own projectile record.
                if (age is 2 or 17)
                {
                    Launch(body, mode == 6 ? 4 : 10, 0, this);
                    Launch(body, mode == 6 ? 4 : 10, 1, this);
                    done = age == 17;
                }
                return;
            case 4:
            case 10:
                if (first)
                {
                    BeginSide(bank);
                    break;
                }
                PlaceWithoutCollision(Origin + Velocity);
                blink = true;
                if (mode == 4) done = age == 25;
                else if (age == 17)
                {
                    control.Signal();
                    done = true;
                }
                break;
            case 12:
                if (first)
                {
                    int sign = (ordinal & 1) == 0 ? 1 : -1;
                    int speed = 1280 + 128 * (ordinal >> 1);
                    Velocity = new Vector(FixedSingle.FromSubpixels(sign * speed), 0);
                    PlaceWithoutCollision(Origin - new Vector(sign * 96, 0));
                    cursor = bank.Select(0);
                }
                else
                {
                    PlaceWithoutCollision(Origin + Velocity);
                    int delta = 3776 - PixelOrigin.X.Floor();
                    if (delta is > -8 and < 8)
                    {
                        PlaceWithoutCollision(Origin + new Vector(delta, 0));
                        control.Arrive();
                        done = true;
                    }
                }
                break;
            case 0:
                if (first)
                {
                    cursor = bank.Select(3);
                    return;
                }
                if (!cursor.Marker)
                {
                    cursor = bank.Advance(cursor);
                    if (cursor.Marker) control.ClawsExtended();
                }
                else if (control.State == Phase.Fight) done = true;
                break;
        }
        Show(blink);
    }

    private void BeginSide(X2HunterAnimation bank)
    {
        int sign = ordinal == 0 ? 1 : -1;
        Velocity = new Vector(8 * sign, 0);
        if (mode == 10) PlaceWithoutCollision(Origin - new Vector(128 * sign, 0));
        cursor = bank.Select(mode == 4 ? 4 : 10);
    }

    private void Show(bool blink)
    {
        SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        Animating = false;
        Visible = !blink || (ILogicClockSource.GetTick(this) & 1) != ordinal;
    }

    object IMovieActorState.DescribeMovieActor() => new { dispatch = 0x2F, NativeSlot, mode, ordinal, age, done, cursor };
}
