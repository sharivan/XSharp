namespace XSharp.Bosses.X1;

/// <summary>X1 USA event 07. One call is one scheduled object update.
/// Positions are 16.8, velocities signed 8.8 with positive Y speed upward.
/// The host supplies animation markers, resolved terrain, overlaps and allocation.</summary>
[XSharp.Serialization.Serializable]
public sealed class LaunchOctopusControl
{
    public enum Phase { Admission, Entrance, Battle, Defeat, Removed }
    public enum Attack { JumpVolley, Whirlpool, Homing, StandingVolley, Hurt, DisarmedFall }
    public enum ChildKind { Torpedo, Vortex, HomingMissile, ArmFragment }

    [Flags]
    public enum Effects
    {
        None = 0, LockPlayer = 1, UnlockPlayer = 2, Draw = 4, AdvanceAnimation = 8,
        SetAnimation = 16, FillHealth = 32, CheckContact = 64, Capture = 128,
        HoldPlayer = 256, DrainOne = 512, Release = 1024, FinishingHit = 2048,
        SaveAnimation = 4096, ResumeAnimation = 8192, LoseArms = 16384, StartDefeat = 32768,
        ReflectWeapon = 65536, HidePalette = 131072, UseRandom = 262144
    }

    public readonly record struct Child(ChildKind Kind, int Index, ushort X, ushort? Y, bool Right);
    public readonly record struct Terrain(bool Floor = false, bool Ceiling = false,
        int? XSubpixels = null, int? YSubpixels = null);
    public readonly record struct DefeatStep(bool Finished, bool Animate, bool Draw);
    public readonly record struct Input(ushort PlayerX, ushort PlayerY = 0, byte PlayerHealth = 32,
        byte Random = 0, byte Marker = 0, bool NewPose = false, byte? WeaponIndex = null,
        bool CanCapture = false, bool EscapeInput = false, bool AlreadyCleared = false,
        bool Rematch = false, DefeatStep Defeat = default, bool CancelCapture = false, int CustomDamage = 0)
    {
        internal IFrame? Frame { get; init; }
    }

    // Only synchronous services. No callbacks or engine references survive an update.
    internal interface IFrame
    {
        byte RandomByte();
        void Select(byte selector, bool save);
        Input Animate(Input input);
        bool CanCapture();
        Input AfterMotion(Input input);
    }

    public Phase State { get; private set; }
    public Attack Action { get; private set; }
    public byte Step { get; private set; }
    public byte Selector { get; private set; }
    public int XSubpixels { get; private set; }
    public int YSubpixels { get; private set; }
    public ushort X => (ushort) (XSubpixels >> 8);
    public ushort Y => (ushort) (YSubpixels >> 8);
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Gravity { get; private set; }
    public bool Right { get; private set; }
    public ushort Timer { get; private set; }
    public byte Health { get; private set; }
    public byte CutterHitsLeft { get; private set; } = 3;
    public bool Disarmed => CutterHitsLeft == 0;
    public byte Recovery { get; private set; }
    public byte DrainClock { get; private set; }
    public bool VortexActive { get; private set; }
    public bool ExtendedCollider { get; private set; }
    public byte Resistance => ExtendedCollider ? (byte) 0 : Recovery > 0 ? (byte) 5 : (byte) 12;
    private Attack interrupted;
    private byte savedSelector;

    private LaunchOctopusControl() { }

    public LaunchOctopusControl(ushort x, ushort y, bool right = false)
    {
        XSubpixels = x << 8;
        YSubpixels = y << 8;
        Right = right;
    }

    // $81:C9F7 chooses near, far, middle in that table order. Rows $86:C625..C6E4.
    public static Attack Choose(int distance, bool disarmed, byte random)
    {
        int roll = random & 31;
        if (disarmed)
            return roll < (distance < 80 ? 11 : distance < 128 ? 21 : 14)
                ? Attack.JumpVolley : Attack.StandingVolley;
        (int jump, int whirl, int homing) = distance < 80 ? (6, 10, 24)
            : distance < 128 ? (14, 20, 28) : (6, 20, 26);
        return roll < jump ? Attack.JumpVolley : roll < whirl ? Attack.Whirlpool
            : roll < homing ? Attack.Homing : Attack.StandingVolley;
    }

    // Normal resistance row 12. Row 5 ignores ordinary hits, row 0 reflects them.
    internal int WeaponDamage(byte index) => index switch
    {
        >= 30 => throw new ArgumentOutOfRangeException(nameof(index)),
        27 => 127,
        _ when ExtendedCollider => index == 28 ? 16 : 0,
        _ when Recovery != 0 => 0,
        4 => 32,
        18 => 4,
        2 or 3 or 9 => 3,
        1 or 5 or 6 or 16 or 17 or 19 or 20 or 21 or 22 or 23 => 2,
        _ => 1
    };

    /// <summary>Marker is the animation flag byte after this update's advance.
    /// WeaponIndex is an overlapping X1 attack after the host's receiver gates.
    /// CanCapture includes the player's status, room lock and hitbox tests.</summary>
    public Effects Advance(Input input, Func<LaunchOctopusControl, Terrain>? resolve = null,
        Func<Child, bool>? allocate = null)
    {
        Effects result = Effects.None;
        switch (State)
        {
            case Phase.Admission:
                if (Step == 0)
                {
                    if (!input.Rematch && input.AlreadyCleared)
                    {
                        State = Phase.Removed;
                        return result;
                    }
                    Timer = 60;
                    Step = 1;
                    result |= Effects.LockPlayer;
                }
                if (--Timer == 0)
                {
                    State = Phase.Entrance;
                    Step = 0;
                }
                return result;
            case Phase.Entrance:
                Entrance();
                return result | Effects.Draw;
            case Phase.Battle:
                Battle();
                input = input.Frame?.AfterMotion(input) ?? input;
                Receive();
                return result | Effects.Draw;
            case Phase.Defeat:
                // $84:A66D owns common defeat progression and room handoff.
                if (input.Defeat.Finished)
                    State = Phase.Removed;
                else
                {
                    if (input.Defeat.Animate)
                        Animate();
                    if (input.Defeat.Draw)
                        result |= Effects.Draw;
                }
                return result;
            default:
                return result;
        }

        void Animate()
        {
            result |= Effects.AdvanceAnimation;
            input = input.Frame?.Animate(input) ?? input;
        }

        void Select(byte selector)
        {
            input.Frame?.Select(selector, (result & Effects.SaveAnimation) != 0);
            Selector = selector;
            result |= Effects.SetAnimation;
        }

        void Pose(int index)
        {
            ReadOnlySpan<byte> selectors = Disarmed ? [13, 19, 11, 12, 14] : [1, 15, 10, 4, 5];
            Select(selectors[index]);
        }

        void Face() => Right = input.PlayerX >= X;

        void Move(bool verticalOnly = false)
        {
            if (!verticalOnly)
            {
                Upward = unchecked((short) (Upward - Gravity));
                XSubpixels = (XSubpixels + Horizontal) & 0xFFFFFF;
            }
            YSubpixels = (YSubpixels - Upward) & 0xFFFFFF;
        }

        Terrain Resolve()
        {
            Terrain t = resolve?.Invoke(this) ?? default;
            XSubpixels = (t.XSubpixels ?? XSubpixels) & 0xFFFFFF;
            YSubpixels = (t.YSubpixels ?? YSubpixels) & 0xFFFFFF;
            return t;
        }

        void NextAttack()
        {
            result |= Effects.UseRandom;
            Action = Choose(System.Math.Abs(X - input.PlayerX), Disarmed, input.Frame?.RandomByte() ?? input.Random);
            Step = 0;
        }

        void Entrance()
        {
            switch (Step)
            {
                case 0:
                    Step = 2;
                    Pose(1);
                    YSubpixels = (YSubpixels - (16 << 8)) & 0xFFFFFF;
                    Upward = -256;
                    Timer = 40;
                    break;
                case 2:
                    Move(verticalOnly: true);
                    Animate();
                    if ((Timer == 0 || --Timer == 0) && Resolve().Floor)
                    {
                        Step = 4;
                        Select(2);
                    }
                    break;
                case 4:
                    Animate();
                    if ((++Timer & 1) != 0)
                    {
                        result |= Effects.FillHealth;
                        if (++Health == 32)
                            Step = 6;
                    }
                    break;
                case 6:
                    Animate();
                    if ((input.Marker & 128) != 0)
                    {
                        State = Phase.Battle;
                        Action = Attack.JumpVolley;
                        Step = 0;
                        result |= Effects.UnlockPlayer;
                    }
                    break;
            }
        }

        void Battle()
        {
            switch (Action)
            {
                case Attack.JumpVolley:
                    JumpVolley();
                    break;
                case Attack.Whirlpool:
                    Whirlpool();
                    break;
                case Attack.Homing:
                    Homing();
                    break;
                case Attack.StandingVolley:
                    if (Step == 0)
                    {
                        Face();
                        Step = 2;
                        Pose(3);
                    }
                    else if (Step == 2)
                    {
                        Animate();
                        MarkerVolley();
                    }
                    else
                        WaitAfterVolley();
                    break;
                case Attack.Hurt:
                    Animate();
                    if ((input.Marker & 128) != 0)
                    {
                        Action = interrupted;
                        Selector = savedSelector;
                        result |= Effects.ResumeAnimation;
                    }
                    break;
                case Attack.DisarmedFall:
                    if (Step == 0)
                    {
                        Pose(1);
                        Upward = Horizontal = 0;
                        Gravity = 44;
                        Step = 1;
                    }
                    Animate();
                    Move();
                    if (Resolve().Floor)
                        NextAttack();
                    break;
            }
        }

        void JumpVolley()
        {
            if (Step == 0)
            {
                result |= Effects.UseRandom;
                Step = 2;
                Horizontal = Right ? (short) 384 : (short) -384;
                Upward = ((input.Frame?.RandomByte() ?? input.Random) & 3) switch { 0 => 1222, 1 => 1365, 2 => 1493, _ => 1611 };
                Gravity = 44;
                Pose(2);
                return;
            }

            Face();
            switch (Step)
            {
                case 2:
                    Animate();
                    if (input.Marker != 0)
                    {
                        Volley();
                        Step = 4;
                    }
                    break;
                case 4:
                    Move();
                    Resolve();
                    Animate();
                    MarkerVolley();
                    break;
                case 6:
                    Move();
                    if (Resolve().Floor)
                    {
                        Step = 8;
                        Pose(0);
                        Timer = 30;
                    }
                    break;
                case 8:
                    WaitAfterVolley();
                    break;
            }
        }

        void WaitAfterVolley()
        {
            Animate();
            if (--Timer == 0)
                NextAttack();
        }

        void MarkerVolley()
        {
            if (!input.NewPose || input.Marker == 0)
                return;
            if ((input.Marker & 128) == 0)
                Volley();
            else if (Action == Attack.JumpVolley)
            {
                Step = 6;
                Pose(1);
            }
            else
            {
                Step = 4;
                Pose(0);
                Timer = 30;
            }
        }

        void Volley()
        {
            int dx = (input.Marker & 1) == 0 ? 6 : -11;
            ushort startX = unchecked((ushort) (X + (Right ? -dx : dx)));
            ushort startY = unchecked((ushort) (Y - 7));
            for (int i = 2; i >= 0; i--)
                if (allocate?.Invoke(new(ChildKind.Torpedo, i, startX, startY, Right)) != true)
                    break;
        }

        void Homing()
        {
            if (Step == 0)
            {
                Step = 2;
                Select(3);
                return;
            }
            Animate();
            if (Step == 2)
            {
                Face();
                if (input.Marker == 0)
                    return;
                Step = 4;
                for (int i = 3; i >= 0; i--)
                {
                    (int dx, int dy) = i switch { 3 => (35, 13), 2 => (-34, 13), 1 => (53, -2), _ => (-54, -2) };
                    if (allocate?.Invoke(new(ChildKind.HomingMissile, i, unchecked((ushort) (X + dx)),
                            unchecked((ushort) (Y + dy)), (i & 1) != 0)) != true)
                        break;
                }
            }
            else if ((input.Marker & 128) != 0)
                NextAttack();
        }

        void Whirlpool()
        {
            switch (Step)
            {
                case 0:
                    Step = 2;
                    Face();
                    Pose(1);
                    int speed = ((System.Math.Abs(input.PlayerX - X) & 255) << 8) / 42;
                    Horizontal = (short) (Right ? speed : -speed);
                    Upward = 1824;
                    Gravity = 44;
                    break;
                case 2:
                    Animate();
                    Move();
                    Resolve();
                    if (Upward >= 0)
                        break;
                    Step = 4;
                    Select(7);
                    Timer = 72;
                    Upward = -256;
                    Horizontal = 0;
                    ExtendedCollider = VortexActive = true;
                    // The vortex reads its own Y from the camera.
                    allocate?.Invoke(new(ChildKind.Vortex, 0, X, null, Right));
                    break;
                case 4:
                    Animate();
                    Move(verticalOnly: true);
                    if (Resolve().Floor)
                        Rise();
                    else if (input.PlayerHealth > 0 && input.PlayerY >= Y && (input.Frame?.CanCapture() ?? input.CanCapture))
                    {
                        Step = 6;
                        Select(9);
                        Timer = 481;
                        DrainClock = 32;
                        VortexActive = false;
                        result |= Effects.Capture;
                    }
                    break;
                case 6:
                    if (input.CancelCapture)
                    {
                        result |= Effects.Release;
                        Rise();
                        break;
                    }
                    result |= Effects.HoldPlayer;
                    Animate();
                    // $81:C7C4 subtracts 16 on an escape press, saturating only
                    // on borrow. The final 16-bit decrement is unconditional.
                    if (input.EscapeInput)
                        Timer = Timer < 16 ? (ushort) 1 : (ushort) (Timer - 16);
                    Timer = unchecked((ushort) (Timer - 1));
                    if (Timer == 0)
                    {
                        result |= Effects.Release;
                        YSubpixels = (YSubpixels - (8 << 8)) & 0xFFFFFF;
                        Rise();
                    }
                    else if (--DrainClock == 0)
                    {
                        if (input.PlayerHealth == 1)
                        {
                            result |= Effects.FinishingHit;
                            Rise();
                        }
                        else
                        {
                            result |= Effects.DrainOne;
                            if (Health < 32)
                                Health++;
                            DrainClock = 32;
                        }
                    }
                    break;
                case 8:
                    Move(verticalOnly: true);
                    Animate();
                    if (!Resolve().Ceiling)
                        break;
                    Step = 10;
                    VortexActive = ExtendedCollider = false;
                    Pose(1);
                    Upward = 0;
                    Gravity = 44;
                    break;
                case 10:
                    Face();
                    Animate();
                    Move();
                    if (Resolve().Floor)
                        NextAttack();
                    break;
            }
        }

        void Rise()
        {
            DrainClock = 0;
            Upward = 512;
            Select(8);
            Step = 8;
        }

        void Receive()
        {
            if (input.WeaponIndex.HasValue || input.CustomDamage > 0)
            {
                int damage = input.WeaponIndex is byte weapon ? WeaponDamage(weapon)
                    : ExtendedCollider || Recovery > 0 ? 0 : input.CustomDamage;
                if (damage == 0 && ExtendedCollider)
                    result |= Effects.ReflectWeapon;
                if (damage >= Health)
                {
                    Health = 0;
                    State = Phase.Defeat;
                    Step = 0;
                    Pose(4);
                    result |= Effects.StartDefeat;
                    return;
                }
                Health -= (byte) damage;
                if (damage > 0 && Recovery == 0)
                {
                    Recovery = 60;
                    interrupted = Action;
                    savedSelector = Selector;
                    Action = Attack.Hurt;
                    result |= Effects.SaveAnimation;
                    if ((input.WeaponIndex is 13 or 22) && !Disarmed && --CutterHitsLeft == 0)
                    {
                        result |= Effects.LoseArms;
                        Pose(4);
                        savedSelector = Selector;
                        interrupted = Attack.DisarmedFall;
                        Step = 0;
                        for (int i = 3; i >= 0; i--)
                            if (allocate?.Invoke(new(ChildKind.ArmFragment, i, X, Y, Right)) != true)
                                break;
                    }
                    else
                        Pose(4);
                }
            }
            if (Recovery > 0 && (--Recovery & 3) == 0)
                result |= Effects.HidePalette;
            if (DrainClock == 0)
                result |= Effects.CheckContact;
        }
    }

    /// <summary>$87:83FF. The host applies the signed pull to the player's
    /// subpixel X coordinate. Marker timing belongs to the animation player.</summary>
    [XSharp.Serialization.Serializable]
    public sealed class Vortex
    {
        public readonly record struct Update(int Pull, bool Pulse);
        public ushort X { get; }
        public ushort Y { get; }
        public byte Selector { get; private set; }
        public byte PulseClock { get; private set; } = 2;
        public bool Finished { get; private set; }

        private Vortex() { }

        public Vortex(ushort x, ushort viewTop)
        {
            X = x;
            Y = unchecked((ushort) (viewTop + 80));
        }

        public Update Advance(ushort playerX, bool animationEnded, bool parentAlive, bool active)
        {
            if (Finished)
                return default;
            if (Selector == 2)
            {
                Finished = animationEnded;
                return default;
            }
            bool pulse = --PulseClock == 0;
            if (pulse)
                PulseClock = 30;
            if (Selector == 0)
            {
                if (animationEnded)
                    Selector = 1;
                return new(0, pulse);
            }
            // This update still pulls before the owner is tested.
            short distance = unchecked((short) (X - playerX));
            if (!parentAlive || !active)
                Selector = 2;
            return new(System.Math.Sign(distance) * 384, pulse);
        }
    }

    /// <summary>Moving shots only. Vortex and arm effects use other pools.
    /// Contacts are resolved by the host after movement and before culling.</summary>
    [XSharp.Serialization.Serializable]
    public sealed class Projectile
    {
        public enum Outcome { Alive, Retired, Exploded }
        public readonly record struct Contact(bool HitPlayer, bool HitWeapon, bool InView);

        public ChildKind Kind { get; }
        public int Index { get; }
        public int XSubpixels { get; private set; }
        public int YSubpixels { get; private set; }
        public short Horizontal { get; private set; }
        public short Upward { get; private set; }
        public int Heading { get; private set; }
        public byte Selector { get; private set; }
        public bool Locked { get; private set; }
        public Outcome Status { get; private set; }

        private Projectile() { }

        public Projectile(Child child, byte fractionX = 0, byte fractionY = 0)
        {
            Kind = child.Kind;
            Index = child.Index;
            XSubpixels = (child.X << 8) | fractionX;
            YSubpixels = ((child.Y ?? throw new ArgumentException("Missing projectile origin.", nameof(child))) << 8) | fractionY;
            if (Kind == ChildKind.Torpedo)
            {
                SetHeading((child.Right ? 8 : 24) + Index - 1);
                if (Upward == 0)
                    Upward = 64;
                Selector = 16;
            }
            else if (Kind == ChildKind.HomingMissile)
            {
                bool right = (Index & 1) != 0;
                SetHeading(right ? 8 : 24);
                Selector = right ? (byte) 33 : (byte) 25;
            }
            else
                throw new ArgumentException("Not a moving shot.", nameof(child));
        }

        // $86:EE37 is symmetric across the axes.
        private static short Component(int angle)
        {
            ReadOnlySpan<short> quadrant = [0, 124, 228, 307, 361, 409, 457, 496, 512];
            int index = angle & 15;
            int value = quadrant[index <= 8 ? index : 16 - index];
            return (short) ((angle & 16) != 0 ? -value : value);
        }

        private void SetHeading(int angle)
        {
            Heading = angle & 31;
            Horizontal = Component(Heading);
            Upward = Component(Heading + 8);
        }

        // $84:A07C counts odd multiples of the major axis, up to four.
        private int Bearing(ushort playerX, ushort playerY)
        {
            int dx = unchecked((short) (playerX - (XSubpixels >> 8)));
            int dy = unchecked((short) ((YSubpixels >> 8) - playerY));
            int x = System.Math.Abs(dx), y = System.Math.Abs(dy);
            int major = System.Math.Max(x, y), minor = System.Math.Min(x, y);
            int angle = 0;
            while (angle < 4 && ((major * (2 * angle + 1)) & 65535) < ((minor * 8) & 65535))
                angle++;
            if (x > y)
                angle = 8 - angle;
            if (dy < 0)
                angle = 16 - angle;
            return (dx < 0 ? -angle : angle) & 31;
        }

        public Outcome Advance(ushort playerX, ushort playerY, bool oddFrame, bool parentAlive,
            Func<Projectile, Contact> checkContact)
        {
            if (Status != Outcome.Alive)
                return Status;
            if (Kind == ChildKind.HomingMissile && !parentAlive)
                return Status = Outcome.Retired;

            if (Kind == ChildKind.Torpedo || Locked)
            {
                int factor = Locked ? 16 : 32;
                int ax = Component(Heading) / factor;
                int ay = Component(Heading + 8) / factor;
                if (Kind == ChildKind.Torpedo && ay == 0)
                    ay = 2;
                Horizontal = unchecked((short) (Horizontal + ax));
                Upward = unchecked((short) (Upward + ay));
            }
            XSubpixels = (XSubpixels + Horizontal) & 0xFFFFFF;
            YSubpixels = (YSubpixels - Upward) & 0xFFFFFF;

            if (Kind == ChildKind.HomingMissile && !Locked && oddFrame != ((Index & 1) != 0))
            {
                int delta = Bearing(playerX, playerY) - Heading;
                if (delta == 0)
                    Locked = true;
                else
                {
                    SetHeading(Heading + ((delta & 16) == 0 ? 1 : -1));
                    Selector = (byte) (21 + ((Heading ^ 31) >> 1));
                }
            }
            var contact = checkContact(this);
            if (contact.HitWeapon || (Kind == ChildKind.Torpedo && contact.HitPlayer))
                Status = Outcome.Exploded;
            else if (contact.HitPlayer || !contact.InView)
                Status = Outcome.Retired;
            return Status;
        }
    }
}
