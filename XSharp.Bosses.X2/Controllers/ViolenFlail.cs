using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Second $5A slot. Commands are written by the body before the
/// weapon gets its own turn. A wall impact is acknowledged on the next body visit.</summary>
[XSharp.Serialization.Serializable]
public sealed class ViolenFlail
{
    public enum Motion : byte
    {
        Attached, LinearOut = 2, LinearBack = 4, LinearRecall = 6, LinearRepeat = 8,
        ArcOut = 10, ArcBack = 12, ArcRecall = 14, ArcRepeat = 16
    }

    public Motion Mode { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool FacingRight { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Sector { get; private set; }
    public int Direction { get; private set; }
    public int Interval { get; private set; }
    public int Animation { get; private set; } = 3;
    public int AnimationAge { get; private set; }
    public int Pose => Mode == Motion.Attached ? ViolenAnimation.AttachedPose(Animation, AnimationAge) : 23;
    public bool Acknowledged { get; private set; }
    public bool Striking { get; private set; }
    public bool InFlight => Mode != Motion.Attached;
    public int DebrisX { get; private set; }
    public int DebrisY { get; private set; }

    internal void Command(int selector, Motion mode)
    {
        Mode = mode;
        Animation = selector;
        Step = AnimationAge = 0;
        Acknowledged = false;
    }

    internal void Advance(ViolenControl owner, ViolenControl.Input input, ref ViolenControl.Output result)
    {
        Striking = false;
        if (Mode == Motion.Attached)
        {
            // $29:ACD8 copies integer coordinates only. A previous recall
            // can leave a fractional position for a later throw.
            X256 = owner.X * 256 + (X256 & 255);
            Y256 = owner.Y * 256 + (Y256 & 255);
            FacingRight = owner.FacingRight;
            Step = 1;
            AnimationAge = ViolenAnimation.Advance(Animation, AnimationAge);
            return;
        }

        if (Mode is Motion.LinearRecall or Motion.ArcRecall)
        {
            Recall(owner);
            return;
        }

        bool arc = Mode >= Motion.ArcOut;
        if (Step == 0)
        {
            bool back = Mode is Motion.LinearBack or Motion.ArcBack;
            Step = back ? 1 : 2;
            if (Mode is Motion.LinearOut or Motion.ArcOut)
            {
                FacingRight = owner.FacingRight;
                Timer = 30;
            }
            else if (!back)
                Timer = 1;

            if (arc)
            {
                Direction = FacingRight ^ back ? 1 : -1;
                if (back)
                    Timer = Interval = 3;
                else if (Mode == Motion.ArcOut)
                    Sector = 0;
                Aim();
            }
            else
            {
                Horizontal = FacingRight ^ back ? 1024 : -1024;
                int magnitude = ((input.NextRandom() & 3) + 1) * 256;
                Upward = input.PlayerY < Y ? magnitude : -magnitude;
            }
            return;
        }

        if (Step == 2)
        {
            if (--Timer == 0)
            {
                Step = 4;
                if (arc)
                    Timer = Interval = 2;
            }
            return;
        }

        if (arc && --Timer == 0)
        {
            Timer = Interval;
            if (Sector != 16)
            {
                Sector = (Sector + Direction) & 31;
                Aim();
            }
        }

        int x = X256, y = Y256;
        Move();
        var contact = X2FlatTerrain.Resolve(X256, Y256, x, y, Upward, 0, 0, 15, 15, 6, input.MaterialAt);
        X256 = contact.X256;
        Y256 = contact.Y256;
        Striking = true;
        DebrisX = X + (contact.Wall ? System.Math.Sign(Horizontal) * 32 : 0);
        DebrisY = Y + (contact.Floor ? 32 : contact.Ceiling ? -32 : 0);
        if (arc)
        {
            // A corner is a single horizontal event. Only the floor
            // restarts a free arc, a ceiling on its own is ignored.
            if (contact.Wall)
            {
                Sector = (Sector + 15) & 31;
                Impact(true, ref result);
                Acknowledged = true;
            }
            else if (contact.Floor)
            {
                Sector = 0;
                Impact(false, ref result);
                Acknowledged = true;
            }
            return;
        }

        if (contact.Floor || contact.Ceiling)
        {
            Upward = -Upward;
            Impact(false, ref result);
        }
        if (contact.Wall)
        {
            Impact(true, ref result);
            Acknowledged = true;
        }
    }

    private void Impact(bool horizontal, ref ViolenControl.Output result)
    {
        result.HorizontalImpact |= horizontal;
        result.VerticalImpact |= !horizontal;
    }

    private void Move()
    {
        X256 += Horizontal;
        Y256 -= Upward;
    }

    private void Recall(ViolenControl owner)
    {
        int dx = owner.X - X, dy = owner.Y - Y;
        int length = (int)System.Math.Sqrt((long)dx * dx + (long)dy * dy);
        if (Step == 0)
        {
            // Cx4 $0D uses the integer length. $15 checks the distance
            // every visit, without recomputing the initial velocity.
            Step = 1;
            Horizontal = length == 0 ? -1 : dx * 1024 / length;
            Upward = length == 0 ? 1 : -(dy * 1024 / length);
        }
        if (length < 8)
        {
            Acknowledged = true;
            return;
        }
        Striking = true;
        Move();
    }

    // $06:F324, with the two left shifts from $29:ADE5.
    private static ReadOnlySpan<int> Quarter => [0, 396, 780, 1136, 1444, 1700, 1888, 2004, 2048];

    internal static int Component(int sector)
    {
        int index = sector & 15;
        int speed = Quarter[index <= 8 ? index : 16 - index];
        return (sector & 16) != 0 ? -speed : speed;
    }

    private void Aim()
    {
        Horizontal = Component(Sector);
        Upward = Component(Sector + 8);
    }
}
