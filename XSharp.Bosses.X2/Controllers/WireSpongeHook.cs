using XSharp.Math.Fixed.Geometry;

using Animation = XSharp.Bosses.X2.WireSpongeAnimation;
using Child = XSharp.Bosses.X2.WireSpongeControl.Child;
using Phase = XSharp.Bosses.X2.WireSpongeControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>One projectile $10 or small actor $1F. Visit main hooks before links.
/// Positions use 24-bit X2 coordinates. Positive vertical speed points upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class WireSpongeHook
{
    public enum Stage { Start, Waiting, Outbound, Anchored, Returning, Hold, Spinning, Casting, Done }

    public Child Role { get; private set; }
    public int Index { get; private set; }
    public bool IsLink => !IsSpark && Role is Child.PullLinks or Child.GuardLinks or Child.CeilingLinks or Child.EntryLinks;
    public bool IsSpark { get; private set; }
    public bool VerticalFlip { get; private set; }
    public bool FacingRight { get; private set; }
    internal void Displace(int dx, int dy)
    {
        XRaw = (XRaw + (dx << 8)) & 0xFFFFFF;
        YRaw = (YRaw + (dy << 8)) & 0xFFFFFF;
    }

    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public int X => unchecked((short) (XRaw >> 8));
    public int Y => unchecked((short) (YRaw >> 8));
    public int VelocityX { get; private set; }
    public int VelocityY { get; private set; }
    public Stage State { get; private set; }
    public bool Removed => State == Stage.Done;
    public int Timer { get; private set; }
    public int Script { get; private set; }
    public int ScriptAge { get; private set; }
    public int Pose => Animation.Pose(Script, ScriptAge);
    public bool Visible { get; private set; }
    public bool Contact { get; private set; }
    public int ContactDamage { get; private set; }
    public bool CanGuard { get; private set; }
    public byte LinkSignal { get; private set; }
    public int Extension { get; private set; }
    public bool LandingEnd { get; private set; }
    public bool PlayLaunch { get; private set; }
    public int ImpactCount { get; private set; }
    public bool TrySpark { get; private set; }

    // $06:DF2E..DF4B, local to a left-facing sprite. Guard spin uses a different box than its cast.
    public Box Hitbox => IsSpark ? new(0, 0, -11, -8, 22, 16) : Role switch
    {
        Child.GuardHook when Script == 0x23 => new(0, 0, -37, -38, 32, 60),
        Child.PullHook or Child.GuardHook => new(0, 0, -12, -12, 24, 24),
        Child.CeilingHook => new(0, 0, -11, -10, 22, 24),
        _ => default
    };

    public bool IsDebris { get; private set; }
    private int direction => FacingRight ? 1 : -1;
    private int anchorY;
    private bool alternate;

    public WireSpongeHook() { }

    public WireSpongeHook(WireSpongeControl.Spawn spawn, bool facingRight = false, int index = 0)
    {
        Role = spawn.Role;
        FacingRight = facingRight;
        Index = index;
        XRaw = spawn.X << 8;
        YRaw = spawn.Y.GetValueOrDefault() << 8;
    }

    // $03:F242 chooses the side only after a successful main-slot allocation.
    public static WireSpongeHook Spark(WireSpongeHook link, bool above) => new()
    {
        IsSpark = true,
        XRaw = link.XRaw,
        YRaw = (link.YRaw + (above ? -1024 : 1024)) & 0xFFFFFF,
        FacingRight = link.FacingRight,
        VerticalFlip = above
    };

    // $03:DD53 gives each successful small-slot allocation one draw.
    public static WireSpongeHook Debris(WireSpongeHook hook, int random, int smallSlot = 0)
    {
        int speed = (random & 511) - (hook.Role == Child.CeilingHook ? 256 : 0);
        return new()
        {
            IsDebris = true,
            Index = smallSlot,
            XRaw = hook.X << 8 & 0xFFFFFF,
            YRaw = hook.Y << 8 & 0xFFFFFF,
            FacingRight = hook.FacingRight,
            VelocityX = hook.FacingRight ? -speed : speed,
            Script = 0x27
        };
    }

    public void Advance(WireSpongeControl owner, int cameraX, int cameraY,
        Func<int, int, bool>? solidAt = null, WireSpongeHook? hook = null, bool interrupted = false)
    {
        Visible = Contact = CanGuard = PlayLaunch = LandingEnd = TrySpark = false;
        ImpactCount = 0;
        if (Removed)
            return;

        if (IsDebris)
        {
            // $01:F068, $06:EC7C. The small-slot address bit selects the draw parity.
            if (State == Stage.Start)
                State = Stage.Returning;
            else if (Outside(cameraX, cameraY))
                Stop();
            else
            {
                FallStep();
                Tick();
                Visible = (++Timer & 1) != (Index & 1);
            }
            return;
        }

        if (IsSpark)
        {
            if (State == Stage.Start)
            {
                Select(0x29);
                State = Stage.Outbound;
                ContactDamage = 2;
            }
            if (Animation.Terminal(Script, ScriptAge))
                Stop();
            else
            {
                Contact = Visible = true;
                Tick();
            }
            return;
        }

        if (IsLink)
        {
            Extension = hook?.Extension ?? owner.LinkCount;
            LinkSignal = hook?.LinkSignal ?? 0;
            Link(owner, cameraX, cameraY);
            return;
        }

        switch (Role)
        {
            case Child.EntryHook:
                Entry(owner);
                break;
            case Child.PullHook:
                Pull(owner, solidAt);
                break;
            case Child.GuardHook:
                Guard(owner, solidAt, interrupted);
                break;
            case Child.CeilingHook:
                Ceiling(owner, cameraX, cameraY, solidAt);
                break;
        }
    }

    // $03:D968. Equality still falls. Snapping also consumes the first of the twenty hold updates.
    private void Entry(WireSpongeControl owner)
    {
        if (State == Stage.Start)
        {
            Select(0x16);
            VelocityY = -0x200;
            State = Stage.Waiting;
        }
        Extension = owner.LinkCount;
        if (owner.State is Phase.LandingMarker or Phase.LandingEnd)
            LinkSignal = 1;

        switch (State)
        {
            case Stage.Waiting:
                if (Extension == 0)
                    State = Stage.Outbound;
                break;
            case Stage.Outbound:
                if (Y <= owner.Y - 41)
                {
                    if (LinkSignal != 0)
                        VelocityY = -0x600;
                    Move();
                    Visible = true;
                    break;
                }
                XRaw = owner.X << 8;
                YRaw = owner.Y << 8;
                LandingEnd = true;
                State = Stage.Hold;
                Timer = 20;
                goto case Stage.Hold;
            case Stage.Hold:
                if (--Timer == 0)
                {
                    Timer = 60;
                    State = Stage.Spinning;
                    Select(0x23);
                }
                break;
            case Stage.Spinning:
                if (--Timer == 0)
                    Stop();
                else
                {
                    Tick();
                    Visible = true;
                }
                break;
        }
    }

    // $03:D5DF. The pull checks the center before advancing seven pixels.
    private void Pull(WireSpongeControl owner, Func<int, int, bool>? solidAt)
    {
        if (State == Stage.Start)
        {
            Launch(owner, 0x17);
            VelocityX = direction * 0x700;
        }
        if (State == Stage.Outbound)
        {
            Attack(owner);
            CountLinks(-1);
            YRaw = ((owner.Y - 7) << 8) & 0xFFFFFF;
            if (solidAt?.Invoke(X, Y) == true)
                Anchor();
            else
                Move();
        }
        Visible = true;
        if (owner.State is not (Phase.AwaitPull or Phase.Pull))
            Stop();
    }

    // $03:D6AF. During the spin, only a successful weapon response other than $7F breaks guard.
    private void Guard(WireSpongeControl owner, Func<int, int, bool>? solidAt, bool interrupted)
    {
        if (State == Stage.Start)
        {
            Select(0x23);
            State = Stage.Spinning;
        }
        switch (State)
        {
            case Stage.Spinning:
                if (owner.State == Phase.GuardCast)
                    State = Stage.Casting;
                CanGuard = true;
                Attack(owner);
                if (interrupted)
                    Interrupt();
                else
                {
                    Tick();
                    Visible = true;
                }
                break;
            case Stage.Casting:
                if (owner.State != Phase.GuardReturn)
                    break;
                Launch(owner, 0x17);
                XRaw = ((owner.X + 34 * direction) << 8) & 0xFFFFFF;
                YRaw = ((owner.Y - 7) << 8) & 0xFFFFFF;
                VelocityX = direction * 0x700;
                Timer = 20;
                Visible = true;
                break;
            case Stage.Outbound:
                Attack(owner);
                CountLinks(-1);
                YRaw = ((owner.Y - 7) << 8) & 0xFFFFFF;
                if (--Timer == 0 || solidAt?.Invoke(X + direction * 16, Y) == true)
                {
                    State = Stage.Returning;
                    LinkSignal = 1;
                    VelocityX = -VelocityX;
                }
                else
                    Move();
                Visible = true;
                break;
            case Stage.Returning:
                Attack(owner);
                CountLinks(1);
                YRaw = ((owner.Y - 7) << 8) & 0xFFFFFF;
                if (System.Math.Abs(owner.X - X) <= 34)
                    LinkSignal = 2;
                else
                    Move();
                Visible = true;
                break;
        }

        if (owner.State is not (Phase.Guard or Phase.GuardCast or Phase.GuardReturn))
            Stop();
    }

    // $06:F586, receiver $0A. Guard starts at one HP. $03:D73D checks remaining
    // HP, so even a 127-damage response interrupts the spin.
    public static byte GuardResponse(int column) => column switch
    {
        0x0B or 0x16 => 2,
        0x23 => 1,
        0x24 => 7,
        0x25 => 127,
        >= 0 and < 38 => 0x80,
        _ => 0
    };

    public void Interrupt()
    {
        if (CanGuard)
        {
            LinkSignal = 0xFF;
            Stop();
        }
    }

    // $03:D86E. The upward hook probes 16 pixels below its center. The upper cull
    // boundary is also a latch condition in rooms without an overhead solid.
    private void Ceiling(WireSpongeControl owner, int cameraX, int cameraY, Func<int, int, bool>? solidAt)
    {
        if (State == Stage.Start)
        {
            Launch(owner, 0x16);
            VelocityY = 0x700;
        }
        switch (State)
        {
            case Stage.Outbound:
                Attack(owner);
                CountLinks(-1);
                if (Outside(cameraX, cameraY) || solidAt?.Invoke(X, Y + 16) == true)
                    Anchor();
                else
                    Move();
                Visible = true;
                break;
            case Stage.Anchored:
                Extension = owner.LinkCount;
                if (Released(owner))
                    Fall();
                else
                    Visible = true;
                break;
            case Stage.Returning:
                FallStep();
                if (Y > owner.Y - 40)
                {
                    LinkSignal = 2;
                    State = Stage.Hold;
                }
                Visible = true;
                break;
            case Stage.Hold:
                Stop();
                break;
        }
        if ((int) owner.State < (int) Phase.AwaitHook || (int) owner.State > (int) Phase.Retract)
            Stop();
    }

    private static bool Released(WireSpongeControl owner) =>
        owner.State is Phase.Release or Phase.Drop or Phase.Retract;

    private void Launch(WireSpongeControl owner, int script)
    {
        Extension = owner.LinkCount;
        State = Stage.Outbound;
        PlayLaunch = true;
        Select(script);
    }

    private void CountLinks(int delta)
    {
        if (!alternate)
            Extension = (Extension + delta) & 255;
        alternate = !alternate;
    }

    private void Attack(WireSpongeControl owner)
    {
        Contact = true;
        ContactDamage = owner.ContactDamage == 7 ? 4 : 2;
    }

    private void Anchor()
    {
        ImpactCount = 3;
        LinkSignal = 1;
        State = Stage.Anchored;
    }

    private void Stop()
    {
        State = Stage.Done;
        Visible = Contact = CanGuard = false;
    }

    private void Select(int selector)
    {
        Script = selector;
        ScriptAge = 0;
    }

    private void Tick() => ScriptAge = Animation.Advance(Script, ScriptAge);

    private void Fall()
    {
        VelocityX = VelocityY = 0;
        State = Stage.Returning;
    }

    private void FallStep()
    {
        VelocityY -= 64;
        Move();
    }

    private void Move()
    {
        XRaw = (XRaw + VelocityX) & 0xFFFFFF;
        YRaw = (YRaw - VelocityY) & 0xFFFFFF;
    }

    private bool Outside(int cameraX, int cameraY) =>
        (uint) (X - cameraX + 64) >= 384 || (uint) (Y - cameraY + 64) >= 352;

    // $03:ECBE. The birth visit sets the selector and returns. Every link has its own slot.
    private void Link(WireSpongeControl owner, int cameraX, int cameraY)
    {
        if (Role == Child.GuardLinks && owner.State != Phase.GuardReturn)
        {
            Stop();
            return;
        }
        if (State == Stage.Start)
        {
            bool horizontal = Role is Child.PullLinks or Child.GuardLinks;
            Select(horizontal ? 0x20 : 0x21);
            if (horizontal)
            {
                VelocityX = direction * 0x700;
                if (Role == Child.GuardLinks)
                    FollowHand(owner);
            }
            else
                VelocityY = Role == Child.EntryLinks ? -0x200 : 0x700;
            State = Stage.Waiting;
            return;
        }

        switch (Role)
        {
            case Child.EntryLinks:
                if (State == Stage.Waiting)
                {
                    if (Index == Extension)
                        State = Stage.Outbound;
                }
                else if (Y > owner.Y - 28)
                {
                    Stop();
                    return;
                }
                else
                {
                    if (LinkSignal != 0 || owner.State is Phase.LandingMarker or Phase.LandingEnd)
                        VelocityY = -0x600;
                    Move();
                }
                Visible = true;
                break;
            case Child.PullLinks:
                PullLink(owner, cameraX, cameraY);
                break;
            case Child.GuardLinks:
                GuardLink(owner);
                break;
            case Child.CeilingLinks:
                CeilingLink(owner);
                break;
        }
    }

    private void FollowHand(WireSpongeControl owner) => YRaw = ((owner.Y - 7) << 8) & 0xFFFFFF;

    private void PullLink(WireSpongeControl owner, int cameraX, int cameraY)
    {
        switch (State)
        {
            case Stage.Waiting:
                FollowHand(owner);
                if (LinkSignal != 0)
                {
                    Stop();
                    return;
                }
                if (Index == Extension)
                    State = Stage.Outbound;
                break;
            case Stage.Outbound:
                FollowHand(owner);
                TrySpark = owner.ContactDamage == 7;
                if (LinkSignal != 0)
                {
                    State = Stage.Anchored;
                    VelocityX = 0;
                }
                else
                    Move();
                if (Outside(cameraX, cameraY))
                {
                    Stop();
                    return;
                }
                break;
            case Stage.Anchored:
                if (System.Math.Abs(owner.X - X) < 18)
                {
                    Stop();
                    return;
                }
                TrySpark = owner.ContactDamage == 7;
                break;
        }
        Visible = true;
    }

    private void GuardLink(WireSpongeControl owner)
    {
        switch (State)
        {
            case Stage.Waiting:
                if (LinkSignal != 0)
                    Reverse();
                else if (Index == Extension)
                    State = Stage.Outbound;
                break;
            case Stage.Outbound:
                TrySpark = owner.ContactDamage == 7;
                if (LinkSignal != 0)
                    Reverse();
                else
                    Move();
                break;
            case Stage.Anchored:
                FollowHand(owner);
                TrySpark = owner.ContactDamage == 7;
                if (Index == Extension)
                    State = Stage.Returning;
                break;
            case Stage.Returning:
                if (System.Math.Abs(owner.X - X) < 18)
                {
                    Stop();
                    return;
                }
                TrySpark = owner.ContactDamage == 7;
                Move();
                break;
        }
        Visible = true;
    }

    private void Reverse()
    {
        VelocityX = -VelocityX;
        State = Stage.Anchored;
    }

    private void CeilingLink(WireSpongeControl owner)
    {
        bool release = Released(owner);
        switch (State)
        {
            case Stage.Waiting:
                if (release)
                    Fall();
                if (Index == Extension)
                    State = Stage.Outbound;
                break;
            case Stage.Outbound:
                if (release)
                    Fall();
                if (LinkSignal != 0)
                {
                    VelocityY = 0x200;
                    anchorY = Y;
                    State = Stage.Anchored;
                }
                else
                    Move();
                break;
            case Stage.Anchored:
                if (release)
                    Fall();
                if (owner.Y - 28 < anchorY)
                    return;
                YRaw = anchorY << 8 & 0xFFFFFF;
                break;
            case Stage.Returning:
                FallStep();
                if (Y > owner.Y - 28)
                {
                    Stop();
                    return;
                }
                break;
        }
        Visible = true;
    }
}
