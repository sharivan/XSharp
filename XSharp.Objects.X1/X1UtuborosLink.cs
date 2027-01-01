using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>The six $24 receivers resolve contact at the old center, then
/// carry a standing player to the next delayed sample. $25 scans after
/// those six independent receivers and can end the fight separately.</summary>
public sealed class X1UtuborosLink : Enemy, IPlayerSolidContactSource, IMovieActorState
{
    private EntityReference<X1Utuboros> owner;
    private Direction contact;
    private int timer, pose, downward, wake;
    private bool vertical;
    public X1Utuboros Head
    {
        get => owner?.Target;
        set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public int Ordinal { get; set; }
    public bool IsTail => Ordinal == 7;
    public int Phase { get; private set; }
    public int Step { get; private set; }
    public int Distance { get; private set; }
    public Vector? LastBlast { get; private set; }
    public override bool OwnsPlayerCollisionPass => true;
    protected override byte? OriginalObjectQueue => 4;
    public override bool OwnsWeaponCollisionPass => true;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) { CarriesUp = Velocity.Y < 0 && (contact & Direction.DOWN) != 0 } : default;
    object IMovieActorState.DescribeMovieActor() => new { Ordinal, Phase, Step, Distance, LastBlast, timer, pose, vertical, contact, downward, wake };

    [Precache]
    internal static void Precache() => X1OceanArt.PrepareNative(Engine, X1Utuboros.Sheet, 0x30);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = X1Utuboros.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = IsTail ? 72 : 24;
        ContactDamage = IsTail ? 4 : 0;
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = Animating = Respawnable = false;
        HitResponse = HitResponse.IGNORE;
        Phase = 2;
        Step = timer = pose = downward = wake = 0;
        Distance = 80 * Ordinal;
        contact = Direction.NONE;
        LastBlast = null;
    }

    protected override Box GetHitbox() => !IsTail ? new(-10, -12, 20, 24) :
        vertical ? new(-10, -41, 20, 52) : new(-12, -13, 24, 26);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (Head is not { Alive: true, MarkedToRemove: false } head)
        {
            Kill();
            return;
        }
        contact = Direction.NONE;
        if (Phase == 4)
        {
            Defeat();
            return;
        }
        if (head.Phase == 4 || head.Health <= 0)
        {
            Phase = 4;
            Step = 0;
            HitResponse = HitResponse.IGNORE;
            return;
        }

        var player = Engine.Player;
        if (!IsTail && player is { Alive: true, NoClip: false, Dying: false } && player.Health > 0)
            ResolvePlayer(player);
        if (Step == 2) Collapse();
        Follow();
        if ((contact & Direction.DOWN) != 0)
            player.Origin += Velocity;
        if (Visible && Step == 0)
        {
            HitResponse = IsTail ? HitResponse.ACCEPT : HitResponse.REFLECT;
            CheckOriginalWeapons(true);
            if (IsTail && player is { Alive: true, NoClip: false } && Hitbox.IsOverlaping(player.Hitbox))
                Hurt(player, ContactDamage);
        }
        Visible = InX1Viewport();
        HitResponse = !Visible || Step != 0 ? HitResponse.IGNORE :
            IsTail ? HitResponse.ACCEPT : HitResponse.REFLECT;
    }

    private void Follow()
    {
        var sample = Head.Read(Ordinal * 80);
        Velocity = sample.Origin - PixelOrigin;
        Origin += Velocity;
        Direction = sample.Right ? Direction.RIGHT : Direction.LEFT;
        ReadOnlySpan<int> body = [6, 7, 8, 9, 11, 10, 9, 9, 6];
        ReadOnlySpan<int> tail = [12, 13, 14, 15, 18, 17, 19, 20, 12];
        vertical = sample.Pose is 6 or 7;
        pose = IsTail ? tail[sample.Pose] : body[sample.Pose];
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
    }

    // $82:C533 uses the old center, including at a moving junction.
    private void ResolvePlayer(Player player)
    {
        var p = player.PixelOrigin;
        var center = PixelOrigin;
        var box = player.Hitbox.RoundOriginToFloor();
        if (box.Right < center.X - 16 || box.Left > center.X + 16 ||
            box.Bottom < center.Y - 19 || box.Top > center.Y + 19) return;
        int dx = (p.X - center.X).Floor(), dy = (p.Y - center.Y).Floor();
        if (dy is >= -9 and < 27)
        {
            bool right = p.X >= player.LastOrigin.X.Floor();
            bool rightEdge = dx is >= -26 and <= 6, leftEdge = dx is >= -6 and <= 26;
            if (rightEdge || leftEdge)
            {
                int shift = right ? (rightEdge ? -1 : 1) : (leftEdge ? 1 : -1);
                player.Origin += (shift, 0);
                dx += shift;
                contact |= shift > 0 ? Direction.LEFT : Direction.RIGHT;
            }
        }
        bool rising = p.Y < player.LastOrigin.Y.Floor() ||
            p.Y == player.LastOrigin.Y.Floor() && player.Velocity.Y < 0;
        if (rising && dx is >= -22 and < 24 && dy >= 18)
        {
            player.Origin += (0, 16 - dy);
            contact |= Direction.UP;
            return;
        }
        if (dx is < -15 or > 14) return;
        ReadOnlySpan<int> arc = [7, 9, 10, 11, 12, 13, 14, 14, 15, 15, 16, 16, 16, 16, 16];
        int surface = -arc[dx < 0 ? dx + 15 : 14 - dx];
        int foot = dy + (player.Landed ? 20 : 16);
        if (foot < surface || foot > 16) return;
        player.Origin += (0, surface - 15 - dy);
        contact |= Direction.DOWN;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        IsTail && damage > 0 && attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit
            ? X1Utuboros.Damage(hit.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (!IsTail || Health <= 0 || damage <= 0 || Head == null) return;
        Head.Health = Health;
        Head.Hit();
    }

    protected override bool OnBreak()
    {
        if (IsTail && Phase == 2 && Step == 0)
        {
            InitializeHealth(0);
            Step = 2;
            HitResponse = HitResponse.IGNORE;
            timer = 0;
        }
        return false;
    }

    private void Collapse()
    {
        if (timer == 0)
        {
            Blast(PixelOrigin);
            timer = 4;
            return;
        }
        if (--timer != 0) return;
        timer = 4;
        Distance -= 40;
        if (Distance < 0)
            Head.Break();
        else
            Blast(Head.Read(Distance).Origin);
    }

    private void Blast(Vector origin)
    {
        LastBlast = origin;
        Engine.SpawnX1ImpactExplosion(origin);
    }

    // $82:C482 and $82:C4CD converge here. Only the first caller
    // subsequently reloads integer coordinates from the owner's trail.
    private void Retire()
    {
        Blast(PixelOrigin);
        if (IsTail)
            for (int i = 0; i < 6; i++)
            {
                Origin += (2, 0);
                Engine.DropOriginalX1Item(PixelOrigin, 1);
            }
        Kill();
    }

    private bool Floor(Vector previous, short upward)
    {
        var terrain = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            upward, 8, 255, false, new(0, 0, 10, 12, 4), X1Utuboros.Material);
        Origin = terrain.Origin;
        return (terrain.Contact & 4) != 0;
    }

    private void Defeat()
    {
        switch (Step)
        {
            case 0:
                timer = 60;
                wake = 8;
                Step = 2;
                Follow();
                break;
            case 2:
                if (--timer == 0)
                {
                    Step = 4;
                    timer = Ordinal * 8;
                    // $80:D54A has just sampled the integer position.
                    // No motion precedes the subtraction at $82:C45B.
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                {
                    // $82:C473 substitutes +1 for the zero Y delta.
                    if (Floor(PixelOrigin, 1)) Retire();
                    Follow();
                }
                break;
            case 4:
                if (--timer == 0) Step = 6;
                Follow();
                break;
            case 6:
                var previous = PixelOrigin;
                Velocity = new Vector(0, FixedSingle.FromSubpixels(downward));
                Origin += Velocity;
                downward = System.Math.Min(512, downward + 8);
                if (Origin.Y.Floor() > Engine.CameraConstraintsBox.Bottom - Engine.Camera.Height + 320 ||
                    Floor(previous, (short)-downward)) Retire();
                break;
        }
        // $82:C40B..C425 skips the wake timer on odd active visits.
        Visible = !MarkedToRemove && (X1Utuboros.Clock & 1) != 0;
        if (Visible) Visible = InX1Viewport();
        else if (--wake == 0)
        {
            ReadOnlySpan<int> intervals = [8, 15, 19, 22];
            wake = intervals[Engine.RNG.NextValue() & 3];
            Engine.Player.EmitX1WakeBubble(PixelOrigin);
        }
    }
}
