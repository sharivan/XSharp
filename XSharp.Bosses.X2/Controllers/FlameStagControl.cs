namespace XSharp.Bosses.X2;

/// <summary>X2 object $38, body role. Coordinates are in 1/256 pixels, positive Y down.
/// The host owns terrain correction, slot allocation, collision acceptance and shared effects.</summary>
[XSharp.Serialization.Serializable]
public sealed class FlameStagControl
{
    public enum Behavior { Entry, Decide, Recoil, WallJump, Dash, WallRise, Volley, Grab, Defeat, Removed }
    public enum Step
    {
        Start, Load, Enter, Wall, Land, Roar, Fill, Jump, Air, Turn, DropTurn, Drop,
        Windup, Rush, Rise, FirstShot, Gap, SecondShot, Rest, Catch, Hold, Carry, Apex,
        Slam, Bounce, Freeze, BeginEffect, WaitForCue, WaitForEnd, Fade, Finish
    }

    public enum Pose : byte
    {
        Idle = 0, Charge = 2, Dash = 4, Raise = 6, Swing = 7, Jump = 11, Air = 12,
        Wall = 13, Cling = 14, Rise = 15, Land = 16, Apex = 17, Slam = 18, Hurt = 20, Bounce = 22
    }

    // Body collision descriptor selectors at $06:D044..D06B.
    public enum Shape { Standing, Air, Dash, Carry }
    public enum Child { HeadFlame, DashFlame, RisingFlame, FirstShot, SecondShot, GrabFlame, Trail }

    [Flags]
    public enum Signal
    {
        None = 0, LockPlayer = 1, UnlockPlayer = 2, SetupStage = 4, HealthTick = 8,
        PlayRush = 16, PlayShot = 32, PlayCarry = 64, PlayHit = 128,
        GrabPlayer = 256, ReleasePlayer = 512, LiftPlayer = 1024, AttachPlayer = 2048,
        Shake = 4096, SlamDamage = 8192, Freeze = 16384, BeginEffect = 32768,
        RequestExplosion = 65536, PlayDefeat = 131072, StageClear = 262144, RematchClear = 524288
    }

    [XSharp.Serialization.Serializable]
    public readonly record struct Hit(byte HealthAfterHit, byte Weapon, bool FacingRight);
    public readonly record struct Input(int PlayerX, int PlayerY, int ArenaTop)
    {
        // Player and arena coordinates are integer pixels. Random is consumed only on request.
        public byte Random { get; init; }
        public Func<byte> NextRandom { get; init; }
        public Func<int, int, bool> CheckBelowGrab { get; init; }
        public Func<(bool Contact, Hit? Damage)> ResolveContacts { get; init; }
        public byte Frame { get; init; }
        public bool PlayerBusy { get; init; }
        public bool AlreadyCleared { get; init; }
        public bool Loading { get; init; }
        public bool OffScreen { get; init; }
        public bool AttackSlotsFull { get; init; }
        public bool TrailActive { get; init; }
        public bool AcceptedContact { get; init; }
        public Hit? AcceptedHit { get; init; }
        public bool PlayerDead { get; init; }
        public bool PlayerGrounded { get; init; }
        public bool SolidBelowGrab { get; init; }
        public byte DefeatEffectStatus { get; init; }
    }

    public readonly record struct Probe(int PreviousX256, int PreviousY256, int X256, int Y256,
        short Upward, bool FacingRight, Shape Collider);
    public readonly record struct Contact(int X256, int Y256, bool Wall = false, bool Floor = false);
    public readonly record struct Request(Child Kind, int X, int Y, bool FacingRight);
    public struct Output
    {
        public bool ConsumeRandom { get; internal set; }
        public Signal Signals { get; internal set; }
        public Request? Spawn { get; internal set; }
        public int RequestedPlayerDamage => (Signals & Signal.SlamDamage) == 0 ? 0 : 5;
        public int? PlayerX { get; internal set; }
        public int? PlayerY { get; internal set; }
    }

    public byte Stage { get; }
    public Behavior Mode { get; private set; }
    public Step Phase { get; private set; }
    public Pose Animation { get; private set; }
    public int AnimationAge { get; private set; }
    public Shape Collider { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public bool FacingRight { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public byte Gravity { get; private set; }
    public byte Health { get; private set; }
    public byte ContactDamage { get; private set; }
    public int Timer { get; private set; }
    public int Flash { get; private set; }
    public int WeaponDamageRow { get; private set; }
    public int Recovery { get; private set; }
    public int ForceJump { get; private set; }
    public bool Powered { get; private set; }
    public bool SuppressHeadFlame { get; private set; }

    private bool reverseNextJump, contacted, rising, attached, released;
    private int liftTicks;
    private short jumpSpeed;

    public FlameStagControl(byte stage)
    {
        Stage = stage;
    }

    public Output Advance(Input input, Func<Probe, Contact> terrain)
    {
        Output result = default;
        switch (Mode)
        {
            case Behavior.Entry:
                Enter(input, terrain, ref result);
                break;
            case Behavior.Defeat:
                Defeat(input, terrain, ref result);
                break;
            case Behavior.Removed:
                break;
            default:
                Fight(input, terrain, ref result);
                break;
        }
        return result;
    }

    // $04:BEB4..C08B. The room-loading gate and the first movement occupy separate updates.
    private void Enter(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        switch (Phase)
        {
            case Step.Start:
                if (Stage != 4 && input.PlayerBusy)
                    return;
                if (Stage != 12 && input.AlreadyCleared)
                {
                    Finish(ref result);
                    return;
                }
                Phase = Step.Load;
                result.Signals = Signal.LockPlayer;
                if (Stage != 12)
                    result.Signals |= Signal.SetupStage;
                return;
            case Step.Load:
                if (input.Loading)
                    return;
                Powered = Stage != 4;
                ContactDamage = 2;
                Collider = Shape.Air;
                X256 = input.PlayerX << 8;
                Y256 = (input.PlayerY - 128) << 8;
                FacingRight = true;
                Horizontal = 0x700;
                Gravity = 64;
                Phase = Step.Enter;
                Select(Pose.Air);
                result.Spawn = Spawn(Child.HeadFlame);
                return;
            case Step.Enter:
                var contact = Move(terrain);
                LimitFall(0x600);
                if (contact.Floor)
                {
                    Phase = Step.Land;
                    Select(Pose.Land);
                }
                else if (contact.Wall)
                {
                    Phase = Step.Wall;
                    Select(Pose.Wall);
                }
                break;
            case Step.Wall:
                if (Marker)
                {
                    Phase = Step.Enter;
                    FacingRight = !FacingRight;
                    Horizontal = -0x480;
                    Upward = 0;
                    Select(Pose.Air);
                }
                break;
            case Step.Land:
                if (Marker)
                {
                    Phase = Step.Roar;
                    Select(Pose.Raise);
                }
                break;
            case Step.Roar:
                if (Marker)
                {
                    Phase = Step.Fill;
                    Timer = 60;
                    Select(Pose.Swing);
                }
                break;
            case Step.Fill:
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health < 32)
                    {
                        Health++;
                        result.Signals = Signal.HealthTick;
                        return;
                    }
                    Start(Behavior.WallJump);
                    Select(Pose.Idle);
                    result.Signals = Signal.UnlockPlayer;
                }
                break;
        }
        Tick();
    }

    // $04:C08C..C124 runs collision services after the current behavior and timer decrements.
    private void Fight(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        switch (Mode)
        {
            case Behavior.Decide:
                if (Health < 16)
                    Powered = true;
                ContactDamage = 2;
                Collider = Shape.Standing;
                result.ConsumeRandom = true;
                Start(Choose(input.NextRandom?.Invoke() ?? input.Random, Y - input.PlayerY, Powered, input.OffScreen, ForceJump != 0));
                Select(Pose.Idle);
                break;
            case Behavior.Recoil:
                Recoil(input, terrain, ref result);
                break;
            case Behavior.WallJump:
            case Behavior.WallRise:
                Jump(input, terrain, ref result);
                break;
            case Behavior.Dash:
            case Behavior.Grab:
                Rush(input, terrain, ref result);
                break;
            case Behavior.Volley:
                Volley(input, ref result);
                break;
        }

        if (Recovery > 0)
            Recovery--;
        if (ForceJump > 0)
            ForceJump--;
        WeaponDamageRow = FlameStagContact.Receiver(Flash);
        var collision = input.ResolveContacts?.Invoke() ?? (Contact: input.AcceptedContact, Damage: input.AcceptedHit);
        contacted = collision.Contact;
        if (collision.Damage is { } hit)
        {
            Health = (byte) (hit.HealthAfterHit & 0x7F);
            result.Signals |= Signal.PlayHit;
            if (Health == 0)
            {
                FacingRight = hit.FacingRight;
                SuppressHeadFlame = false;
                Start(Behavior.Defeat);
                result.Signals |= Signal.ReleasePlayer | Signal.LockPlayer;
                return;
            }
            Flash = 60;
            if (FlameStagContact.IsWeakness(hit.Weapon))
            {
                FacingRight = hit.FacingRight;
                Start(Behavior.Recoil);
            }
        }
        if (Flash > 0)
            Flash--;
    }

    // $04:C133 and $06:D07C. Later row overrides take priority.
    public static Behavior Choose(byte random, int heightAboveBoss, bool powered, bool offScreen, bool forceJump)
    {
        int draw = random & 15;
        if (forceJump)
            return Behavior.WallJump;
        if (offScreen)
            return draw < 8 ? Behavior.WallJump : Behavior.WallRise;
        if (heightAboveBoss >= 56)
            return draw < 5 ? Behavior.WallJump : draw < 12 ? Behavior.WallRise : Behavior.Volley;
        if (powered)
            return draw switch
            {
                < 2 => Behavior.WallJump, < 5 => Behavior.Dash, < 8 => Behavior.Volley, _ => Behavior.Grab
            };
        return draw < 4 ? Behavior.WallJump : draw < 12 ? Behavior.Dash : Behavior.Volley;
    }

    private void Recoil(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        if (Phase == Step.Start)
        {
            result.Signals |= Signal.ReleasePlayer;
            SuppressHeadFlame = true;
            reverseNextJump = true;
            ContactDamage = 2;
            Phase = Step.Air;
            Recovery = 64;
            ForceJump = 60;
            FacingRight = X < input.PlayerX;
            Horizontal = (short) (FacingRight ? -256 : 256);
            Upward = 0x221;
            Gravity = 64;
            Select(Pose.Hurt);
        }
        if (Phase == Step.Air)
        {
            Contact contact = Move(terrain, limitBeforeProbe: 0x800);
            if (contact.Floor)
            {
                Upward = 0;
                Phase = Step.Land;
                Select(Pose.Idle);
            }
            else if (contact.Wall)
                Horizontal = 0;
        }
        else if (Marker)
        {
            Start(Behavior.Volley);
            Recovery = ForceJump = 0;
            Flash = 60;
            SuppressHeadFlame = false;
        }
        Tick();
    }

    // $04:C2FB and C51B share the descending wall turns and landing.
    private void Jump(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        switch (Phase)
        {
            case Step.Start:
                FacingRight = X < input.PlayerX;
                if (Mode == Behavior.WallJump && reverseNextJump)
                {
                    FacingRight = !FacingRight;
                    reverseNextJump = false;
                }
                Horizontal = jumpSpeed = (short) (FacingRight ? 0x700 : -0x700);
                Upward = 0x500;
                Gravity = 64;
                Phase = Step.Jump;
                Select(Pose.Jump);
                break;
            case Step.Jump:
                if (Marker)
                {
                    Phase = Step.Air;
                    Collider = Shape.Air;
                    Select(Pose.Air);
                }
                break;
            case Step.Air:
                if (!Move(terrain).Wall)
                    break;
                if (Mode == Behavior.WallRise)
                {
                    Phase = Step.Rise;
                    Horizontal = 0;
                    Upward = 0x700;
                    rising = false;
                    Select(Pose.Cling);
                }
                else
                {
                    Phase = Y - 64 < input.ArenaTop || input.PlayerY - Y >= 128 ? Step.DropTurn : Step.Turn;
                    Select(Pose.Wall);
                }
                break;
            case Step.Rise:
                if (!Marker)
                    break;
                if (!rising)
                {
                    rising = true;
                    Select(Pose.Rise);
                    if (input.AttackSlotsFull)
                        break;
                    result.Spawn = Spawn(Child.RisingFlame);
                }
                Integrate(false);
                if (Y + 96 < input.PlayerY)
                {
                    Phase = Step.DropTurn;
                    Select(Pose.Wall);
                    result.Signals |= Signal.PlayRush;
                }
                break;
            case Step.Turn:
            case Step.DropTurn:
                if (Marker)
                {
                    bool drop = Phase == Step.DropTurn;
                    Phase = drop ? Step.Drop : Step.Air;
                    FacingRight = !FacingRight;
                    Horizontal = jumpSpeed = (short) -jumpSpeed;
                    Upward = (short) (drop ? 0 : 0x600);
                    Select(Pose.Air);
                }
                break;
            case Step.Drop:
                Contact contact = Move(terrain);
                LimitFall(0x600);
                if (contact.Floor)
                {
                    Phase = Step.Land;
                    Select(Pose.Land);
                }
                else if (contact.Wall)
                {
                    Phase = Step.DropTurn;
                    Select(Pose.Wall);
                }
                break;
            case Step.Land:
                if (Marker)
                    Start(Behavior.Decide);
                break;
        }
        Tick();
    }

    // $04:C454 and C6D3. Both opening allocations retry before starting the windup.
    private void Rush(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        bool grab = Mode == Behavior.Grab;
        switch (Phase)
        {
            case Step.Start:
                if (input.AttackSlotsFull)
                    return;
                result.Spawn = Spawn(grab ? Child.GrabFlame : Child.DashFlame);
                Phase = Step.Windup;
                Timer = grab ? 40 : 20;
                liftTicks = 49;
                attached = released = false;
                Select(Pose.Charge);
                return;
            case Step.Windup:
                if (--Timer == 0)
                {
                    Phase = Step.Rush;
                    Select(Pose.Dash);
                    result.Signals |= Signal.PlayRush;
                    if (!grab)
                    {
                        result.ConsumeRandom = true;
                        Timer = 16 + 8 * ((input.NextRandom?.Invoke() ?? input.Random) & 3);
                    }
                    Collider = Shape.Dash;
                    FacingRight = input.PlayerX >= X;
                    int speed = grab ? 0x440 : 0x400;
                    Horizontal = (short) (FacingRight ? speed : -speed);
                    Upward = 0;
                }
                break;
            case Step.Rush:
                if ((input.Frame & 3) == 0)
                    result.Spawn = Spawn(Child.Trail, FacingRight ? -22 : 22, 9);
                if (!grab && --Timer == 0)
                {
                    Recovery = 64;
                    Start(Behavior.WallJump);
                    break;
                }
                int oldX = X256, oldY = Y256;
                Integrate(false);
                if (grab && FlameStagContact.CanCatch(contacted, FacingRight, X, input.PlayerX))
                {
                    Phase = Step.Catch;
                    Select(Pose.Swing);
                    // $08:D963 returns accepted contact for $FF without subtracting health.
                    ContactDamage = 0;
                }
                else if (Resolve(terrain, oldX, oldY).Wall)
                {
                    if (!grab)
                        Recovery = 64;
                    Start(Behavior.WallJump);
                    if (grab)
                        return;
                }
                break;
            case Step.Catch:
                if ((FlameStagAnimation.Flags((int)Animation, AnimationAge) & 0x40) != 0) // $40 marker in the swing, before its terminal marker.
                {
                    Phase = Step.Hold;
                    Timer = 15;
                    result.Signals |= Signal.GrabPlayer;
                }
                break;
            case Step.Hold:
                if (--Timer < 0)
                {
                    Phase = Step.Carry;
                    Select(Pose.Rise);
                    Upward = 0xC80;
                    Horizontal = (short) (FacingRight ? 0x90 : -0x90);
                    Collider = Shape.Carry;
                    result.Signals |= Signal.PlayCarry;
                }
                Lift(input, ref result);
                break;
            case Step.Carry:
                Move(terrain, gravity: false);
                if (Y - 24 < input.ArenaTop)
                {
                    Upward = -0x400;
                    Gravity = 0x68;
                    Phase = Step.Apex;
                    Select(Pose.Apex);
                }
                Lift(input, ref result);
                break;
            case Step.Apex:
                if (Marker)
                    Phase = Step.Slam;
                Lift(input, ref result);
                break;
            case Step.Slam:
                Slam(input, terrain, ref result);
                break;
            case Step.Land:
                if (Marker)
                {
                    Gravity = 64;
                    Upward = 0x300;
                    Horizontal = (short) (FacingRight ? -0x200 : 0x200);
                    Select(Pose.Bounce);
                    Phase = Step.Bounce;
                }
                break;
            case Step.Bounce:
                if (Move(terrain).Wall || Upward < 0)
                {
                    Upward = 0;
                    Select(Pose.Land);
                    Phase = Step.Drop;
                }
                break;
            case Step.Drop:
                if (Move(terrain).Floor)
                    Start(Behavior.Decide);
                break;
        }
        Tick();
    }

    private void Slam(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        int oldX = X256, oldY = Y256;
        Integrate(true);
        if (attached && !released && (input.CheckBelowGrab?.Invoke(X, Y) ?? input.SolidBelowGrab))
        {
            released = true;
            result.Signals |= Signal.Shake | Signal.ReleasePlayer | Signal.SlamDamage;
        }
        LimitFall(0xC00);
        if (Resolve(terrain, oldX, oldY).Floor)
        {
            Phase = Step.Land;
            Select(Pose.Slam);
            result.Signals |= Signal.Shake;
        }
        Lift(input, ref result);
        if (released || (!attached && !contacted))
            return;
        if (!attached)
        {
            attached = true;
            result.Signals |= Signal.GrabPlayer;
        }
        result.Signals |= Signal.AttachPlayer;
        result.PlayerX = X + (FacingRight ? -6 : 6);
        result.PlayerY = Y + 44;
    }

    private void Lift(Input input, ref Output result)
    {
        if (input.PlayerDead || liftTicks < 0)
            return;
        if (liftTicks-- == 0)
            result.Signals |= Signal.ReleasePlayer;
        else
        {
            result.Signals |= Signal.LiftPlayer;
            result.PlayerY = input.PlayerY - 7;
        }
    }

    // $04:C5FA. A live trail delays the second request without losing the zero crossing.
    private void Volley(Input input, ref Output result)
    {
        switch (Phase)
        {
            case Step.Start:
                if (input.TrailActive)
                    return;
                Phase = Step.FirstShot;
                FacingRight = X < input.PlayerX;
                Select(Pose.Raise);
                Fire(input, Child.FirstShot, ref result);
                break;
            case Step.FirstShot:
                if (Marker)
                {
                    Phase = Step.Gap;
                    Timer = 30;
                    Flash = 0;
                }
                break;
            case Step.Gap:
                if (--Timer == 0)
                {
                    if (input.TrailActive)
                    {
                        Timer = 1;
                        return;
                    }
                    Phase = Step.SecondShot;
                    Select(Pose.Swing);
                    Fire(input, Child.SecondShot, ref result);
                }
                return;
            case Step.SecondShot:
                if (Marker)
                {
                    Phase = Step.Rest;
                    Timer = 40;
                }
                break;
            case Step.Rest:
                if (--Timer == 0)
                    Start(Behavior.Decide);
                return;
        }
        Tick();
    }

    private void Fire(Input input, Child child, ref Output result)
    {
        if (input.AttackSlotsFull)
            return;
        result.Spawn = Spawn(child);
        result.Signals |= Signal.PlayShot;
    }

    // $04:C250..C2FA gates the shared $2A:BFCB sequence on both grounded flags
    // after its initial hold. The host supplies the effect status at $0058.
    private void Defeat(Input input, Func<Probe, Contact> terrain, ref Output result)
    {
        if (Phase == Step.Start)
        {
            FacingRight = X < input.PlayerX;
            Select(Pose.Hurt);
            Phase = Step.Freeze;
            Timer = 60;
            result.Signals |= Signal.Freeze;
        }
        else
        {
            if (Phase != Step.Freeze)
            {
                Gravity = 64;
                Contact contact = Move(terrain);
                LimitFall(0x800);
                if (!contact.Floor || !input.PlayerGrounded)
                    return;
                if (Phase == Step.Finish)
                {
                    Finish(ref result);
                    return;
                }
            }
            switch (Phase)
            {
                case Step.Freeze:
                    if (--Timer == 0)
                    {
                        Phase = Step.BeginEffect;
                        result.Signals |= Signal.BeginEffect;
                    }
                    break;
                case Step.BeginEffect:
                    Phase = Step.WaitForCue;
                    result.Signals |= Signal.RequestExplosion;
                    break;
                case Step.WaitForCue:
                    if (input.DefeatEffectStatus == 5)
                    {
                        Phase = Step.WaitForEnd;
                        result.Signals |= Signal.PlayDefeat;
                    }
                    break;
                case Step.WaitForEnd:
                    if ((input.DefeatEffectStatus & 0x80) != 0)
                    {
                        Phase = Step.Fade;
                        Timer = 60;
                    }
                    break;
                case Step.Fade:
                    if (--Timer == 0)
                        Phase = Step.Finish;
                    break;
            }
        }
        Horizontal = Upward = 0;
        Gravity = 0;
        Tick();
    }

    private void Finish(ref Output result)
    {
        Start(Behavior.Removed);
        result.Signals |= Stage == 12 ? Signal.RematchClear : Signal.StageClear;
    }

    private Request Spawn(Child kind, int dx = 0, int dy = 0) => new(kind, X + dx, Y + dy, FacingRight);

    private void Start(Behavior behavior)
    {
        Mode = behavior;
        Phase = Step.Start;
    }

    private Contact Move(Func<Probe, Contact> terrain, bool gravity = true, int limitBeforeProbe = 0)
    {
        int oldX = X256, oldY = Y256;
        Integrate(gravity);
        if (limitBeforeProbe != 0)
            LimitFall(limitBeforeProbe);
        return Resolve(terrain, oldX, oldY);
    }

    private void Integrate(bool gravity)
    {
        if (gravity)
            Upward = unchecked((short) (Upward - Gravity));
        X256 += Horizontal;
        Y256 -= Upward;
    }

    private void LimitFall(int magnitude)
    {
        if (Upward < -magnitude)
            Upward = (short) -magnitude;
    }

    private Contact Resolve(Func<Probe, Contact> terrain, int oldX, int oldY)
    {
        var result = terrain(new(oldX, oldY, X256, Y256, Upward, FacingRight, Collider));
        X256 = result.X256;
        Y256 = result.Y256;
        return result;
    }

    // Selector table $2F:C17D. Ages count calls to $08:C673.
    private void Select(Pose pose)
    {
        Animation = pose;
        AnimationAge = 0;
    }

    public bool Marker => FlameStagAnimation.Terminal((int)Animation, AnimationAge);

    private void Tick() => AnimationAge = FlameStagAnimation.Advance((int)Animation, AnimationAge);
}
