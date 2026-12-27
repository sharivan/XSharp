namespace XSharp.Bosses.X2;

/// <summary>X2 object $23, body dispatch at $04:9A29. Position is 16.8 and positive Y velocity rises.</summary>
[XSharp.Serialization.Serializable]
public sealed class WireSpongeControl
{
    public enum Phase
    {
        Entry, Loading, Dropping, LandingMarker, LandingEnd, Pause, Pose, FillMarker, Fill,
        Choose, Jump, Crouch, Rising, Falling, Landed,
        Throw, ThrowPrep, ThrowRise, Cast, AwaitPull, Pull, Brake, Reverse, Rebound,
        Spin, Guard, GuardCast, GuardReturn,
        Climb, Hook, AwaitHook, Ascend, AtCeiling, Descend, AtFloor, Seed, Release, Drop, Retract,
        Charge, Charging, Flash, Storm, Strike, Recover, Recoil, Knockback, Hurt,
        Defeat, Explosion, Split, Complete
    }

    public enum Child
    {
        EntryHook, EntryLinks, PullHook, PullLinks, GuardHook, GuardLinks, CeilingHook, CeilingLinks,
        Seed, Flash, Storm, Lightning, Aura
    }

    [XSharp.Serialization.Serializable]
    public readonly record struct Hit(byte Health, byte Weapon, bool FacingRight);

    public readonly record struct Spawn(Child Role, ushort X, ushort? Y, byte Count = 1);

    public readonly record struct Contacts(bool Wall = false, bool Floor = false, bool Ceiling = false,
        ushort? CorrectedX = null, ushort? CorrectedY = null);

    /// <summary>Animation markers precede the update. Supply fresh service results for each tick.
    /// Resolve sees the integrated body. RemainingHealth is the result of an accepted hit only.</summary>
    public readonly record struct Input(ushort PlayerX, ushort CameraX = 0, ushort CameraY = 0,
        bool Loading = false, bool Marker = false, bool End = false, byte Clock = 0,
        Func<WireSpongeControl, Contacts>? Resolve = null, Func<byte>? NextRandom = null,
        byte LinkSignal = 0, byte ActiveSeeds = 0, bool MainSlot = true, byte SmallSlots = 11,
        byte? RemainingHealth = null, byte Weapon = 0, bool HitFacingRight = false, bool DefeatComplete = false,
        Func<Hit?>? ResolveHit = null);

    public sealed class Effects
    {
        public byte Cue { get; internal set; }
        public bool RequestEntry { get; internal set; }
        public bool ReleasePlayer { get; internal set; }
        public bool RestartAnimation { get; internal set; }
        public bool AdvanceAnimation { get; internal set; }
        public bool ReleaseLinks { get; internal set; }
        public bool CancelChildren { get; internal set; }
        public bool FillPulse { get; internal set; }
        public bool AwardWeapon { get; internal set; }
        public bool ClearRematch { get; internal set; }
        public List<Spawn> Children { get; } = [];
    }

    public Phase State { get; private set; }
    public bool Rematch { get; }
    public ushort X => (ushort) (XRaw >> 8);
    public ushort Y => (ushort) (YRaw >> 8);
    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public short VelocityX { get; private set; }
    public short VelocityY { get; private set; }
    public bool FacingRight { get; private set; }
    public byte Health { get; private set; }
    public byte ContactDamage { get; private set; }
    public byte Animation { get; private set; }
    public byte Timer { get; private set; }
    public byte LinkCount { get; private set; }
    public byte HitTime { get; private set; }
    public WireSpongeContact.Shape CurrentShape { get; private set; }
    public bool Flight { get; private set; }
    public bool ChargingShield => State is >= Phase.Charging and <= Phase.Recover;
    public int WeaponDamageRow => WireSpongeContact.Receiver(HitTime, ChargingShield);
    public int BoostTime { get; private set; }

    private readonly bool cleared;
    private byte counter, climbWait, seedWait, volleys;
    private Phase resume;
    private bool lowHealth, split, groundedCast;

    public WireSpongeControl(bool rematch = false, bool cleared = false)
    {
        Rematch = rematch;
        this.cleared = cleared;
    }

    public Effects Advance(Input input)
    {
        var effects = new Effects();
        if ((int) State < (int) Phase.Choose)
            Enter(input, effects);
        else if ((int) State >= (int) Phase.Defeat)
            Finish(input, effects);
        else
        {
            // $9C8C tests the pre-decrement value, including the last boosted update.
            if (BoostTime > 0)
                BoostTime--;
            else
                ContactDamage = 5;

            effects.AdvanceAnimation = true;
            if (State == Phase.Choose)
                Choose(input, effects);
            else if ((int) State <= (int) Phase.Landed)
                Jump(input, effects);
            else if ((int) State <= (int) Phase.Rebound)
                Throw(input, effects);
            else if ((int) State <= (int) Phase.GuardReturn)
                Guard(input, effects);
            else if ((int) State <= (int) Phase.Retract)
                Climb(input, effects);
            else if ((int) State <= (int) Phase.Recover)
                Charge(input, effects);
            else
                Recoil(input, effects);

            // $9CE7 dispatches weapons after the selected action.
            var accepted = input.ResolveHit?.Invoke();
            if (accepted == null && input.RemainingHealth is byte hp)
                accepted = new Hit(hp, input.Weapon, input.HitFacingRight);
            if (accepted is { } hit)
            {
                Health = (byte) (hit.Health & 127);
                lowHealth |= Health < 10;
                if (Health == 0)
                {
                    FacingRight = hit.FacingRight;
                    split = hit.Weapon == 0x0B;
                    State = Phase.Defeat;
                    return effects;
                }
                HitTime = 60;
                if (WireSpongeContact.IsWeakness(hit.Weapon))
                {
                    FacingRight = hit.FacingRight;
                    State = Phase.Recoil;
                    effects.CancelChildren = true;
                }
            }
            if (HitTime != 0)
                HitTime--;
        }
        return effects;
    }

    private void Set(byte animation, Effects effects)
    {
        Animation = animation;
        effects.RestartAnimation = true;
    }

    private void SpawnAt(Effects effects, Child kind, int dx, int? dy, byte count = 1)
    {
        if (count != 0)
            effects.Children.Add(new(kind, unchecked((ushort) (X + dx)),
                dy.HasValue ? unchecked((ushort) (Y + dy.Value)) : null, count));
    }

    private void Links(Input input, Effects effects, Child kind, int dx, int? dy, byte maximum = 11)
    {
        LinkCount = System.Math.Min(input.SmallSlots, maximum);
        SpawnAt(effects, kind, dx, dy, LinkCount);
    }

    private Contacts Move(Input input, int gravity, bool probe = true)
    {
        VelocityY = unchecked((short) (VelocityY - gravity));
        XRaw = (XRaw + VelocityX) & 0xFFFFFF;
        YRaw = (YRaw - VelocityY) & 0xFFFFFF;
        if (!probe)
            return default;
        return Resolve(input);
    }

    private Contacts Resolve(Input input)
    {
        Contacts contacts = input.Resolve?.Invoke(this) ?? default;
        if (contacts.CorrectedX is { } x)
            XRaw = (x << 8) | (XRaw & 255);
        if (contacts.CorrectedY is { } y)
            YRaw = (y << 8) | (YRaw & 255);
        if (contacts.Floor) Flight = false;
        return contacts;
    }

    private void Enter(Input input, Effects effects)
    {
        switch (State)
        {
            case Phase.Entry:
                if (!Rematch && cleared)
                {
                    Complete(effects);
                    return;
                }
                effects.RequestEntry = true;
                State = Phase.Loading;
                break;
            case Phase.Loading:
                if (input.Loading)
                    return;
                XRaw = ((input.CameraX & 0x1F00) + (Rematch ? 192 : 208)) << 8;
                YRaw = (input.CameraY & 0x1F00) << 8;
                ContactDamage = 5;
                VelocityY = -0x200;
                Set(12, effects);
                Timer = 20;
                if (input.MainSlot)
                    SpawnAt(effects, Child.EntryHook, 6, -32);
                Links(input, effects, Child.EntryLinks, 7, -28);
                State = Phase.Dropping;
                break;
            case Phase.Dropping:
                if (++counter == 6)
                {
                    counter = 0;
                    LinkCount = unchecked((byte) (LinkCount - 1));
                }
                if (Move(input, 0).Floor && Timer == 0)
                {
                    LinkCount = 0;
                    effects.ReleaseLinks = true;
                    VelocityY = 0;
                    Set(13, effects);
                    State = Phase.LandingMarker;
                }
                if (Timer != 0)
                    Timer--;
                effects.AdvanceAnimation = true;
                break;
            case Phase.LandingMarker:
                if (input.Marker)
                    State = Phase.LandingEnd;
                effects.AdvanceAnimation = true;
                break;
            case Phase.LandingEnd:
                if (input.End)
                {
                    Set(0, effects);
                    Timer = 20;
                    State = Phase.Pause;
                }
                break;
            case Phase.Pause:
                if (--Timer == 0)
                {
                    Set(5, effects);
                    Timer = 60;
                    State = Phase.Pose;
                }
                break;
            case Phase.Pose:
                if (--Timer == 0)
                {
                    Set(17, effects);
                    State = Phase.FillMarker;
                }
                break;
            case Phase.FillMarker:
                if (input.Marker)
                {
                    Timer = 2;
                    State = Phase.Fill;
                }
                effects.AdvanceAnimation = true;
                break;
            case Phase.Fill:
                if (--Timer != 0)
                    return;
                Timer = 2;
                if (Health < 32)
                {
                    Health++;
                    effects.FillPulse = true;
                    return;
                }
                effects.ReleasePlayer = true;
                Set(0, effects);
                State = Phase.Choose;
                break;
        }
    }

    private static byte Draw(Input input) =>
        input.NextRandom?.Invoke() ?? throw new InvalidOperationException("Wire Sponge requires a shared RNG draw.");

    private int Delta(ushort playerX) => unchecked((short) (X - playerX));
    private bool Behind(ushort playerX) => unchecked((short) (FacingRight ? -Delta(playerX) : Delta(playerX))) < 0;

    // $04:9D86 uses the carry preserved by $08:CB42. The far row reads $06:C9B8..C9C7.
    public static Phase SelectAttack(int distance, byte draw)
    {
        int index = (draw & 15) + (distance < 96 ? 0 : 17);
        return index switch
        {
            < 6 or >= 17 and < 20 => Phase.Jump,
            < 11 or >= 20 and < 26 => Phase.Throw,
            < 14 or >= 26 and < 29 => Phase.Spin,
            < 32 => Phase.Climb,
            _ => Phase.Choose
        };
    }

    private void Choose(Input input, Effects effects)
    {
        effects.AdvanceAnimation = false;
        if (lowHealth && BoostTime == 0)
        {
            State = Phase.Charge;
            return;
        }
        CurrentShape = WireSpongeContact.Shape.Standing;
        int distance = System.Math.Abs(Delta(input.PlayerX));
        do
            State = SelectAttack(distance, Draw(input));
        while (State == Phase.Climb && input.ActiveSeeds == 4);
    }

    private void Jump(Input input, Effects effects)
    {
        switch (State)
        {
            case Phase.Jump:
                Flight = true;
                FacingRight = Delta(input.PlayerX) < 0;
                VelocityX = (short) (FacingRight ? 0x199 : -0x199);
                VelocityY = 0x55E;
                Set(1, effects);
                State = Phase.Crouch;
                break;
            case Phase.Crouch:
                if (input.End)
                {
                    Set(2, effects);
                    State = Phase.Rising;
                }
                break;
            case Phase.Rising:
                var contacts = Move(input, 64, VelocityY >= 64);
                if (VelocityY < 0 || contacts.Ceiling)
                    VelocityY = 0;
                else if (contacts.Wall)
                    VelocityX = 0;
                else
                    break;
                Set(3, effects);
                State = Phase.Falling;
                break;
            case Phase.Falling:
                Fall(input, effects);
                break;
            case Phase.Landed:
                if (input.End)
                {
                    Flight = false;
                    State = Phase.Choose;
                }
                break;
        }
    }

    private void Fall(Input input, Effects effects)
    {
        Flight = true;
        var contacts = Move(input, 64);
        if (contacts.Floor)
        {
            VelocityY = 0;
            Set(4, effects);
            State = Phase.Landed;
        }
        if (contacts.Wall)
            VelocityX = 0;
    }

    private void Throw(Input input, Effects effects)
    {
        int side = FacingRight ? 1 : -1;
        switch (State)
        {
            case Phase.Throw:
                Flight = true;
                FacingRight = Delta(input.PlayerX) < 0;
                VelocityX = 0;
                if (unchecked((ushort) (X + (FacingRight ? 160 : -160) - input.CameraX - 16)) < 224)
                {
                    Flight = false;
                    State = Phase.Choose;
                    effects.AdvanceAnimation = false;
                    return;
                }
                VelocityY = (Draw(input) & 3) switch { 2 => 0x230, 3 => 0x4C8, _ => 0 };
                groundedCast = VelocityY == 0;
                Set((byte) (groundedCast ? 6 : 1), effects);
                State = groundedCast ? Phase.Cast : Phase.ThrowPrep;
                break;
            case Phase.ThrowPrep:
                if (input.End)
                {
                    Set(10, effects);
                    State = Phase.ThrowRise;
                }
                break;
            case Phase.ThrowRise:
                Move(input, 64, false);
                if (VelocityY < 0x200)
                    State = Phase.Cast;
                break;
            case Phase.Cast:
                Move(input, groundedCast ? 0 : 64, false);
                if (VelocityY < 0)
                    VelocityY = 0;
                if (!input.Marker)
                    break;
                State = Phase.AwaitPull;
                VelocityY = 0;
                effects.AdvanceAnimation = false;
                if (input.MainSlot)
                {
                    SpawnAt(effects, Child.PullHook, side * 30, null);
                    Links(input, effects, Child.PullLinks, side * 26, null);
                }
                break;
            case Phase.AwaitPull:
                if (input.LinkSignal == 0)
                    break;
                State = Phase.Pull;
                CurrentShape = WireSpongeContact.Shape.Pull;
                VelocityX = (short) (side * 0x200);
                Set(7, effects);
                break;
            case Phase.Pull:
                VelocityX += (short) (side * 8);
                Move(input, 0, false);
                // $A046/$A05A clamp stored speed after integration and before the probe.
                VelocityX = System.Math.Clamp(VelocityX, (short) -0x600, (short) 0x600);
                if (Resolve(input).Wall)
                    State = Phase.Brake;
                effects.AdvanceAnimation = !input.Marker;
                break;
            case Phase.Brake:
                if (input.End)
                {
                    State = Phase.Reverse;
                    Set(8, effects);
                }
                break;
            case Phase.Reverse:
                if (input.End)
                {
                    State = Phase.Rebound;
                    CurrentShape = WireSpongeContact.Shape.Standing;
                    Set(9, effects);
                    VelocityX = (short) (System.Math.Abs((int) VelocityX) < 512 ? 0 : -VelocityX);
                }
                break;
            case Phase.Rebound:
                if (input.End)
                {
                    State = Phase.Falling;
                    Set(3, effects);
                }
                Fall(input, effects);
                break;
        }
    }

    private void Guard(Input input, Effects effects)
    {
        switch (State)
        {
            case Phase.Spin:
                Flight = false;
                FacingRight = Delta(input.PlayerX) < 0;
                if (!input.MainSlot)
                {
                    State = Phase.Choose;
                    effects.AdvanceAnimation = false;
                    return;
                }
                SpawnAt(effects, Child.GuardHook, 0, 0);
                Set(5, effects);
                Timer = 1; // Setup falls through to $A1AF with a cleared link signal.
                State = Phase.Guard;
                break;
            case Phase.Guard:
                if (input.LinkSignal == 255 || Behind(input.PlayerX))
                {
                    State = input.LinkSignal == 255 ? Phase.Jump : Phase.Choose;
                    effects.AdvanceAnimation = false;
                }
                else if (++Timer == 120)
                {
                    State = Phase.GuardCast;
                    Set(6, effects);
                }
                break;
            case Phase.GuardCast:
                if (input.Marker)
                {
                    State = Phase.GuardReturn;
                    Links(input, effects, Child.GuardLinks, FacingRight ? 26 : -26, null, 10);
                }
                break;
            case Phase.GuardReturn:
                if (input.LinkSignal == 2)
                    State = Phase.Choose;
                break;
        }
    }

    private void Climb(Input input, Effects effects)
    {
        switch (State)
        {
            case Phase.Climb:
                Flight = true;
                FacingRight = Delta(input.PlayerX) < 0;
                VelocityX = VelocityY = 0;
                seedWait = volleys = 0;
                climbWait = 20;
                Set(11, effects);
                State = Phase.Hook;
                break;
            case Phase.Hook:
                if (!input.Marker)
                    break;
                if (!input.MainSlot)
                {
                    State = Phase.Choose;
                    effects.AdvanceAnimation = false;
                    break;
                }
                SpawnAt(effects, Child.CeilingHook, FacingRight ? -6 : 6, -42);
                Links(input, effects, Child.CeilingLinks, FacingRight ? -7 : 7, -38);
                Set(12, effects);
                State = Phase.AwaitHook;
                CurrentShape = WireSpongeContact.Shape.Ceiling;
                break;
            case Phase.AwaitHook:
                if (input.LinkSignal != 0)
                {
                    Set(12, effects);
                    LinkCount = 0;
                    counter = 3;
                    State = Phase.Ascend;
                }
                break;
            case Phase.Ascend:
                VelocityY = 512;
                if (Move(input, 0).Ceiling)
                {
                    Set(14, effects);
                    State = Phase.AtCeiling;
                }
                if (counter == 0)
                {
                    counter = 3;
                    LinkCount++;
                }
                counter--;
                if (climbWait != 0)
                    climbWait--;
                else
                    CheckSeed(input, effects);
                break;
            case Phase.AtCeiling:
            case Phase.AtFloor:
                if (input.End)
                {
                    Set(12, effects);
                    State = State == Phase.AtCeiling ? Phase.Descend : Phase.Ascend;
                }
                break;
            case Phase.Descend:
                VelocityY = -512;
                if (Move(input, 0).Floor)
                {
                    Set(13, effects);
                    State = Phase.AtFloor;
                }
                if (counter == 3)
                {
                    counter = 0;
                    LinkCount--;
                }
                counter++;
                CheckSeed(input, effects);
                break;
            case Phase.Seed:
                if (input.End)
                {
                    Set(12, effects);
                    State = resume;
                    seedWait = 0;
                    volleys++;
                    effects.AdvanceAnimation = false;
                }
                else if (input.Marker && input.MainSlot)
                    SpawnAt(effects, Child.Seed, 0, -32);
                break;
            case Phase.Release:
                VelocityX = VelocityY = 0;
                State = Phase.Drop;
                goto case Phase.Drop;
            case Phase.Drop:
                Flight = true;
                if (Move(input, 64).Floor)
                {
                    Set(13, effects);
                    State = Phase.Retract;
                }
                break;
            case Phase.Retract:
                if (input.LinkSignal == 2)
                {
                    CurrentShape = WireSpongeContact.Shape.Standing;
                    State = Phase.Choose;
                }
                effects.AdvanceAnimation = !input.Marker;
                break;
        }
    }

    private void CheckSeed(Input input, Effects effects)
    {
        // $A926 selects a return phase before $A909 reuses the extension counter.
        if (Behind(input.PlayerX) || volleys == 6 || input.ActiveSeeds >= 4)
            State = Phase.Release;
        else if (seedWait == 5)
        {
            Set(53, effects);
            resume = State;
            State = Phase.Seed;
            return;
        }
        else
            seedWait++;

        if (++counter == 10)
        {
            counter = 0;
            if (Draw(input) is >= 64 and < 192)
                State = State == Phase.Ascend ? Phase.Descend : Phase.Ascend;
        }
    }

    private void Charge(Input input, Effects effects)
    {
        switch (State)
        {
            case Phase.Charge:
                Flight = false;
                effects.Cue = 0x74;
                Set(16, effects);
                Timer = 72;
                State = Phase.Charging;
                goto case Phase.Charging;
            case Phase.Charging:
                if (Timer == 12)
                {
                    State = Phase.Flash;
                    Set(17, effects);
                    effects.AdvanceAnimation = false;
                }
                else if ((input.Clock & 3) == 0)
                    Timer--;
                break;
            case Phase.Flash:
                if (input.End)
                {
                    State = Phase.Storm;
                    Set(52, effects);
                    effects.AdvanceAnimation = false;
                }
                else if (input.Marker)
                {
                    effects.Cue = 0x29;
                    if (input.SmallSlots != 0) SpawnAt(effects, Child.Flash, 0, 0);
                }
                break;
            case Phase.Storm:
                if (input.End)
                {
                    effects.Cue = 0x2B;
                    State = Phase.Strike;
                    if (input.MainSlot)
                    {
                        SpawnAt(effects, Child.Storm, 0, -82);
                        counter = 0;
                        Timer = 20;
                    }
                }
                break;
            case Phase.Strike:
                if (--Timer != 0)
                    break;
                effects.Cue = 0x2B;
                Timer = 20;
                if (input.MainSlot)
                {
                    // $A969 consumes rejected offsets too. The caller expects an in-room body.
                    ReadOnlySpan<int> offsets = [-56, 56, -112, 112, -168, 168, -224, 224];
                    int offset;
                    do
                    {
                        if (counter >= offsets.Length)
                            throw new InvalidOperationException("No in-room lightning target in the reviewed offset table.");
                        offset = offsets[counter++];
                    }
                    while (unchecked((ushort) (X + offset - input.CameraX - 8)) >= 240);
                    SpawnAt(effects, Child.Lightning, offset, -34);
                }
                if (counter < 3)
                    break;
                BoostTime = 600;
                ContactDamage = 7;
                State = Phase.Recover;
                if (input.SmallSlots != 0)
                {
                    SpawnAt(effects, Child.Aura, 0, 0);
                    Set(31, effects);
                }
                effects.AdvanceAnimation = false;
                break;
            case Phase.Recover:
                if (input.End)
                    State = Phase.Choose;
                break;
        }
    }

    private void Recoil(Input input, Effects effects)
    {
        if (State == Phase.Hurt)
        {
            if (input.End)
                State = Phase.Choose;
            return;
        }
        if (State == Phase.Recoil)
        {
            FacingRight = Delta(input.PlayerX) < 0;
            VelocityX = (short) (FacingRight ? -256 : 256);
            VelocityY = 0x221;
            Set(18, effects);
            State = Phase.Knockback;
            CurrentShape = WireSpongeContact.Shape.Standing;
        }
        var contacts = Move(input, 64);
        if (contacts.Floor)
        {
            VelocityY = 0;
            State = Phase.Hurt;
        }
        else if (contacts.Wall)
            VelocityX = 0;
    }

    private void Finish(Input input, Effects effects)
    {
        if (State == Phase.Defeat)
        {
            effects.CancelChildren = true;
            State = split ? Phase.Split : Phase.Explosion;
            if (!split)
                Set(18, effects);
        }
        else if (State != Phase.Complete)
        {
            if (input.DefeatComplete)
                Complete(effects);
            else
                effects.AdvanceAnimation = State == Phase.Explosion;
        }
    }

    private void Complete(Effects effects)
    {
        State = Phase.Complete;
        effects.AwardWeapon = !Rematch;
        effects.ClearRematch = Rematch;
    }
}
