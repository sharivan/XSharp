using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$15:F5F2. The two records share a dispatcher but have
/// independent travel, support and retirement counters.</summary>
public sealed class AgileFlyerArm : Sprite, IPlayerSolidContactSource
{
    private EntityReference<AgileFlyer>? owner;
    private Direction contact, wall;
    private Vector fraction;
    private bool reserved, grounded;
    private int step, timer, referenceY, speed, retirement;

    public AgileFlyer? Owner => owner?.Target;
    public bool Mirrored { get; private set; }
    public int Selector { get; private set; } = -1;
    public int RetirementBursts { get; private set; }
    public ushort NativeSlot { get; private set; }
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override int? ObjectSubmissionIndex => NativeSlot == 0 ? null : NativeSlot;
    private int Sign => Mirrored ? -1 : 1;
    private int OffsetX => Selector * 8;
    private int Command => Mirrored ? Owner!.Control.RightCommand : Owner!.Control.LeftCommand;

    [Precache]
    internal static void Precache() { }

    internal void Attach(AgileFlyer body, bool mirrored)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        Mirrored = mirrored;
        Origin = body.Origin;
    }

    internal bool Reserve()
    {
        if (reserved) return true;
        if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return false;
        reserved = true;
        NativeSlot = slot.Address;
        fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Engine.GetSpriteSheetByName(AgileFlyerArt.Arms) == null) return;
        SpriteSheetName = AgileFlyerArt.Arms;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Mirrored ? Direction.RIGHT : Direction.LEFT;
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CollisionData = CollisionData.NONE;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Selector < 0 ? Box.EMPTY_BOX : new(-6, -4, 2 * (OffsetX + 6), 12);
    protected override Box GetCollisionBox() => Selector < 0 ? Box.EMPTY_BOX : new(-8, -11, 2 * (OffsetX + 8), 16);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);

    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (CollisionData == CollisionData.SOLID && Engine.UpdatePlayerPhysicsBeforeActors) solids.Add(this);
    }

    private void Send(AgileFlyer body, int value)
    {
        if (Mirrored) body.Control.RightCommand = value;
        else body.Control.LeftCommand = value;
        step = 0;
    }

    // $06:D9C1/C7 contain opposite lengths across the same six columns.
    public static int Length(int hullX, bool mirrored)
    {
        int column = (hullX - 0xC58) >> 4;
        if ((uint)column >= 6) throw new ArgumentOutOfRangeException(nameof(hullX));
        return mirrored ? 6 - column : 1 + column;
    }

    private void Burst()
    {
        for (int segment = 1; segment <= Selector + 1; segment += 2)
        {
            Engine.SpawnExplosion(PixelOrigin + (Sign * (segment * 16 - 8), 0),
                ExplosionEffectSound.NONE, OriginalGame.X2);
            RetirementBursts++;
        }
    }

    private void Retire(AgileFlyer body)
    {
        switch (retirement)
        {
            case 0:
                retirement = 1;
                break;
            case 1:
                retirement = 3;
                if (Selector < 0) return;
                Selector = Length(body.Control.X, Mirrored);
                Burst();
                timer = 30;
                retirement = 2;
                Visible = false;
                break;
            case 2:
                if (--timer == 0) retirement = 3;
                break;
            case 3:
                body.Control.Retired = true;
                Kill();
                break;
        }
    }

    internal void Visit(AgileFlyer body, Player player)
    {
        if (!Alive || MarkedToRemove) return;
        contact = wall = Direction.NONE;
        CollisionData = CollisionData.NONE;
        if (body.Control.Phase >= AgileFlyerPhase.Retiring) { Retire(body); return; }
        int command = Command;
        if (command is 0 or 8)
        {
            Visible = false;
            Selector = -1;
            return;
        }
        if (command == 4) Selector = 6;

        // $F867 uses the old descriptor. The displacement then carries
        // any supported player before the distinct damage check at $F895.
        if (Selector >= 0)
        {
            contact = X2MovingSolid.Probe(player, PixelOrigin + (Sign * OffsetX, -3),
                OffsetX + 8, 8, out var correction, out wall);
            if (contact != Direction.NONE) player.Origin += correction;
        }
        var before = PixelOrigin;
        switch (command)
        {
            case 2: Extend(body); break;
            case 6: Drop(body); break;
        }
        CollisionData = CollisionData.SOLID;
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", Selector);
        Visible = CurrentAnimation != null;
        Animating = false;

        if (!player.NoClip && IntersectsHitboxes(player))
        {
            Hurt(player, 4);
            if (command == 6 && !grounded && Command != 8)
            {
                Burst();
                Send(body, 8);
            }
        }
        if (contact == Direction.DOWN) player.Origin += PixelOrigin - before;
    }

    private void Extend(AgileFlyer body)
    {
        if (step == 0)
        {
            PlaceWithoutCollision(body.PixelOrigin + (-Sign * 32, 3) + fraction);
            Selector = 0;
            timer = 4;
            step = 2;
            grounded = false;
            return;
        }
        PlaceWithoutCollision(Origin - (Sign * 4, 0));
        if (--timer != 0) return;
        timer = 4;
        if (Origin.X.Floor() == (Mirrored ? 3304 : 3096))
        {
            AgileFlyerShot.Launch(body, 0, PixelOrigin, Mirrored);
            body.Impact(false);
            Send(body, 4);
        }
        else Selector++;
    }

    private static ReadOnlySpan<sbyte> Jitter => [1, -1, 1, -1, 2, -2, 2, -2];

    private void Drop(AgileFlyer body)
    {
        switch (step)
        {
            case 0:
                Selector = Length(body.Control.X, Mirrored);
                referenceY = Origin.Y.Floor();
                speed = 0x240;
                timer = 30;
                step = 2;
                break;
            case 2:
                int delta = --timer == 0 ? 0 : Jitter[(29 - timer) & 7];
                PlaceWithoutCollision(Origin + (0, referenceY + delta - Origin.Y.Floor()));
                if (timer == 0) step = 4;
                break;
            case 4:
                if ((Mirrored ? body.Control.LeftCommand : body.Control.RightCommand) == 8)
                {
                    Burst();
                    Send(body, 8);
                    return;
                }
                speed += 0x40;
                int x = Origin.X.RawValue >> 8, y = Origin.Y.RawValue >> 8;
                var hit = X2FlatTerrain.Resolve(x, y + speed, x, y, -speed, Sign * OffsetX, 0,
                    OffsetX + 7, 8, 0, MagnaCentipede.MaterialAt, flight: true);
                PlaceWithoutCollision((Origin.X, FixedSingle.FromSubpixels(hit.Y256)));
                if (!hit.Floor) return;
                grounded = true;
                body.Impact(true);
                AgileFlyerArt.Patch(Engine, Selector, Mirrored ? 3296 - 16 * Selector : 3088, body.Control.PlatformY);
                Send(body, 0);
                break;
        }
    }
}
