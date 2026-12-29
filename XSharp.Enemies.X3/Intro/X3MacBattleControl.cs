using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $62/01, $08:B97F..BC24. The first landing releases
/// control. Successive landings start a shorter rest with no new lock.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3MacBattleControl
{
    internal enum Stage { Arrive = 0, Drop = 2, Rest = 4, Attack = 6 }
    internal enum Action
    {
        Leap = 0, Prepare = 2, Rise = 4, Descend = 6, Bind = 8,
        Delay = 10, Burst = 12, Fire = 14, Volley = 16, Traverse = 18,
        Crouch = 20, Travel = 22
    }

    internal readonly record struct Shot(byte Kind, Vector Origin, Vector Velocity);
    internal static readonly Box Shape = ((0, 6), (-11, -26), (11, 26));
    private NativeSpriteAnimation animation = new();
    internal Stage Phase { get; private set; }
    internal Action Command { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal bool Right { get; private set; }
    internal int Timer { get; private set; }
    internal int Rounds { get; private set; }
    internal int Flags => animation.Flags;
    internal int Pose => animation.Frame;
    internal int Remaining => animation.Remaining;
    internal byte Collision { get; private set; }
    internal int Flash { get; private set; }
    internal bool RestorePalette { get; private set; }
    internal bool Release { get; private set; }
    [field: XSharp.Serialization.NotSerializable] internal Shot? Launch { get; private set; }

    internal void Start(Vector placement, Func<int, bool, int> read)
    {
        Origin = placement;
        Timer = 60;
        animation.Set(X3MacEntranceControl.Scripts, 12, read);
    }

    internal static Action Choose(int value)
    {
        int roll = value & 15;
        return ((roll + (roll >> 2)) & 3) switch
        {
            0 => Action.Leap,
            1 => Action.Bind,
            2 => Action.Fire,
            _ => Action.Traverse
        };
    }

    internal void Hit()
    {
        Flash = 60;
        RestorePalette = false;
    }

    // $02:DF64 runs before $04:CB74. A shot on the visit with
    // one remaining count already sees the ordinary receiver again.
    internal void BeginPass(byte clock)
    {
        if (Flash > 0)
            RestorePalette = --Flash == 0 || (clock & 2) != 0;
    }

    internal void Advance(Vector player, Layout layout, Func<ushort> random, Func<int, bool, int> read)
    {
        Launch = null;
        Release = false;
        switch (Phase)
        {
            case Stage.Arrive:
                animation.Advance(0x3F0000, read);
                if ((Flags & 128) == 0) return;
                Phase = Stage.Drop;
                Timer = 120;
                break;
            case Stage.Drop:
                Move(layout, false);
                if ((Collision & 4) == 0) return;
                Phase = Stage.Rest;
                Release = true;
                animation.Set(X3MacEntranceControl.Scripts, 4, read);
                break;
            case Stage.Rest:
                Right = player.X.Floor() >= Origin.X.Floor();
                if (--Timer != 0) return;
                Command = Choose(random());
                Phase = Stage.Attack;
                break;
            case Stage.Attack:
                Right = player.X.Floor() >= Origin.X.Floor();
                AdvanceAttack(player, layout, read);
                break;
        }
    }

    private void AdvanceAttack(Vector target, Layout layout, Func<int, bool, int> read)
    {
        switch (Command)
        {
            case Action.Leap:
                animation.Set(X3MacEntranceControl.Scripts, 3, read);
                Velocity = (0, -7);
                Command = Action.Prepare;
                break;
            case Action.Prepare:
            case Action.Crouch:
                animation.Advance(0x3F0000, read);
                if ((Flags & 128) != 0) Command = Command == Action.Prepare ? Action.Rise : Action.Travel;
                break;
            case Action.Rise:
                Move(layout, false);
                if (Velocity.Y <= 0) return;
                Timer = 8;
                Command = Action.Descend;
                break;
            case Action.Descend:
                Move(layout, true);
                if ((Collision & 4) != 0) End(read);
                else if (--Timer == 0)
                {
                    Timer = 8;
                    Fire(1, target);
                    animation.Set(X3MacEntranceControl.Scripts, 5, read);
                }
                break;
            case Action.Bind:
            case Action.Fire:
                bool bind = Command == Action.Bind;
                if (bind) Fire(0, target);
                animation.Set(X3MacEntranceControl.Scripts, 6, read);
                Command = bind ? Action.Delay : Action.Volley;
                Timer = bind ? 120 : 8;
                Rounds = 8;
                break;
            case Action.Delay:
                if (--Timer == 0)
                {
                    Command = Action.Burst;
                    Timer = 8;
                }
                animation.Advance(0x3F0000, read);
                break;
            case Action.Burst:
            case Action.Volley:
                if (--Timer == 0)
                {
                    if (--Rounds == 0)
                    {
                        End(read);
                        return;
                    }
                    Timer = 8;
                    Fire(1, target);
                }
                animation.Advance(0x3F0000, read);
                break;
            case Action.Traverse:
                int distance = System.Math.Abs(target.X.Floor() - Origin.X.Floor());
                (int x, int y) = distance < 64 ? (1, 4) : distance < 128 ? (3, 6) : (5, 7);
                Velocity = (Right ? x : -x, -y);
                // $08:BB1F moves before setting the preparation pose.
                Move(layout, true);
                Command = Action.Crouch;
                animation.Set(X3MacEntranceControl.Scripts, 3, read);
                break;
            case Action.Travel:
                Move(layout, true);
                if ((Collision & 4) != 0) End(read);
                break;
        }
    }

    private void Move(Layout layout, bool clamp)
    {
        Velocity += (0, FixedSingle.FromSubpixels(64));
        var terrain = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, Velocity, Shape, 8,
            Command == Action.Descend ? 0 : 4);
        Origin = terrain.Position;
        Collision = terrain.Flags;
        if (clamp && Velocity.Y > 6) Velocity = (Velocity.X, 6);
    }

    private void End(Func<int, bool, int> read)
    {
        animation.Set(X3MacEntranceControl.Scripts, 4, read);
        Phase = Stage.Rest;
        Command = 0;
        Timer = 60;
    }

    // $04:D308 uses the body coordinates, not the muzzle. $08:BC14
    // multiplies both signed Q8 components from $06:E18E by four.
    private void Fire(byte kind, Vector player)
    {
        int angle = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            (ushort)player.X.Floor(), (ushort)player.Y.Floor());
        var speed = new Vector(FixedSingle.FromSubpixels(Component(angle)),
            FixedSingle.FromSubpixels(-Component(angle + 8)));
        Launch = new Shot(kind, Origin.RoundToFloor() + (Right ? 24 : -24, 4), speed);

        static int Component(int angle)
        {
            ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
            int index = angle & 15;
            int value = quarter[index > 8 ? 16 - index : index];
            return (angle & 16) == 0 ? 4 * value : -4 * value;
        }
    }
}
