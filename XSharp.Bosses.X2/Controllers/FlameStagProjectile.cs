using XSharp.Math.Fixed.Geometry;

using Animation = XSharp.Bosses.X2.FlameStagAnimation;
using Child = XSharp.Bosses.X2.FlameStagControl.Child;
using Behavior = XSharp.Bosses.X2.FlameStagControl.Behavior;
using Step = XSharp.Bosses.X2.FlameStagControl.Step;

namespace XSharp.Bosses.X2;

/// <summary>X2 $38 linked actors, $1A attacks and the independently allocated $26 trail effect.</summary>
[XSharp.Serialization.Serializable]
public sealed class FlameStagProjectile
{
    public readonly record struct Probe(int X256, int Y256, int Horizontal, int Upward, Box Box);
    public readonly record struct Collision(int X256, int Y256, bool Wall = false, bool Floor = false, bool Ceiling = false);

    public Child Kind { get; private set; }
    public bool Decorative { get; private set; }
    public bool UseEffectSheet => Kind is Child.Trail or Child.FirstShot or Child.SecondShot;
    public bool InAttackPool => Kind is not (Child.HeadFlame or Child.Trail) && !Removed;
    public bool CountsAsTrail => UseEffectSheet && !Removed;
    public bool Initialized { get; private set; }
    public bool Removed { get; private set; }
    public bool Powered { get; private set; }
    public bool FacingRight { get; private set; }
    public bool VerticalFlip { get; private set; }
    internal void Displace(int dx, int dy)
    {
        X256 = (X256 + (dx << 8)) & 0xFFFFFF;
        Y256 = (Y256 + (dy << 8)) & 0xFFFFFF;
    }

    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Script { get; private set; }
    public int ScriptAge { get; private set; }
    public int Pose => UseEffectSheet
        ? Animation.ProjectilePose(Script, ScriptAge)
        : Animation.Pose(Script, ScriptAge);
    public bool Visible { get; private set; }
    public bool Contact { get; private set; }
    public int ContactDamage => Kind switch
    {
        Child.DashFlame or Child.RisingFlame => 3,
        Child.FirstShot or Child.SecondShot => 2,
        Child.Trail when !Decorative => 2,
        _ => 0
    };

    // $06:E104..E121, $06:D06C..D077. The adapter mirrors LEFT-local boxes.
    public Box Hitbox => Kind switch
    {
        Child.DashFlame or Child.GrabFlame => new(0, 0, -19, -20, 48, 52),
        Child.RisingFlame => new(0, 0, -24, -20, 48, 52),
        Child.FirstShot => new(0, 0, -9, -6, 18, 12),
        Child.SecondShot => new(0, 0, -8, -9, 12, 18),
        Child.Trail when !Decorative => new(0, 0, -8, 16 - 2 * trailHeight, 16, 2 * trailHeight),
        _ => default
    };

    private int trailHeight;

    public FlameStagProjectile() { }

    public FlameStagProjectile(FlameStagControl.Request spawn, bool decorative = false)
    {
        Kind = spawn.Kind;
        Decorative = decorative;
        X256 = spawn.X << 8;
        Y256 = spawn.Y << 8;
        FacingRight = spawn.FacingRight;
    }

    /// <summary>One child-slot visit after the owner's update. Terrain receives a facing-adjusted
    /// local box at the proposed position. Upward is positive and all movement uses 1/256 px.</summary>
    public void Advance(FlameStagControl owner, int cameraX, int cameraY, int frame,
        Func<Probe, Collision>? terrain = null)
    {
        Visible = Contact = false;
        if (Removed)
            return;
        if (!Initialized)
        {
            Initialized = true;
            Powered = owner.Powered;
            Select(Kind switch
            {
                Child.DashFlame or Child.GrabFlame => 3,
                Child.RisingFlame => 10,
                Child.SecondShot => 2,
                Child.Trail => Decorative ? 7 : 6,
                _ => 0
            });
            if (Decorative)
                return; // $01:EFCC returns directly from selector initialization.
        }

        switch (Kind)
        {
            case Child.HeadFlame:
                Head(owner);
                break;
            case Child.Trail:
                Trail();
                break;
            case Child.FirstShot:
            case Child.SecondShot:
                Volley(owner, cameraX, cameraY, terrain);
                break;
            default:
                Linked(owner, frame);
                break;
        }
    }

    // $06:D0CC. The low six bits of the body's animation flags select this anchor,
    // independently of the graphic pose. Flags $40/$80 flip the flame around its own origin.
    private static readonly (int Script, int X, int Y, int Flip)[] Anchors =
    [
        (1, 0, -22, 0), (1, 0, -20, 0), (1, 0, -22, 0), (1, 0, -20, 0),
        (5, -14, -10, 0), (1, -3, -20, 0), (1, -2, -23, 0), (1, 0, -23, 0),
        (1, -3, -23, 0), (5, -14, -15, 0), (5, -15, -15, 0), (5, -15, -14, 0),
        (5, -17, -14, 0), (5, -14, -18, 0), (5, -14, -22, 0), (5, 4, -37, 0),
        (1, 1, -35, 0), (1, 1, -35, 0), (1, 4, -29, 0), (5, 3, -29, 0x40),
        (5, -2, -35, 0), (21, 4, -34, 0xC0), (21, 4, -34, 0xC0), (5, 2, -30, 0),
        (5, -10, -16, 0), (5, -10, -15, 0), (21, -6, 23, 0), (1, 13, 13, 0xC0),
        (5, -2, 32, 0xC0), (1, 3, -26, 0), (1, 14, -28, 0), (5, -20, -19, 0),
        (5, -20, -20, 0), (5, -20, -21, 0), (1, -14, -22, 0), (1, -12, -22, 0),
        (1, -14, -25, 0), (1, -14, -25, 0)
    ];

    private void Head(FlameStagControl owner)
    {
        if (owner.Mode is Behavior.Defeat or Behavior.Removed)
        {
            Removed = true;
            return;
        }

        var anchor = Anchors[Animation.Flags((int) owner.Animation, owner.AnimationAge) & 0x3F];
        Powered = owner.Powered;
        X256 = (owner.X + (owner.FacingRight ? -anchor.X : anchor.X)) << 8;
        Y256 = (owner.Y + anchor.Y) << 8;
        FacingRight = owner.FacingRight ^ ((anchor.Flip & 0x40) != 0);
        VerticalFlip = (anchor.Flip & 0x80) != 0;
        if (Script != anchor.Script)
            Select(anchor.Script);
        Tick();
        Visible = !owner.SuppressHeadFlame;
    }

    // $07:E84B, $07:E901, $07:EBD4. The grab overlay draws without a contact pass.
    private void Linked(FlameStagControl owner, int frame)
    {
        FacingRight = owner.FacingRight;
        X256 = owner.X << 8;
        Y256 = owner.Y << 8;
        if (Script == 3)
        {
            if (owner.Phase != Step.Windup || owner.Mode != (Kind == Child.GrabFlame ? Behavior.Grab : Behavior.Dash))
                Select(9);
            Tick();
            Visible = true;
            return;
        }

        if (Kind == Child.GrabFlame)
        {
            if (owner.Mode != Behavior.Grab || (Script == 19 && owner.Phase != Step.Slam))
            {
                Removed = true;
                return;
            }
            if (Script == 9 && owner.Phase != Step.Rush)
            {
                Select(10);
                return;
            }
            if (Script == 10 && owner.Phase == Step.Slam)
            {
                Select(19);
                return;
            }
        }
        else
        {
            bool active = Kind == Child.DashFlame
                ? owner.Mode == Behavior.Dash && owner.Phase == Step.Rush
                : owner.Mode == Behavior.WallRise && owner.Phase == Step.Rise;
            if (!active)
            {
                Removed = true;
                return;
            }
            Contact = true;
        }
        Tick();
        Visible = (frame & 1) == 0;
    }

    private void Trail()
    {
        int flags = Animation.ProjectileFlags(Script, ScriptAge);
        if ((flags & 0x80) != 0)
        {
            Removed = true;
            return;
        }

        if (!Decorative)
        {
            trailHeight = (flags & 15) switch { 0 => 16, 4 => 8, _ => 4 };
            Contact = true;
        }
        Tick();
        Visible = true;
    }

    // $07:E991..EBD3. Startup tracks are independent of the body once allocated.
    private void Volley(FlameStagControl owner, int cameraX, int cameraY, Func<Probe, Collision>? terrain)
    {
        bool first = Kind == Child.FirstShot;
        if (Script is 0 or 2 or 3)
        {
            if (Animation.ProjectileTerminal(Script, ScriptAge))
            {
                if (Script == 2)
                    Select(3);
                else
                {
                    Select(1);
                    int sign = FacingRight ? 1 : -1;
                    X256 += sign * (first ? 20 : 28) << 8;
                    if (first)
                        Y256 += 5 << 8;
                    Horizontal = sign * 0x500;
                }
            }

            Tick();
            Removed = owner.SuppressHeadFlame || owner.Mode is Behavior.Defeat or Behavior.Removed;
            Visible = !Removed;
            return;
        }

        if (Script == 1)
            Upward += first ? -0x10 : 0x28;
        X256 += Horizontal;
        Y256 -= Upward;
        var hit = Resolve(terrain);
        if (first)
        {
            if (hit.Wall)
            {
                Removed = true;
                return;
            }
            if (Script == 1 && hit.Floor)
            {
                Select(4);
                Upward = 0;
            }
        }
        else if (Script == 1 && hit.Wall)
        {
            Select(5);
            Horizontal = 0;
            Upward = 0x500;
        }
        else if (Script == 5)
        {
            // $07:EBAA and $07:EBAE both call the terrain routine on the corrected position.
            hit = Resolve(terrain);
            if (hit.Floor || hit.Ceiling)
            {
                Removed = true;
                return;
            }
        }
        Tick();
        Removed = (uint) (X - cameraX + 64) >= 384 || (uint) (Y - cameraY + 64) >= 352;
        Visible = Contact = !Removed;
    }

    private Collision Resolve(Func<Probe, Collision>? terrain)
    {
        if (terrain == null)
            return default;
        var box = Kind == Child.SecondShot && FacingRight ? new Box(0, 0, -4, -9, 12, 18) : Hitbox;
        var hit = terrain(new(X256, Y256, Horizontal, Upward, box));
        X256 = hit.X256;
        Y256 = hit.Y256;
        return hit;
    }

    private void Select(int script)
    {
        Script = script;
        ScriptAge = 0;
    }

    private void Tick()
    {
        ScriptAge = UseEffectSheet
            ? Animation.AdvanceProjectile(Script, ScriptAge)
            : Animation.Advance(Script, ScriptAge);
    }
}
