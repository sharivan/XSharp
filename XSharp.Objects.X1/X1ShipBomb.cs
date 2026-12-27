using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Type 3 $4B. Each bomb owns its roster entry through the
/// terminal delay and blast allocation. The owner can refill it after death.</summary>
public sealed class X1ShipBomb : Enemy, IMovieActorState
{
    public const string Sheet = "X1 ship bomb";
    private static readonly Box Body = new(-6, -7, 12, 14);
    private static readonly Box Trigger = new(-16, -16, 32, 32);

    public byte RosterIndex { get; set; }
    public byte Action { get; private set; }
    private bool entered, releasing;
    private byte timer, animationTick, imagePeriod;
    private ushort lifetime;
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UsesSingleHitFlash => false;

    object IMovieActorState.DescribeMovieActor() => new
    {
        RosterIndex, Action, entered, releasing, timer, lifetime, animationTick, imagePeriod
    };

    [Precache]
    internal static void Precache()
    {
        X1OceanArt.PrepareNative(Engine, Sheet, 0x81);
        if (X1OceanActors.BlastType(Engine) is { } blast)
            Engine.PrecacheEntityAssets(blast);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = false;
        ContactDamage = Health = 3;
        Action = RosterIndex < 3 ? (byte) 0 : (byte) 2;
        entered = releasing = false;
        timer = animationTick = 0;
        lifetime = 0;
        imagePeriod = 8;
    }

    protected override Box GetHitbox() => Body;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        // Row zero at $86:EFB9 rejects ordinary weapon columns.
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 } hit)
        {
            if (hit.NativeWeaponIndex is not (27 or 28))
            {
                if (attacker is Weapon shot)
                    shot.Reflect();
                return false;
            }
            damage = hit.NativeWeaponIndex == 27 ? 127 : 16;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        if (releasing)
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        bool contact = player is { Alive: true, Dying: false, NoClip: false } && player.Health > 0;
        // $87:C94C performs a separate detection pass before moving.
        if (Action is 2 or 4 or 6 && contact && (Trigger + PixelOrigin).IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            Select(8);

        if (Action == 0)
            Launch();
        else if (Action == 8)
        {
            if (!entered)
            {
                entered = true;
                timer = 1;
            }
            else if (--timer == 0)
            {
                releasing = true;
                X1OceanActors.Blast(Engine, PixelOrigin);
            }
        }
        else
            Drift();

        if (InX1Viewport())
        {
            CheckOriginalWeapons(true);
            if (contact && !MarkedToRemove && IntersectsHitboxes(player))
                Hurt(player, ContactDamage);
        }
        Visible = InX1Viewport() && !releasing;
    }

    private void Select(byte next)
    {
        Action = next;
        entered = false;
    }

    // $AF:D98D selectors zero and one loop over the same four poses
    // with durations four and eight respectively.
    private void Animate(bool reset = false)
    {
        animationTick = reset ? (byte) 0 : (byte) ((animationTick + 1) % (imagePeriod * 4));
        SetCurrentAnimationByName("Original", animationTick / imagePeriod);
        Animating = false;
    }

    private void Launch()
    {
        if (!entered)
        {
            entered = true;
            // $86:D305 supplies signed 8.8 bases -3, -2 and -1.
            int vx = (RosterIndex - 3) * 256 + (Engine.RNG.NextValue() & 255);
            Velocity = (FixedSingle.FromSubpixels(vx), -7);
            timer = 5;
            imagePeriod = 8;
            Animate(true);
        }
        if (timer > 0)
            timer--;
        // Launch checks Y before the step. The selected action starts
        // next visit, so the final launch step is still performed.
        if (Origin.Y.Floor() >= 0x1A0)
            Select((Engine.RNG.NextValue() & 3) == 0 ? (byte) 8 : (byte) 2);
        Velocity += (0, FixedSingle.FromSubpixels(0x40));
        Origin += Velocity;
        Animate();
    }

    private void Drift()
    {
        if (!entered)
        {
            entered = true;
            switch (Action)
            {
                case 2:
                    timer = (byte) (96 + 32 * (Engine.RNG.NextValue() & 3));
                    lifetime = (ushort) (Engine.RNG.NextAccumulatorValue() & 511);
                    break;
                case 4:
                    timer = (byte) (48 + (Engine.RNG.NextValue() & 31));
                    break;
                case 6:
                    timer = 30;
                    break;
            }
            Velocity = (0, Action == 6 ? -1 : 1);
            imagePeriod = Action == 6 ? (byte) 4 : (byte) 8;
            Animate(true);
            return;
        }

        byte moving = Action;
        if (--timer == 0)
            Select(moving == 4 ? (byte) 6 : (byte) 4);
        Origin += Velocity;
        Animate();
        if (moving == 2)
            return;

        // $87:C982 tests after descending. $87:C977 decrements only
        // the low byte and can override a reversal on the same visit.
        lifetime = (ushort) ((lifetime & 256) | ((lifetime - 1) & 255));
        if (moving == 4 && Origin.Y.Floor() >= 0x2B0 || (lifetime & 255) == 0)
            Select(8);
    }
}
