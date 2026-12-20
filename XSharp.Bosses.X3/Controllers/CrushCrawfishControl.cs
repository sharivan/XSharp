using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

public enum CrushCrawfishProjectile : byte
{
    None,
    Claw,
    Volley,
    Contact
}

/// <summary>One X3 logic update. Terrain inputs contain resolved integer coordinates for this move.</summary>
public readonly record struct CrushCrawfishInput(Vector Camera, Vector Player)
{
    public bool Gauntlet { get; init; }
    public bool SelectedForRematch { get; init; }
    public byte PlayerState { get; init; }
    public bool RequestMusic { get; init; }
    public bool AlreadyCleared { get; init; }
    public bool RoomBusy { get; init; }
    public bool PlayerGrounded { get; init; }
    public int FrameCounter { get; init; }
    public Func<Vector, Vector, CrushCrawfishTerrain.Contact>? Terrain { get; init; }
    public Func<Vector, bool>? Overlap { get; init; }
    public int? FloorY { get; init; }
    public int? WallX { get; init; }
    public bool PlayerOverlap { get; init; }
    public bool PlayerAlive { get; init; } = true;
    public bool EscapeInput { get; init; }
    public bool ProjectileSlotFree { get; init; } = true;
    public bool ClawReturned { get; init; }
    public ushort RandomValue { get; init; }
    // Net damage accepted by the active receiver, before the actor's own reaction handler.
    public byte AcceptedDamage { get; init; }
    public byte WeaponId { get; init; }
    public bool DefeatEffectComplete { get; init; }
}

/// <summary>X3 event 54. State, step and selectors follow the body dispatch at $03:D03D.</summary>
[XSharp.Serialization.Serializable]
public sealed class CrushCrawfishControl
{
    public const byte EventId = 0x54;
    public const byte ProjectileId = 0x24;

    private sbyte horizontalSpeed;
    private byte sequenceIndex;
    private byte escapeCount;
    private byte window;
    private bool useClawNext;
    private byte verticalSpeed;
    private byte defeatStep;

    public Vector Origin { get; private set; }
    public Vector Velocity => new(horizontalSpeed, verticalSpeed);
    public bool FacingRight { get; private set; }
    public byte Mode { get; private set; }
    public byte State { get; private set; }
    public byte Step { get; private set; }
    public byte Timer { get; private set; }
    public byte Health { get; private set; }
    public byte ContactDamage { get; private set; }
    public byte Receiver { get; private set; }
    public byte HitCooldown { get; private set; }
    public byte Selector { get; private set; }
    public int AnimationAge { get; private set; }
    public byte AnimationTicks { get; private set; }
    public byte Marker { get; private set; }
    public byte Pose { get; private set; }
    public bool ClawAttached { get; private set; }
    public bool PlayerAboveMidpointAtWindup { get; private set; }
    public bool Removed { get; private set; }

    // Requests only last for the update which produced them.
    public byte EntryCommand { get; private set; }
    public byte MusicCommand { get; private set; }
    public byte SoundCommand { get; private set; }
    public byte HitSound { get; private set; }
    public bool DamageAccepted { get; private set; }
    public bool DashEffect { get; private set; }
    public Vector DashEffectOrigin { get; private set; }
    public bool GrabStarted { get; private set; }
    public bool ReleasePlayer { get; private set; }
    public bool HurtHeldPlayer { get; private set; }
    public bool HoldPlayer { get; private set; }
    public Vector HeldPlayerOrigin { get; private set; }
    public bool RandomUsed { get; private set; }
    public CrushCrawfishProjectile ProjectileRequest { get; private set; }
    public bool ProjectileCreated { get; private set; }
    public Vector ProjectileOrigin { get; private set; }
    public bool RequestDefeatEffect { get; private set; }

    public CrushCrawfishControl() { }

    public CrushCrawfishControl(Vector origin)
    {
        Origin = origin;
    }

    public void Advance(CrushCrawfishInput input, Func<CrushCrawfishContact.ResolvedHit?>? weapons = null,
        Func<bool>? nextRandom = null)
    {
        EntryCommand = MusicCommand = SoundCommand = HitSound = 0;
        DamageAccepted = DashEffect = false;
        DashEffectOrigin = default;
        GrabStarted = ReleasePlayer = HurtHeldPlayer = RandomUsed = false;
        HoldPlayer = false;
        HeldPlayerOrigin = default;
        ProjectileRequest = CrushCrawfishProjectile.None;
        ProjectileCreated = RequestDefeatEffect = false;
        ProjectileOrigin = default;
        if (Removed)
            return;

        if (Mode == 4)
        {
            Defeat(input);
            return;
        }
        if (Mode == 0)
        {
            if (!Enter(input))
                return;
        }
        else
        {
            if (input.ClawReturned)
                ClawAttached = true;
            if (HitCooldown != 0 && --HitCooldown == 0)
                Receiver = 0x17;
            switch (State)
            {
                case 0: Dash(input); break;
                case 2: ReverseDash(input); break;
                case 4: ThrowClaw(input); break;
                case 6: Volley(input); break;
                case 8: Choose(input, nextRandom); break;
                case 10:
                case 12: Recover(); break;
                default: throw new InvalidOperationException("Unknown Crush Crawfish action.");
            }
            // $03:D1E2..D1F6. Resolve against the post-action position and the
            // receiver restored by $02:DF64, even during the second cooldown.
            if (weapons?.Invoke() is { } hit)
                input = input with { AcceptedDamage = hit.Damage, WeaponId = hit.WeaponId };
            ReceiveHit(input);
        }
        AdvanceAnimation();
    }

    private void Face(Vector player)
    {
        FacingRight = unchecked((short) (player.X.Floor() - Origin.X.Floor())) >= 0;
    }

    // $03:D082..D1E1. Positioning overwrites only the integer parts of the event slot.
    private bool Enter(CrushCrawfishInput input)
    {
        if (State == 0)
        {
            if (input.Gauntlet ? !input.SelectedForRematch : input.AlreadyCleared)
                Removed = true;
            else if (!input.Gauntlet || input.PlayerState == 0)
            {
                State = 2;
                EntryCommand = 0x5B;
                if (input.RequestMusic)
                    MusicCommand = 0x27;
            }
            return false;
        }
        if (State == 2)
        {
            if (input.RoomBusy || !input.PlayerGrounded)
                return false;
            Receiver = 0x17;
            ContactDamage = 4;
            ClawAttached = true;
            Face(input.Player);
            Origin = input.Camera.RoundToFloor() + new Vector(192, -32) + (Origin - Origin.RoundToFloor());
            verticalSpeed = 3;
            State = 4;
        }
        switch (Step)
        {
            case 0:
                SetAnimation(0);
                Step = 2;
                break;
            case 2:
                Origin += Velocity;
                if (Origin.Y.Floor() > input.Camera.Y.Floor() + 152 && ResolveTerrain(input).Grounded)
                {
                    Step = 4;
                    SetAnimation(0);
                }
                break;
            case 4:
                if ((Marker & 0x80) != 0)
                {
                    SetAnimation(4);
                    Step = 6;
                }
                break;
            case 6:
                if ((Marker & 0x80) != 0)
                {
                    Step = 8;
                    Timer = 2;
                }
                break;
            case 8:
                if (--Timer != 0)
                    break;
                Timer = 2;
                if (Health < 32)
                {
                    Health++;
                    SoundCommand = 0x15;
                    break;
                }
                Face(input.Player);
                Mode = 2;
                if (input.RequestMusic)
                    MusicCommand = 0x1A;
                State = Step = 0;
                Timer = 30;
                break;
        }
        return true;
    }

    private void Dash(CrushCrawfishInput input)
    {
        if (Step == 0)
        {
            Face(input.Player);
            int localX = Origin.X.Floor() & 255;
            if (FacingRight ? localX >= 192 : localX < 64)
                FacingRight = !FacingRight;
            horizontalSpeed = FacingRight ? (sbyte) 3 : (sbyte) -3;
            Timer = 30;
            Step = 2;
            SetAnimation(1);
        }
        else if (Step == 2)
        {
            if ((Marker & 0x80) == 0)
                return;
            if (--Timer != 0)
            {
                if (DashMove(input, 24) && input.PlayerAlive)
                {
                    GrabStarted = true;
                    ContactDamage = 1;
                    Timer = 191;
                    window = 30;
                    escapeCount = 0;
                    Step = 4;
                    SetAnimation(5);
                    return;
                }
                if (!ResolveTerrain(input).Wall)
                    return;
            }
            Step = 0;
            Wait(40);
        }
        else
            Hold(input);
    }

    private bool DashMove(CrushCrawfishInput input, int effectOffset)
    {
        Origin += new Vector(Velocity.X, 0);
        // $03:D5C8..D5F3 and $02:DF8A use the global clock and the
        // integer position before either player contact or terrain correction.
        if ((input.FrameCounter & 3) == 0)
        {
            DashEffect = true;
            DashEffectOrigin = Origin.RoundToFloor() + new Vector(FacingRight ? -effectOffset : effectOffset, 24);
        }
        return input.Overlap?.Invoke(Origin) ?? input.PlayerOverlap;
    }

    private (bool Grounded, bool Wall) ResolveTerrain(CrushCrawfishInput input)
    {
        if (input.Terrain is { } terrain)
        {
            var contact = terrain(Origin, Velocity);
            Origin = contact.Position;
            return (contact.Grounded, contact.Wall);
        }
        if (input.FloorY is int y)
            Origin += (0, y - Origin.Y.Floor());
        if (input.WallX is int x)
            Origin += (x - Origin.X.Floor(), 0);
        return (input.FloorY.HasValue, input.WallX.HasValue);
    }

    // $06:EC6F..EC86. The active pose selects the integer position written to the held player.
    private void Hold(CrushCrawfishInput input)
    {
        var (x, y) = (Marker & 3) switch
        {
            0 => (46, -8),
            1 => (8, -34),
            2 => (-8, -34),
            _ => (-8, -48)
        };
        HoldPlayer = true;
        HeldPlayerOrigin = Origin.RoundToFloor() + new Vector(FacingRight ? x : -x, y);
        if (--Timer != 0)
        {
            if (input.EscapeInput)
                escapeCount++;
            if (--window != 0 || escapeCount < 8)
            {
                if (window == 0)
                {
                    window = 30;
                    escapeCount = 0;
                }
                if (Timer == 16)
                    SoundCommand = 0x71;
                HurtHeldPlayer = (Timer & 31) == 0;
                return;
            }
        }
        ReleasePlayer = true;
        ContactDamage = 4;
        Wait(90);
    }

    private void ReverseDash(CrushCrawfishInput input)
    {
        if (Step == 0)
        {
            if (Timer != 0)
            {
                Timer--;
                return;
            }
            horizontalSpeed = FacingRight ? (sbyte) -5 : (sbyte) 5;
            Step = 2;
            SetAnimation(2);
        }
        else if (Step == 2)
        {
            if ((Marker & 0x80) == 0)
                return;
            if (DashMove(input, -16))
            {
                RequestProjectile(CrushCrawfishProjectile.Contact, input.Player, input);
                Timer = 120;
                Step = 4;
                SetAnimation(5);
            }
            else if (ResolveTerrain(input).Wall)
            {
                Face(input.Player);
                Timer = 60;
                Step = 4;
                SetAnimation(0);
            }
        }
        else if (--Timer == 0)
            Wait(20);
    }

    private void ThrowClaw(CrushCrawfishInput input)
    {
        if (Step == 0)
        {
            Face(input.Player);
            PlayerAboveMidpointAtWindup = (input.Player.Y.Floor() & 0x80) == 0;
            Step = 2;
            SetAnimation(2);
        }
        else if (Step == 2)
        {
            if ((Marker & 0x40) == 0)
                return;
            RequestProjectile(CrushCrawfishProjectile.Claw, Origin, input);
            // $03:D467 clears the bit even when $02:D8DE could not find a free slot.
            ClawAttached = false;
            SoundCommand = 0x70;
            Step = 4;
            SetAnimation(6);
        }
        else if (ClawAttached)
            Wait(30);
    }

    private void Volley(CrushCrawfishInput input)
    {
        if (Step == 0)
        {
            window = 2;
            StartVolley(input.Player);
        }
        else if (Step == 2)
        {
            if ((Marker & 0x40) == 0)
                return;
            RequestProjectile(CrushCrawfishProjectile.Volley, Origin, input);
            SoundCommand = 0x72;
            Step = 4;
        }
        else if (Step == 4)
        {
            if ((Marker & 0x80) == 0)
                return;
            Step = 6;
            Timer = 30;
            SetAnimation(0);
        }
        else if (--Timer == 0)
        {
            if (--window == 0)
                State = 8;
            else
                StartVolley(input.Player);
        }
    }

    private void StartVolley(Vector player)
    {
        Face(player);
        Step = 2;
        SetAnimation(11);
    }

    private void RequestProjectile(CrushCrawfishProjectile kind, Vector position, CrushCrawfishInput input)
    {
        ProjectileRequest = kind;
        ProjectileOrigin = position.RoundToFloor();
        ProjectileCreated = input.ProjectileSlotFree;
    }

    private void Wait(byte duration)
    {
        State = 8;
        Timer = duration;
        SetAnimation(0);
    }

    // $03:D4FF. Both tests read a single byte, including the player's room-local Y.
    private void Choose(CrushCrawfishInput input, Func<bool>? nextRandom)
    {
        if (Timer != 0)
        {
            Timer--;
            return;
        }
        Step = 0;
        if ((input.Player.Y.Floor() & 255) < 144)
        {
            useClawNext = !useClawNext;
            State = useClawNext ? (byte) 4 : (byte) 6;
            return;
        }
        RandomUsed = Health < 16;
        if (RandomUsed && (nextRandom?.Invoke() ?? (input.RandomValue & 1) != 0))
        {
            Timer = 10;
            State = 2;
            Face(input.Player);
            FacingRight = !FacingRight;
        }
        else
            State = 0;
    }

    private void ReceiveHit(CrushCrawfishInput input)
    {
        if (input.AcceptedDamage == 0)
            return;
        DamageAccepted = true;
        if (input.AcceptedDamage >= Health)
        {
            ReleasePlayer |= GrabStarted || HoldPlayer;
            Health = 0;
            Mode = 4;
            State = Step = 0;
            SetAnimation(ClawAttached ? (byte) 12 : (byte) 13);
            return;
        }
        Health -= input.AcceptedDamage;
        if (HitCooldown != 0)
            return;
        if (CrushCrawfishContact.IsWeakness(input.WeaponId))
        {
            State = input.WeaponId == 0x12 ? (byte) 12 : (byte) 10;
            ReleasePlayer |= input.PlayerState == 0x16 || GrabStarted || HoldPlayer;
            Timer = 60;
            SetAnimation(ClawAttached ? (byte) 12 : (byte) 13);
        }
        HitSound = 0x21;
        HitCooldown = 60;
        Receiver = 1;
    }

    private void Recover()
    {
        if (Timer != 0 && (--Timer != 0 || State == 10))
            return;
        if (!ClawAttached)
            return;
        HitCooldown = 90;
        Step = 0;
        Wait(10);
    }

    private void Defeat(CrushCrawfishInput input)
    {
        if (defeatStep == 0)
        {
            Timer = 60;
            defeatStep = 2;
        }
        else if (defeatStep == 2)
        {
            if (Timer != 0)
                Timer--;
            else
            {
                RequestDefeatEffect = true;
                if (input.DefeatEffectComplete)
                    defeatStep = 4;
            }
        }
        else
            Removed = true;
    }

    // Group 68. Set and advance run on the same update. The state handler reads
    // the previous marker before the animation clock moves to the next pose.
    private readonly record struct Key(byte Ticks, byte Pose, byte Marker = 0);
    private static readonly Key[] Idle = [new(255, 0, 0x80)];
    private static readonly Key[] Charge = [new(5, 0), new(5, 1), new(245, 2, 0x80)];
    private static readonly Key[] RaiseClaw = [new(5, 0), new(5, 3), new(5, 4), new(245, 5, 0xC0)];
    private static readonly Key[] Entrance = [
        new(10, 0), new(7, 3), new(7, 4), new(20, 5),
        new(10, 6), new(10, 7), new(10, 6), new(100, 7, 0x80)
    ];
    private static readonly Key[] Grab = [new(5, 2), new(5, 1, 1), new(5, 6, 2), new(5, 7, 0x83)];
    private static readonly Key[] Detached = [new(255, 25, 0x80)];
    private static readonly Key[] Shoot = [new(5, 0), new(5, 3), new(5, 14), new(5, 15, 0x40), new(5, 14, 0x80)];
    private static readonly Key[] Stagger = [new(255, 17, 0x80)];
    private static readonly Key[] DetachedStagger = [new(255, 38, 0x80)];

    private void SetAnimation(byte selector)
    {
        Selector = selector;
        AnimationAge = 0;
        sequenceIndex = 0;
        ReadPose();
    }

    private void AdvanceAnimation()
    {
        AnimationAge++;
        if (--AnimationTicks != 0)
            return;
        if ((Marker & 0x80) == 0)
            sequenceIndex++;
        else if (Selector == 5)
            sequenceIndex = 2;
        else if (Selector is 4 or 11)
            sequenceIndex = 0;
        ReadPose();
    }

    private void ReadPose()
    {
        var sequence = Selector switch
        {
            0 => Idle,
            1 => Charge,
            2 => RaiseClaw,
            4 => Entrance,
            5 => Grab,
            6 => Detached,
            11 => Shoot,
            12 => Stagger,
            13 => DetachedStagger,
            _ => throw new InvalidOperationException("Unknown Crush Crawfish selector.")
        };
        var key = sequence[sequenceIndex];
        AnimationTicks = key.Ticks;
        Marker = key.Marker;
        Pose = key.Pose;
    }
}
