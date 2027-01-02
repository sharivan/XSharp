namespace XSharp.Bosses.X2;

/// <summary>X2 USA event 3B and its 4B successor. Position is in 1/256 pixels,
/// velocity is signed 8.8 with positive Y speed pointing up.</summary>
[XSharp.Serialization.Serializable]
public sealed class MorphMothControl
{
    public enum Phase
    {
        Inactive, Entry, LoadCocoon, Lower, Fill,
        StartSwing, Accelerate, Swing, Coast, Drop,
        StartRoll, Align, Roll, Brake, Catch, WaitForThread, Pull, Rebuild,
        StartSpin, Spin, StartChange, Fall, WaitForLift, Lift, OpenRoof, Split,
        RequestMoth, LoadMoth, StartFlight, Flight, StartDive, Fold, Dive, Sweep, Recover,
        StartBeam, Unfold, Traverse, Aim, Beam, StartStun, Stun,
        StartDeath, DeathFall, DeathWait, DeathFinish, Cleared
    }

    [Flags]
    public enum Contact : byte { None = 0, Right = 1, Left = 2, Ground = 4, Ceiling = 8 }

    public enum Event
    {
        Skip, Begin, Load, AttachHealthBar, StartFight, Sound, Script, AdvanceScript,
        AddLink, RemoveLink, ClearLinks, ReleaseThread, RequestThread, ReadRandom,
        Shed, SpinShot, ShakeX, ShakeY, RoofPair, SplitShell, ReplaceWithMoth,
        AttachWings, WingPose, Scatter, StartRay, HitPlayer, StopRay,
        BeginDeath, RemoveWings, StageClear, RematchClear, RefreshRay
    }

    [XSharp.Serialization.Serializable]
    public readonly record struct Hit(byte Damage, bool Weakness)
    {
        public bool? FacingRight { get; init; }
    }
    public readonly record struct Signal(Event Kind, int Value = 0, int Detail = 0);

    /// <summary>Only fields relevant to the current update are read. Terrain positions
    /// are optional corrected coordinates after motion. Damage has already passed
    /// the host's weapon and invulnerability checks.</summary>
    public readonly record struct Inputs
    {
        public int Frame { get; init; }
        public ushort PlayerX { get; init; }
        public ushort PlayerY { get; init; }
        public bool Loading { get; init; }
        public bool ScriptEnded { get; init; }
        public int? AnchorX { get; init; }
        public int? AnchorY { get; init; }
        public short ReleaseHorizontal { get; init; }
        public short ReleaseUpward { get; init; }
        public Contact Contacts { get; init; }
        public int? CorrectedX { get; init; }
        public int? CorrectedY { get; init; }
        public byte Damage { get; init; }
        public bool Weakness { get; init; }
        public ushort? Scale { get; init; }
        public byte? ThreadLength { get; init; }
        public Func<byte>? NextRandom { get; init; }
        public Func<MorphMothControl, Inputs>? ResolveTerrain { get; init; }
        public Func<Hit?>? ResolveHit { get; init; }
        public Action? ResolvePlayer { get; init; }
        public byte Random { get; init; }
        public byte TileBelow { get; init; }
        public bool OnScreen { get; init; }
        public ushort AimAngle { get; init; }
        public bool BeamBlocked { get; init; }
        public bool DeathMotionEnabled { get; init; }
        public bool DeathBurst { get; init; }
        public bool DeathComplete { get; init; }
    }

    public Phase State { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Right { get; private set; }
    public byte Health { get; private set; }
    public byte Script { get; private set; }
    public byte Timer { get; private set; }
    public byte Count { get; private set; }
    public ushort Angle { get; private set; }
    public short AngularSpeed { get; private set; }
    public ushort Scale { get; private set; }
    public byte Shape { get; private set; }
    public byte Recovery { get; private set; }
    public byte ThreadLength { get; private set; }
    public bool Rematch { get; private set; }
    public bool Adult { get; private set; }
    public int WeaponDamageRow { get; private set; }
    public bool Flight { get; private set; }
    public Contact LastContact { get; private set; }
    public bool Burning => burn != 0;
    private bool skip, previousSide, reverseSpin;
    [XSharp.Serialization.NamedSnapshotOnly] private bool? deathFacingRight;
    private byte slice, burn, baseScript;
    private const int Mask = 0xFFFFFF;
    private const Contact Walls = Contact.Left | Contact.Right;

    public void Initialize(ushort x, ushort y, bool rematch, bool weaponCleared)
    {
        X = x << 8;
        Y = y << 8;
        Rematch = rematch;
        State = Phase.Entry;
        skip = weaponCleared && !rematch;
        WeaponDamageRow = 0;
        Flight = false;
        LastContact = Contact.None;
        Right = Adult = previousSide = reverseSpin = false;
        Horizontal = Upward = AngularSpeed = 0;
        Health = Script = Timer = Count = Shape = Recovery = ThreadLength = 0;
        slice = burn = baseScript = 0;
        Scale = Angle = 0;
    }

    public void Advance(in Inputs input, Action<Signal>? emit = null)
    {
        if (State is Phase.Inactive or Phase.Cleared)
            return;

        if (State == Phase.Entry)
        {
            if (skip)
            {
                State = Phase.Inactive;
                emit?.Invoke(new(Event.Skip));
                return;
            }
            emit?.Invoke(new(Event.Begin));
            if (!Rematch)
                emit?.Invoke(new(Event.Load, 0x0E));
            State = Phase.LoadCocoon;
            return;
        }
        if (State == Phase.LoadCocoon)
        {
            if (input.Loading)
                return;
            Upward = -0x100;
            Angle = 0x8000;
            Scale = 0x1000;
            WeaponDamageRow = 0x16;
            Timer = 96;
            Select(0, emit);
            State = Phase.Lower;
            return;
        }
        if (State == Phase.Lower)
        {
            if (Timer == 0)
            {
                emit?.Invoke(new(Event.AttachHealthBar));
                Timer = 2;
                State = Phase.Fill;
            }
            else
            {
                Timer--;
                Move();
                if ((Timer & 7) == 0)
                {
                    emit?.Invoke(new(Event.AddLink, Count, Y >> 8));
                    Count++;
                }
            }
            NextSlice();
            return;
        }
        if (State == Phase.Fill)
        {
            if (--Timer == 0)
            {
                if (Health < 32)
                {
                    Health++;
                    Timer = 2;
                    Sound(0x15, emit);
                }
                else
                {
                    State = Phase.StartSwing;
                    emit?.Invoke(new(Event.StartFight));
                }
            }
            NextSlice();
            return;
        }

        if (Adult)
        {
            AdvanceMoth(input, emit);
            return;
        }

        if (State is Phase.StartChange or Phase.Fall or Phase.WaitForLift or Phase.Lift or Phase.OpenRoof or Phase.Split)
        {
            ApplyDamage(Accepted(input).Damage);
            input.ResolvePlayer?.Invoke();
            Transform(input, emit);
            return;
        }

        if (input.Scale.HasValue)
            Scale = input.Scale.Value;
        // $03:ABB4 tests the previous health before the new hit is processed.
        if (Health < 12 || Scale < 0x0A10)
        {
            BeginChange(emit);
            return;
        }
        RecoverCocoon(input.ScriptEnded, emit);
        Cocoon(input, emit);
        var hit = Accepted(input);
        if (hit.Damage != 0)
        {
            ApplyDamage(hit.Damage);
            if (Health == 0)
            {
                BeginChange(emit);
                return;
            }
            WeaponDamageRow = 5;
            if (hit.Weakness)
            {
                burn = 1;
                Recovery = 255;
            }
            else
            {
                Recovery = 60;
                Sound(0x21, emit);
                Select(5, emit);
            }
        }
        input.ResolvePlayer?.Invoke();
        NextSlice();
        if (slice == 0)
            emit?.Invoke(new(Event.AdvanceScript));
    }

    private static Hit Accepted(in Inputs input) =>
        input.ResolveHit?.Invoke() ?? new Hit(input.Damage, input.Weakness);

    public void AdjustScale(int delta) => Scale = unchecked((ushort)(Scale + delta));

    private void BeginChange(Action<Signal>? emit)
    {
        WeaponDamageRow = 0;
        emit?.Invoke(new(Event.ClearLinks));
        if (State is Phase.Catch or Phase.WaitForThread or Phase.Pull or Phase.Rebuild)
            emit?.Invoke(new(Event.ReleaseThread));
        State = Phase.StartChange;
    }

    private void NextSlice() => slice = (byte)((slice + 1) % 6);

    private void RecoverCocoon(bool ended, Action<Signal>? emit)
    {
        switch (burn)
        {
            case 1:
                Sound(0x5F, emit);
                Select(1, emit);
                slice = 0;
                burn = 2;
                break;
            case 2 when slice == 5:
                burn = 3;
                break;
            case 3 when ended:
                Select(baseScript, emit);
                Recovery = 0;
                burn = 4;
                break;
            case 4 when slice == 5:
                burn = 0;
                RestoreReceiver();
                break;
            case 0 when Recovery != 0 && --Recovery == 0:
                RestoreReceiver();
                Select(baseScript, emit);
                break;
        }
    }

    private void RestoreReceiver() =>
        WeaponDamageRow = State is >= Phase.StartRoll and <= Phase.Brake ? 0 : 0x16;

    // $03:AC17..B029. The host supplies the selected link's position and
    // the release vector. The angular clock advances even without a link input.
    private void Cocoon(Inputs i, Action<Signal>? emit)
    {
        switch (State)
        {
            case Phase.StartSwing:
                Angle = 0x8000;
                AngularSpeed = 0;
                previousSide = Right = false;
                Count = 7;
                slice = 0;
                BaseScript(0, emit);
                State = Phase.Accelerate;
                break;
            case Phase.Accelerate:
                if (Count == 0)
                {
                    Count = (byte)(2 + Draw(i, 3, emit));
                    State = Phase.Swing;
                    break;
                }
                Swing();
                if (Crossed)
                {
                    AngularSpeed = (short)(AngularSpeed + (AngularSpeed < 0 ? -128 : 128));
                    Count--;
                }
                Anchor(i);
                break;
            case Phase.Swing:
                if (Crossed && --Count == 0)
                {
                    Timer = (byte)(1 + Draw(i, 31, emit));
                    State = Phase.Coast;
                }
                Swing();
                Shed(i, -12, emit);
                Anchor(i);
                break;
            case Phase.Coast:
                if (--Timer == 0)
                {
                    emit?.Invoke(new(Event.ClearLinks));
                    Horizontal = i.ReleaseHorizontal;
                    Upward = i.ReleaseUpward;
                    Timer = 12;
                    State = Phase.Drop;
                    break;
                }
                Angle = (ushort)(Angle + AngularSpeed);
                Anchor(i);
                break;
            case Phase.Drop:
                Drop(i, Phase.StartRoll, emit);
                break;
            case Phase.StartRoll:
                AngularSpeed = (short)((Angle >> 8) switch { < 128 => 512, 128 => 0, _ => -512 });
                Horizontal = Upward = 0;
                Count = slice = 0;
                BaseScript(0, emit);
                State = Phase.Align;
                break;
            case Phase.Align:
                if (!Crossed)
                {
                    previousSide = Angle >= 0x8000;
                    Angle = (ushort)(Angle + AngularSpeed);
                    break;
                }
                Right = i.PlayerX < (X >> 8);
                Timer = (byte)(2 + Draw(i, 7, emit));
                WeaponDamageRow = 0;
                BaseScript(3, emit);
                State = Phase.Roll;
                break;
            case Phase.Roll:
                if (Count != 0 && ((X >> 8) & 0xF8) == (Right ? 0xA8 : 0x58) && --Timer == 0)
                {
                    State = Phase.Brake;
                    break;
                }
                Horizontal = (short)(Horizontal + (Right ? -8 : 8));
                Move();
                i = Resolve(i);
                if ((i.Contacts & Walls) != 0)
                {
                    Sound(0x22, emit);
                    Count++;
                    Right = !Right;
                    Horizontal = 0;
                    break;
                }
                if ((i.Frame & 7) == 0)
                {
                    emit?.Invoke(new(Event.ShakeY, 7));
                    Sound(0x72, emit);
                }
                Shed(i, 0, emit);
                break;
            case Phase.Brake:
                if ((i.Frame & 15) == 0)
                    Sound(0x72, emit);
                Horizontal = (short)(Horizontal + (Right ? 8 : -8));
                Move();
                if ((Horizontal >> 8) == 0)
                    State = Phase.Catch;
                else
                    Shed(i, 0, emit);
                break;
            case Phase.Catch:
                WeaponDamageRow = 0x16;
                emit?.Invoke(new(Event.ClearLinks));
                BaseScript(0, emit);
                emit?.Invoke(new(Event.RequestThread));
                Angle = 0x8000;
                AngularSpeed = 0;
                Timer = slice = 0;
                State = Phase.WaitForThread;
                break;
            case Phase.WaitForThread:
                if (Timer < 3)
                    Timer++;
                if (i.ThreadLength.HasValue)
                {
                    ThreadLength = i.ThreadLength.Value;
                    Horizontal = 0;
                    Upward = 0x100;
                    Timer = Count = 0;
                    State = Phase.Pull;
                }
                break;
            case Phase.Pull:
                Move();
                if ((++Timer & 7) == 0)
                {
                    emit?.Invoke(new(Event.RemoveLink, Count));
                    Count++;
                    if (--ThreadLength == 12)
                        State = Phase.Rebuild;
                }
                break;
            case Phase.Rebuild:
                emit?.Invoke(new(Event.ClearLinks));
                for (int link = 0; link < 12; link++)
                    emit?.Invoke(new(Event.AddLink, link, ((Y >> 8) - 88 + 8 * link) & 0xFFFF));
                State = Phase.StartSpin;
                break;
            case Phase.StartSpin:
                Sound(0x70, emit);
                BaseScript(6, emit);
                reverseSpin = ((X >> 8) & 255) >= 128;
                Count = (byte)(2 + Draw(i, 3, emit));
                Timer = 0;
                State = Phase.Spin;
                break;
            case Phase.Spin:
                if ((Timer & 3) == 0)
                    emit?.Invoke(new(Event.SpinShot, (Timer * 4 + 128) & 511, (Timer * 4 + 384) & 511));
                int last = Timer;
                Timer = (byte)(Timer + (reverseSpin ? -1 : 1));
                if (((last ^ Timer) & 128) != 0)
                {
                    if (Shape < 7)
                        Shape++;
                    if (--Count == 0)
                    {
                        BaseScript(0, emit);
                        WeaponDamageRow = 0x16;
                        State = Phase.StartSwing;
                        break;
                    }
                }
                if ((Timer & 3) == 0)
                    Sound(0x71, emit);
                break;
        }
    }

    // $03:B05D..B2D0. The 4B successor starts with the cocoon's remaining HP.
    private void Transform(in Inputs i, Action<Signal>? emit)
    {
        switch (State)
        {
            case Phase.StartChange:
                if (Health < 12)
                    Health = 12;
                Select(0, emit);
                Horizontal = (i.Contacts & Contact.Left) != 0 ? (short)-1 :
                    (i.Contacts & Contact.Right) != 0 ? (short)1 : i.ReleaseHorizontal;
                Upward = i.ReleaseUpward;
                Angle = 0x8000;
                AngularSpeed = short.MinValue;
                State = Phase.Fall;
                break;
            case Phase.Fall:
                Drop(i, Phase.WaitForLift, emit);
                if (State == Phase.WaitForLift)
                    emit?.Invoke(new(Event.RequestThread));
                break;
            case Phase.WaitForLift:
                if (i.ThreadLength.HasValue)
                {
                    ThreadLength = i.ThreadLength.Value;
                    Horizontal = 0;
                    Upward = 0x200;
                    Timer = 128;
                    Count = 0;
                    State = Phase.Lift;
                }
                break;
            case Phase.Lift:
                if (--Timer == 0)
                {
                    Timer = 1;
                    Count = 0;
                    State = Phase.OpenRoof;
                    break;
                }
                Move();
                if (ThreadLength < 128 && (Timer & 3) == 0)
                {
                    emit?.Invoke(new(Event.RemoveLink, Count));
                    Count++;
                    ThreadLength--;
                }
                break;
            case Phase.OpenRoof:
                if (--Timer != 0)
                    break;
                Timer = 4;
                emit?.Invoke(new(Event.RoofPair, Count, Rematch ? 1 : 0));
                Sound(0x23, emit);
                if (++Count == 8)
                {
                    Horizontal = -0x80;
                    Right = false;
                    Count = 0;
                    emit?.Invoke(new(Event.SplitShell, -0x80, 0x80));
                    Select(4, emit);
                    Timer = 120;
                    State = Phase.Split;
                }
                break;
            case Phase.Split:
                if (--Timer == 0)
                {
                    // $03:B2B7 writes only the low byte of the integer X coordinate.
                    X = (X & 0xFF0000) | 0x8000;
                    Y &= 0xFFFF00;
                    Horizontal = Upward = AngularSpeed = 0;
                    Adult = true;
                    Shape = Script = 0;
                    // $03:B2B7 replaces the shell actor. Its burn sequence
                    // must not mask hit flashes on the new adult.
                    Count = Timer = Recovery = burn = 0;
                    State = Phase.RequestMoth;
                    emit?.Invoke(new(Event.ReplaceWithMoth, 0x4B, Health));
                }
                break;
        }
        if (!Adult)
        {
            NextSlice();
            emit?.Invoke(new(Event.AdvanceScript));
        }
    }

    // $29:8820..8CBF. The wing child has its own script and allocation clock.
    private void AdvanceMoth(Inputs i, Action<Signal>? emit)
    {
        if (State == Phase.RequestMoth)
        {
            emit?.Invoke(new(Event.Load, Rematch ? 1 : 15));
            State = Phase.LoadMoth;
            return;
        }
        if (State == Phase.LoadMoth)
        {
            if (i.Loading)
                return;
            Shape = 0;
            WeaponDamageRow = 0x16;
            Select(1, emit);
            emit?.Invoke(new(Event.AttachWings, 0x21));
            State = Phase.StartFlight;
            return;
        }
        if (State is Phase.StartDeath or Phase.DeathFall or Phase.DeathWait or Phase.DeathFinish)
        {
            Defeat(i, emit);
            return;
        }
        Flight = true;
        if (Recovery != 0 && --Recovery == 0)
            WeaponDamageRow = 0x16;
        bool scatter = State is Phase.StartDive or Phase.Fold or Phase.Dive or Phase.Sweep or Phase.Recover;
        switch (State)
        {
            case Phase.StartFlight:
                Shape = 0;
                Select(1, emit);
                emit?.Invoke(new(Event.WingPose, 0x80));
                Horizontal = -0x100;
                Upward = 0;
                Right = false;
                State = Phase.Flight;
                break;
            case Phase.Flight:
                if ((i.Frame & 31) == 0)
                {
                    Sound(0x73, emit);
                    Right = i.PlayerX >= (X >> 8);
                    Horizontal = Right ? (short)256 : (short)-256;
                }
                int target = (i.PlayerY - 128) & 0xFFFF;
                int dy = (short)(target - (Y >> 8) - (i.PlayerY < 128 ? 1 : 0));
                if (System.Math.Abs(dy) < 16)
                {
                    State = Phase.StartDive;
                    break;
                }
                Upward = (short)(Upward + (target < (Y >> 8) ? 16 : -16));
                Move();
                i = Resolve(i);
                if ((i.Contacts & Walls) != 0)
                {
                    Horizontal = (short)-Horizontal;
                    Right = !Right;
                }
                StopVertical(i);
                break;
            case Phase.StartDive:
                Shape = 1;
                Horizontal = 0;
                Upward = -0x180;
                Right = i.PlayerX >= (X >> 8);
                FoldWings(emit);
                State = Phase.Fold;
                break;
            case Phase.Fold:
            case Phase.Dive:
            case Phase.Sweep:
                Horizontal = (short)(Horizontal + (Right ? 32 : -32));
                Upward++;
                Move();
                i = Resolve(i);
                bool wall = (i.Contacts & Walls) != 0;
                if (wall)
                {
                    Horizontal = 0;
                    Upward = -0x180;
                    Right = !Right;
                }
                StopVertical(i);
                if (State == Phase.Fold && i.ScriptEnded)
                {
                    Shape = 2;
                    Select(4, emit);
                    State = Phase.Dive;
                }
                else if (State == Phase.Dive && i.ScriptEnded)
                {
                    Select(5, emit);
                    State = Phase.Sweep;
                }
                else if (State == Phase.Sweep && wall)
                {
                    if (i.TileBelow >= 0x33)
                        State = Phase.StartFlight;
                    else if (i.OnScreen && Draw(i, 1, emit) == 0)
                        State = Phase.StartBeam;
                    else if ((short)((Y >> 8) - i.PlayerY) >= 48)
                    {
                        Shape = 1;
                        FoldWings(emit);
                        State = Phase.Recover;
                    }
                }
                break;
            case Phase.Recover:
                if (i.ScriptEnded)
                    State = Phase.StartFlight;
                break;
            case Phase.StartBeam:
                Shape = 1;
                Right = i.PlayerX >= (X >> 8);
                Horizontal = Right ? (short)512 : (short)-512;
                Upward = 0;
                FoldWings(emit);
                Timer = 48;
                State = Phase.Unfold;
                break;
            case Phase.Unfold:
                if (i.ScriptEnded)
                {
                    emit?.Invoke(new(Event.WingPose, 0x80));
                    Shape = 0;
                    Select(1, emit);
                    State = Phase.Traverse;
                }
                break;
            case Phase.Traverse:
                Flap(i, emit);
                if (--Timer == 0)
                {
                    Select(7, emit);
                    State = Phase.Aim;
                    break;
                }
                Move();
                i = Resolve(i);
                if ((i.Contacts & Walls) != 0)
                    Horizontal = 0;
                break;
            case Phase.Aim:
                Flap(i, emit);
                if (i.ScriptEnded)
                {
                    Select(8, emit);
                    Timer = 16;
                    Angle = (ushort)System.Math.Clamp(i.AimAngle & 511, Right ? 32 : 128, Right ? 128 : 224);
                    emit?.Invoke(new(Event.StartRay, Angle));
                    Sound(0x74, emit);
                    State = Phase.Beam;
                }
                break;
            case Phase.Beam:
                // $29:8C4E reprograms the window before checking expiry.
                // A normal hit can have cleared it on the previous visit.
                emit?.Invoke(new(Event.RefreshRay));
                if (--Timer == 0)
                {
                    emit?.Invoke(new(Event.StopRay));
                    State = Phase.StartFlight;
                }
                else if (!i.BeamBlocked && i.AimAngle > Angle - 4 && i.AimAngle <= Angle + 4)
                    emit?.Invoke(new(Event.HitPlayer, 2));
                break;
            case Phase.StartStun:
                Select(9, emit);
                emit?.Invoke(new(Event.WingPose, 0x86));
                Horizontal = Upward = 0;
                State = Phase.Stun;
                break;
            case Phase.Stun:
                if (Recovery < 30)
                    State = Phase.StartFlight;
                break;
        }
        if (scatter && (i.Frame & 7) == 0)
            emit?.Invoke(new(Event.Scatter));
        var hit = Accepted(i);
        if (hit.Damage != 0)
        {
            ApplyDamage(hit.Damage);
            Sound(0x21, emit);
            if (Health == 0)
            {
                deathFacingRight = hit.FacingRight ?? Right;
                State = Phase.StartDeath;
                return;
            }
            emit?.Invoke(new(Event.StopRay));
            Recovery = 60;
            WeaponDamageRow = 5;
            if (hit.Weakness)
                State = Phase.StartStun;
        }
        i.ResolvePlayer?.Invoke();
        emit?.Invoke(new(Event.AdvanceScript));
    }

    // $29:8CC0..8D95. The shared $2A:BFCB sequence supplies three gates.
    private void Defeat(Inputs i, Action<Signal>? emit)
    {
        switch (State)
        {
            case Phase.StartDeath:
        // $29:8CE4 consumes the lethal direction on the next dispatch.
        // Saves predating that latch already carry the facing on the actor.
        Right = deathFacingRight ?? Right;
                Shape = 3;
                emit?.Invoke(new(Event.BeginDeath));
                emit?.Invoke(new(Event.StopRay));
                emit?.Invoke(new(Event.WingPose, 0x86));
                Select(9, emit);
                Horizontal = Upward = 0;
                State = Phase.DeathFall;
                break;
            case Phase.DeathFall:
                if (!i.DeathMotionEnabled)
                    break;
                Upward -= 64;
                Move();
                if (Upward < -0x400)
                    Upward = -0x400;
                i = Resolve(i);
                if ((i.Contacts & Contact.Ground) != 0)
                    State = Phase.DeathWait;
                break;
            case Phase.DeathWait:
                if (i.DeathBurst)
                    State = Phase.DeathFinish;
                break;
            case Phase.DeathFinish:
                if (!i.DeathComplete)
                    break;
                emit?.Invoke(new(Event.RemoveWings));
                emit?.Invoke(new(Rematch ? Event.RematchClear : Event.StageClear));
                State = Phase.Cleared;
                break;
        }
    }

    private void Move()
    {
        X = (X + Horizontal) & Mask;
        Y = (Y - Upward) & Mask;
    }

    private Inputs Resolve(in Inputs i)
    {
        var terrain = i.ResolveTerrain?.Invoke(this) ?? i;
        X = (terrain.CorrectedX ?? X) & Mask;
        Y = (terrain.CorrectedY ?? Y) & Mask;
        LastContact = terrain.Contacts;
        if ((LastContact & Contact.Ground) != 0) Flight = false;
        return i with { Contacts = LastContact, TileBelow = terrain.TileBelow };
    }

    private void Anchor(in Inputs i)
    {
        X = (i.AnchorX ?? X) & Mask;
        Y = (i.AnchorY ?? Y) & Mask;
    }

    private bool Crossed => previousSide != (Angle >= 0x8000);

    private void Swing()
    {
        previousSide = Angle >= 0x8000;
        AngularSpeed = (short)(AngularSpeed + (previousSide ? -16 : 16));
        Angle = (ushort)(Angle + AngularSpeed);
    }

    private void Drop(Inputs i, Phase landed, Action<Signal>? emit)
    {
        Upward -= 64;
        Move();
        i = Resolve(i);
        if ((i.Contacts & Walls) != 0)
        {
            Horizontal = 0;
            emit?.Invoke(new(Event.ShakeX, 16));
            Sound(0x22, emit);
        }
        if ((i.Contacts & Contact.Ground) != 0)
        {
            emit?.Invoke(new(Event.ShakeY, 16));
            Sound(0x22, emit);
            State = landed;
        }
    }

    private void StopVertical(in Inputs i)
    {
        if ((i.Contacts & (Contact.Ground | Contact.Ceiling)) != 0)
            Upward = 0;
    }

    private void FoldWings(Action<Signal>? emit)
    {
        emit?.Invoke(new(Event.WingPose, 0x83));
        Select(2, emit);
    }

    private void ApplyDamage(byte damage) => Health = (byte)System.Math.Max(0, Health - damage);

    private static void Flap(in Inputs i, Action<Signal>? emit)
    {
        if ((i.Frame & 31) == 0)
            Sound(0x73, emit);
    }

    private static int Draw(in Inputs i, int mask, Action<Signal>? emit)
    {
        emit?.Invoke(new(Event.ReadRandom));
        return (i.NextRandom?.Invoke() ?? i.Random) & mask;
    }

    private static void Shed(in Inputs i, int offset, Action<Signal>? emit)
    {
        if ((i.Frame & 3) == 0)
            emit?.Invoke(new(Event.Shed, offset));
    }

    private static void Sound(int id, Action<Signal>? emit) => emit?.Invoke(new(Event.Sound, id));

    private void BaseScript(byte script, Action<Signal>? emit)
    {
        baseScript = script;
        if (burn == 0)
            Select(script, emit);
    }

    private void Select(byte script, Action<Signal>? emit)
    {
        Script = script;
        emit?.Invoke(new(Event.Script, script));
    }
}
