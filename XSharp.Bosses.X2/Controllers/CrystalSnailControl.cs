namespace XSharp.Bosses.X2;

/// <summary>X2 USA $07:B3D3. One call per dispatched actor update. Positions use
/// unsigned 16.8 coordinates and velocities use signed 8.8 with positive Y upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class CrystalSnailControl
{
    public enum Phase
    {
        Admission, WaitForRoom, Prepare, Drop, Brake, SlowSpin, Align, Bounce, Pause, Emerge,
        Roar, Fill, Idle, Hide, Recoil, Rise, Dive, Open, Fall, Volley, SlowTime,
        Eject, JumpToShell, RunToShell, Rejoin, Defeat, Retired
    }

    public readonly record struct Motion(int X, int Y, short Horizontal, short Upward);
    public readonly record struct Shell(ushort X, bool Landed);
    [XSharp.Serialization.Serializable]
    public readonly record struct Hit(byte Damage, bool DislodgesShell = false)
    {
        public bool? FacingRight { get; init; }
    }

    /// <summary>Contact and optional corrected motion come from the preceding terrain sweep.
    /// WeaponSpawned is the allocation pulse. ForceRush is the room's $1F55 condition.
    /// Damage has already passed the host's weapon table and invulnerability checks.</summary>
    public readonly record struct Input(
        ushort PlayerX, ushort PlayerY, byte Frame, bool Grounded = false, bool Wall = false,
        bool Ceiling = false, Motion? Corrected = null, bool WeaponSpawned = false,
        bool ForceRush = false, Shell? Detached = null, Hit? Damage = null, bool ArmorPush = false,
        bool PlayerDown = false, bool DefeatFinished = false, bool Rematch = false,
        bool AlreadyCleared = false, bool RoomBusy = false, ushort CameraX = 0, ushort CameraY = 0);

    [Flags]
    public enum Request
    {
        None = 0, BeginRoom = 1, SkipCleared = 2, BeginFight = 4, SweepTerrain = 8,
        ShellTrail = 16, StartSlowTime = 32, SlowWorld = 64, SlowPulse = 128,
        EjectionEffect = 256, SpawnShell = 512, RemoveShell = 1024, WallImpact = 2048,
        BeginDefeat = 4096, ContinueDefeat = 8192, AwardCrystalHunter = 16384,
        FinishRematch = 32768
    }

    /// <summary>Requests preserve the two possible cues in call order. Shot directions
    /// are in allocation order. The host stops at the first unavailable child slot.</summary>
    public readonly record struct Burst(ushort X, ushort Y, bool Right, int First, int Second, int Third);
    public struct Output
    {
        public Request Requests;
        public byte Cue, SecondCue;
        public Burst? Shots;
        // $07:C038 copies the center before $07:B696 sweeps the body.
        public Motion? TrailSource;
    }

    public Phase State { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Health { get; private set; }
    public int HurtTicks { get; private set; }
    public int SlowTicks { get; private set; }
    public int Angle { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] public int PublishedAngle { get; private set; }
    [XSharp.Serialization.NamedSnapshotOnly] private bool plume;
    [XSharp.Serialization.NamedSnapshotOnly] private CrystalSnailShellImage pendingShell;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal CrystalSnailShellImage DisplayedShell { get; private set; }
    public int DisplayPose => ShellAnimation && Animation == 1
        ? plume ? 51 : 50
        : CrystalSnailAnimation.Pose(ShellAnimation, Animation, AnimationAge);
    public int SpinRate { get; private set; }
    public int BouncesLeft { get; private set; }
    // The high byte of the rotation increment doubles as the volley counter.
    private int shotCounter;
    public int Animation { get; private set; } = -1;
    public int AnimationAge { get; private set; }
    public bool ShellAnimation { get; private set; }
    public bool Sheltered { get; private set; }
    public bool Separated { get; private set; }
    public bool Right { get; private set; }
    public Motion Position => new(x, y, vx, vy);

    private bool rematch, forceSlow;
    private bool? lastWeaponDirection;
    private int x, y, fallAcceleration, spinPart, noTerrain, attempts, aimOffset, pushTicks;
    private short vx, vy;
    [XSharp.Serialization.NotSerializable] private Output output;

    private ushort X => (ushort) (x >> 8);
    private ushort Y => (ushort) (y >> 8);

    public readonly record struct Contact(Hit? Damage, bool ArmorPush);

    public void ApplyTerrain(Motion corrected) => (x, y, vx, vy) = corrected;

    public Output Advance(Input input, Func<byte> random, Func<Contact>? resolveContacts = null)
    {
        output = default;
        if (State == Phase.Retired)
            return output;
        if (State == Phase.Defeat)
        {
            if (input.DefeatFinished)
            {
                output.Requests = rematch ? Request.FinishRematch : Request.AwardCrystalHunter;
                Change(Phase.Retired);
            }
            else
                output.Requests = Request.ContinueDefeat;
            return output;
        }

        if (input.Corrected is { } motion)
            ApplyTerrain(motion);

        if ((int) State < (int) Phase.Idle)
            EnterRoom(input);
        else
            Fight(input, random, resolveContacts);
        return output;
    }

    private void Change(Phase state)
    {
        State = state;
        Step = 0;
    }

    private void Cue(byte command)
    {
        if (output.Cue == 0)
            output.Cue = command;
        else
            output.SecondCue = command;
    }

    // $2F:C978 and $2F:CB38. State handlers read flags before advancing.
    private void Select(int program, bool shell = false)
    {
        Animation = program;
        ShellAnimation = shell;
        if (shell)
        {
            DisplayedShell = default;
            PublishedAngle = 0;
            plume = false;
        }
        AnimationAge = 0;
    }

    private bool End => (CrystalSnailAnimation.Flags(ShellAnimation, Animation, AnimationAge) & 0x80) != 0;

    private void Move(bool horizontal = true, bool vertical = true)
    {
        if (horizontal)
            x = (x + vx) & 0xFFFFFF;
        if (vertical)
            y = (y - vy) & 0xFFFFFF;
    }

    private void Gravity(bool braking = false)
    {
        vy = (short) (vy + (braking ? fallAcceleration : -fallAcceleration));
        Move();
        // $07:BD8E limits only the high byte after integration.
        if (vy < -0x500)
            vy = (short) (-0x500 + (vy & 255));
    }

    // $07:BDC6 updates the angle after the third part. A triple call advances
    // it once regardless of the current part, including during alignment.
    private void Rotate(int parts = 1)
    {
        bool source = Animation == 1 && CrystalSnailAnimation.Pose(true, Animation, AnimationAge) == 51;
        for (int band = 0; band < parts; band++)
        {
            pendingShell = pendingShell.With(spinPart, new(Angle, source));
            if (++spinPart < 3) continue;
            spinPart = 0;
            // $07:BE4C publishes before $BE58 subtracts the rate.
            // Each band retains the source selected on its own visit.
            DisplayedShell = pendingShell;
            PublishedAngle = Angle;
            plume = source;
            Angle = (Angle - SpinRate) & 511;
            if (((PublishedAngle ^ Angle) & 256) != 0)
                Cue(0x71);
        }
    }

    private void EnterRoom(Input input)
    {
        switch (State)
        {
            case Phase.Admission:
                rematch = input.Rematch;
                if (!rematch && input.AlreadyCleared)
                {
                    output.Requests = Request.SkipCleared;
                    Change(Phase.Retired);
                    return;
                }
                output.Requests = Request.BeginRoom;
                Change(Phase.WaitForRoom);
                return;
            case Phase.WaitForRoom:
                if (!input.RoomBusy)
                    Change(Phase.Prepare);
                return;
            case Phase.Prepare:
                x = ((input.CameraX & 0x1F00) + 208) << 8;
                y = (input.CameraY & 0x1F00) << 8;
                vy = -0x800;
                fallAcceleration = 22;
                noTerrain = 30;
                SpinRate = 42;
                Select(2, shell: true);
                Change(Phase.Drop);
                break;
            case Phase.Drop:
                Rotate();
                if (noTerrain > 0)
                    noTerrain--;
                if ((vy >> 8) == 0)
                {
                    noTerrain = 0;
                    Change(Phase.Brake);
                }
                Gravity(braking: true);
                break;
            case Phase.Brake:
                fallAcceleration = 64;
                Timer = 30;
                Change(Phase.SlowSpin);
                break;
            case Phase.SlowSpin:
                if ((input.Frame & 7) == 0 && --SpinRate < 16)
                {
                    SpinRate = 8;
                    Change(Phase.Align);
                }
                Rotate();
                break;
            case Phase.Align:
                if (Angle + 4 < 16)
                {
                    Angle = vy = 0;
                    BouncesLeft = 5;
                    Change(Phase.Bounce);
                    Rotate(3);
                }
                else
                    Rotate();
                break;
            case Phase.Bounce:
                if (input.Grounded)
                {
                    Cue(0x73);
                    if (--BouncesLeft == 0)
                    {
                        Change(Phase.Pause);
                        break;
                    }
                    vy = (short) (-vy - 3);
                }
                vy = (short) (vy - fallAcceleration);
                Move();
                break;
            case Phase.Pause:
                if (--Timer == 0)
                {
                    Select(8);
                    Change(Phase.Emerge);
                }
                break;
            case Phase.Emerge:
                if (End)
                {
                    Select(2);
                    Change(Phase.Roar);
                }
                AnimationAge++;
                break;
            case Phase.Roar:
                if (AnimationAge == 58)
                    Cue(0x70);
                if (End)
                {
                    Timer = 2;
                    Change(Phase.Fill);
                }
                AnimationAge++;
                break;
            case Phase.Fill:
                if (--Timer != 0)
                    break;
                Timer = 2;
                if (Health == 32)
                {
                    output.Requests |= Request.BeginFight;
                    Change(Phase.Idle);
                }
                else
                {
                    Health++;
                    Cue(0x15);
                }
                break;
        }
        if (noTerrain == 0)
            output.Requests |= Request.SweepTerrain;
    }

    private void Fight(Input input, Func<byte> random, Func<Contact>? resolveContacts)
    {
        bool impact = false;
        switch (State)
        {
            case Phase.Idle:
                Choose(input, random);
                break;
            case Phase.Hide:
            case Phase.Rise:
                Retreat(input, random);
                break;
            case Phase.Recoil:
                if (Step == 0)
                {
                    Right = input.PlayerX >= X;
                    vx = (short) (Right ? -256 : 256);
                    vy = 0x221;
                    Select(Separated ? 16 : 5);
                    Step++;
                }
                else if (End)
                    LandOrFall(input);
                else
                {
                    AnimationAge++;
                    Gravity();
                }
                break;
            case Phase.Dive:
            case Phase.SlowTime:
                SpinAttack(input, random);
                break;
            case Phase.Open:
                if (Step == 0)
                {
                    SpinRate = 32;
                    shotCounter = 0;
                    vy = 0;
                    Step++;
                }
                else if (Step == 1)
                {
                    if (((Angle + 32) & 511) >= 64)
                        Rotate();
                    else
                    {
                        Sheltered = false;
                        Select(input.Grounded ? 8 : 9);
                        Step++;
                    }
                }
                else if (End)
                {
                    Right = input.PlayerX >= X;
                    LandOrFall(input);
                }
                else
                    AnimationAge++;
                break;
            case Phase.Fall:
                if (Step == 0)
                {
                    vx = 0;
                    Select(Separated ? 15 : 3);
                    Step++;
                }
                else if (Step == 1)
                {
                    if (input.Grounded)
                    {
                        Cue(9);
                        Select(Separated ? 13 : 1);
                        Step++;
                    }
                    else
                        Gravity();
                }
                else
                {
                    if (End)
                        Change(Phase.Idle);
                    AnimationAge++;
                }
                break;
            case Phase.Volley:
                Fire(input, random);
                break;
            case Phase.Eject:
                impact = Eject(input);
                break;
            case Phase.JumpToShell:
            case Phase.RunToShell:
                Retrieve(input, random);
                break;
            case Phase.Rejoin:
                if (Step == 0)
                {
                    Separated = false;
                    forceSlow = true;
                    Select(11);
                    Step++;
                }
                else
                {
                    if (End)
                        Change(Phase.Rise);
                    AnimationAge++;
                }
                break;
        }

        // $07:B5E8..B6A2. Resolve the exposed body after the local state,
        // including the forced two-point loss on the ejection wall impact.
        if (!impact && resolveContacts != null)
        {
            var contacts = resolveContacts();
            input = input with { ArmorPush = contacts.ArmorPush, Damage = contacts.Damage };
        }
        if (!Separated && input.ArmorPush)
            pushTicks = 5;
        if (!Sheltered && (impact || input.Damage is { Damage: > 0 }))
        {
            Hit hit = impact ? new Hit(2) : input.Damage.GetValueOrDefault();
            // $07:C007 applies the wall debit without another weapon scan.
            // $07:B638 still reads the direction latched in $1F2D.
            if (!impact) lastWeaponDirection = hit.FacingRight;
            Health = System.Math.Max(0, Health - hit.Damage);
            Cue(0x21);
            if (Health == 0)
            {
                Right = lastWeaponDirection ?? Right;
                Select(Separated ? 23 : 24);
                Change(Phase.Defeat);
                output.Requests |= Request.BeginDefeat | Request.SweepTerrain;
                return;
            }
            // A row-5 follow-up can interrupt ejection during the 90-turn hold.
            // Finish detaching at this position so recovery never follows an absent slot.
            if (State == Phase.Eject && Separated && Step is 1 or 2)
                output.Requests |= Request.SpawnShell;
            bool eject = !Separated && hit.DislodgesShell;
            HurtTicks = eject ? 120 : 60;
            Change(eject ? Phase.Eject : Phase.Recoil);
        }
        if (pushTicks > 0)
        {
            pushTicks--;
            x = (x + (input.PlayerX < X ? 256 : -256)) & 0xFFFFFF;
        }
        if (HurtTicks > 0)
            HurtTicks--;
        if (input.PlayerDown)
            SlowTicks = 1;
        if (SlowTicks > 0)
        {
            if ((SlowTicks & 63) == 0)
                output.Requests |= Request.SlowPulse;
            if (--SlowTicks != 0 && (input.Frame & 1) != 0)
                output.Requests |= Request.SlowWorld;
        }
        output.Requests |= Request.SweepTerrain;
    }

    private void LandOrFall(Input input) => Change(input.Grounded ? Phase.Idle : Phase.Fall);

    private void Choose(Input input, Func<byte> random)
    {
        if (Step == 0)
        {
            Timer = 30;
            Select(Separated ? 12 : 0);
            Step++;
            return;
        }
        if (Separated)
        {
            SeekShell(input);
            return;
        }
        // $07:B6FC falls through the countdown, even on a reactive choice.
        if (HurtTicks == 0)
        {
            if (input.ForceRush)
                Change(Phase.Rise);
            else if (input.WeaponSpawned)
                Change(Health < 10 || (random() & 3) == 0 ? Phase.Rise : Phase.Hide);

            if (--Timer != 0)
                return;
            Timer = 30;
            if ((random() & 3) == 0)
            {
                Change(Phase.Rise);
                Timer--;
                return;
            }
        }
        if (shotCounter >= 4)
        {
            Change(Phase.Rise);
            Timer = (Timer - 1) & 255;
        }
        else
            Change(Phase.Volley);
    }

    private void Fire(Input input, Func<byte> random)
    {
        if (Step == 0)
        {
            shotCounter++;
            Select(HurtTicks == 0 ? 6 : 22);
            Right = input.PlayerX >= X;
            Step++;
            return;
        }
        if (AnimationAge == (Animation == 6 ? 60 : 4))
        {
            Cue(0x42);
            int pattern = random() & 3;
            output.Shots = new Burst((ushort) (X + (Right ? 37 : -37)), Y, Right,
                (pattern + 2) & 3, (pattern + 1) & 3, pattern);
        }
        else if (End)
        {
            Change(Phase.Idle);
            return;
        }
        AnimationAge++;
    }

    private void Retreat(Input input, Func<byte> random)
    {
        switch (Step)
        {
            case 0:
                Select(7);
                Right = input.PlayerX >= X;
                Step++;
                return;
            case 1:
                if (End)
                {
                    Sheltered = true;
                    Select(0, shell: true);
                    Step++;
                }
                AnimationAge++;
                return;
            case 2:
                if (End)
                {
                    Step++;
                    if (State == Phase.Rise)
                    {
                        Timer = (random() & 31) + 16;
                        SpinRate = shotCounter = 0;
                        vy = 0x400;
                        Select(1, shell: true);
                        return;
                    }
                    Timer = 30;
                }
                AnimationAge++;
                return;
            case 3 when State == Phase.Hide:
                Timer = (Timer - 1) & 255;
                if (Timer == 0 || (input.WeaponSpawned && (random() & 7) == 0))
                {
                    Sheltered = false;
                    Select(8);
                    Step++;
                }
                else if (input.WeaponSpawned)
                    Timer = (Timer + 30) & 255;
                return;
            case 3:
                if (--Timer == 0)
                {
                    Change(forceSlow || ((SlowTicks & 255) == 0 && Health < 10)
                        ? Phase.SlowTime : Phase.Dive);
                    SpinRate = 1;
                }
                Move(horizontal: false);
                Trail(input);
                return;
            default:
                if (End)
                    Change(Phase.Idle);
                AnimationAge++;
                return;
        }
    }

    private void Trail(Input input)
    {
        if ((input.Frame & 1) != 0)
            return;
        if ((input.Frame & 31) == 0)
            Cue(0x0B);
        output.TrailSource = Position;
        output.Requests |= Request.ShellTrail;
    }

    private void SpinAttack(Input input, Func<byte> random)
    {
        bool slow = State == Phase.SlowTime;
        switch (Step)
        {
            case 0:
                Select(1, shell: true);
                attempts = Angle = shotCounter = 0;
                SpinRate = 1;
                Step = slow ? 2 : 1;
                return;
            case 1:
                if (End)
                    Step++;
                AnimationAge++;
                Rotate();
                return;
            case 2:
                SpinRate += 2;
                int limit = slow ? 64 : 32;
                if (SpinRate >= limit)
                {
                    SpinRate = shotCounter = limit;
                    if (slow)
                        forceSlow = false;
                    Timer = slow ? (random() & 63) + 60 : 60;
                    Step++;
                }
                Rotate();
                return;
            case 3:
                if (--Timer == 0)
                {
                    Step++;
                    if (slow)
                    {
                        Angle = 0;
                        Rotate(3);
                        return;
                    }
                    SpinRate = shotCounter = 24;
                    aimOffset = random() & 3;
                }
                Rotate();
                return;
        }
        if (slow)
            ReleaseSlowTime(input);
        else
            Dive(input, random);
    }

    private void ReleaseSlowTime(Input input)
    {
        if (Step == 4)
        {
            Sheltered = false;
            Select(9);
            Step++;
            return;
        }
        if (End && Step == 5)
        {
            Select(4);
            Cue(0x70);
            Step++;
        }
        else if (End)
        {
            SlowTicks = 600;
            vy = 0;
            output.Requests |= Request.StartSlowTime;
            LandOrFall(input);
            return;
        }
        AnimationAge++;
    }

    private void Dive(Input input, Func<byte> random)
    {
        if (Step == 4)
        {
            int direction = ((Angle + SpinRate) & 511) >> 4;
            if (!Right)
                direction = 32 - direction;
            int dx = (short) (input.PlayerX - X), dy = (short) (Y - input.PlayerY);
            int target = Aim(dx, dy);
            if (!input.ForceRush && aimOffset == 0)
                target = (target + 3) & 31;
            if (direction == target)
            {
                Step++;
                Timer = (Distance(dx, dy) >> 2) & 255;
                vx = (short) (2 * Component(direction));
                vy = (short) (2 * Component(direction + 8));
            }
            Rotate();
            return;
        }
        // $07:B9D0 submits the current buffer during translation, even
        // when aiming only had time to replace its upper band.
        DisplayedShell = pendingShell;
        if (input.Wall || input.Grounded || input.Ceiling || (Timer = (Timer - 1) & 255) == 0)
        {
            if (++attempts >= 2)
                Change(Phase.Open);
            else
            {
                SpinRate = 24;
                shotCounter = 0;
                Step = 2;
                int mask = 15 >> (Health >> 3);
                if ((random() & mask) == 0)
                    Change(Phase.Open);
            }
        }
        Move();
        Trail(input);
    }

    // $08:DD6A and $06:B04F. Four slope tests followed by octant reflection.
    internal static int Aim(int dx, int dy)
    {
        int minor = System.Math.Abs(dx), major = System.Math.Abs(dy);
        bool horizontal = minor > major;
        if (horizontal)
            (minor, major) = (major, minor);
        int index = 0, scaled = major;
        while (index < 4 && scaled < minor * 8)
        {
            scaled += major * 2;
            index++;
        }
        if (horizontal)
            index = 8 - index;
        if (dy < 0)
            index = 16 - index;
        return dx < 0 ? (32 - index) & 31 : index;
    }

    // $00:CC51. The squared trial stops on equality before committing the step.
    private static int Distance(int dx, int dy)
    {
        int major = System.Math.Abs(dx), minor = System.Math.Abs(dy);
        if (minor > major)
            (minor, major) = (major, minor);
        int shift = 0;
        while (major > 255)
        {
            major >>= 1;
            minor >>= 1;
            shift++;
        }
        int square = (major * major + minor * minor) & 65535;
        while ((major + 1) * (major + 1) < square)
            major++;
        return major << shift;
    }

    // The quarter wave at $06:F324 also gives Y after an eight-step offset.
    internal static int Component(int index)
    {
        ReadOnlySpan<int> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
        int slot = index & 15;
        int magnitude = quarter[slot <= 8 ? slot : 16 - slot];
        return (index & 16) == 0 ? magnitude : -magnitude;
    }

    private bool Eject(Input input)
    {
        switch (Step)
        {
            case 0:
                Separated = true;
                Select(5);
                Step++;
                break;
            case 1:
                if (AnimationAge == 8)
                {
                    Timer = 90;
                    output.Requests |= Request.EjectionEffect;
                    Step++;
                }
                else
                    AnimationAge++;
                break;
            case 2:
                if (--Timer == 0)
                {
                    vx = (short) (Right ? 1024 : -1024);
                    Select(23);
                    output.Requests |= Request.SpawnShell;
                    Step++;
                }
                else if ((Timer & 15) == 0)
                    Cue(0x72);
                break;
            case 3:
                if (input.Wall)
                {
                    output.Requests |= Request.WallImpact;
                    vx = (short) (vx < 0 ? 256 : -256);
                    vy = 1024;
                    Step++;
                }
                Move(vertical: false);
                return input.Wall;
            case 4:
                if (input.Grounded)
                {
                    Cue(9);
                    Select(13);
                    Step++;
                }
                Gravity();
                break;
            case 5:
                if (End)
                    SeekShell(input);
                else
                    AnimationAge++;
                break;
        }
        return false;
    }

    private static Shell ReadShell(Input input) =>
        input.Detached ?? throw new InvalidOperationException("The detached shell must supply its position and floor contact.");

    private void SeekShell(Input input)
    {
        Change(ReadShell(input).Landed && (input.Frame & 1) == 0 ? Phase.RunToShell : Phase.JumpToShell);
    }

    private void Retrieve(Input input, Func<byte> random)
    {
        Shell shell = ReadShell(input);
        bool jump = State == Phase.JumpToShell;
        int delta = (short) (shell.X - X);
        bool near = delta >= -16 && delta < 16;
        switch (Step)
        {
            case 0:
                Select(jump ? 14 : 17);
                if (jump)
                {
                    vx = (short) ((delta & 255) * 4 - (delta < 0 ? 1024 : 0));
                    vy = 2048;
                }
                Right = shell.X >= X;
                Step++;
                return;
            case 1:
                if (End)
                {
                    if (!jump)
                        vx = (short) (Right ? 1024 : -1024);
                    Select(jump ? 15 : 18);
                    Step++;
                }
                AnimationAge++;
                return;
            case 2 when jump:
                if (input.Grounded)
                {
                    Select(13);
                    Cue(9);
                    Step++;
                }
                Gravity();
                return;
            case 2:
                if (!input.Wall && !near)
                    Move(vertical: false);
                else if (!input.Wall && !shell.Landed)
                    Step = 0;
                else
                {
                    Right = !Right;
                    Change(Phase.Rejoin);
                    output.Requests |= Request.RemoveShell;
                }
                return;
            case 3:
                if (!End)
                    AnimationAge++;
                else if (shell.Landed && near)
                {
                    Change(Phase.Rejoin);
                    Separated = false;
                    forceSlow = true;
                    Select(11);
                    output.Requests |= Request.RemoveShell;
                }
                else
                    Change((random() & 3) == 0 ? Phase.RunToShell : Phase.JumpToShell);
                return;
        }
    }
}
