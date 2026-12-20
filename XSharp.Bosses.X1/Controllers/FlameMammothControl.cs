namespace XSharp.Bosses.X1;

internal enum MammothPhase { Waiting, Entrance, Combat, Defeat, Removed }
internal enum MammothAttack { Jump, Oil, Fire, Reverse }
internal enum MammothProjectile { Fire, Oil }

/// <summary>Corrections from the host's terrain pass, in 1/256 pixels.</summary>
internal readonly record struct MammothTerrain(bool Ground = false, bool Side = false, bool Ceiling = false,
    int? X256 = null, int? Y256 = null);

internal interface IMammothFrame
{
    MammothTerrain Probe(FlameMammothControl body);
    MammothInput AfterMotion(MammothInput input);
}

internal interface IMammothShotFrame
{
    MammothShotInput AfterMotion(MammothShotInput input);
}

/// <summary>Coordinates are unsigned integer pixels. WeaponColumn is the first eligible overlapping shot.
/// FirstSlotOilX refers to the first physical projectile slot only. RightEdge is the right view origin + 256.</summary>
internal readonly record struct MammothInput(ushort PlayerX, ushort PlayerScreenY,
    MammothTerrain Terrain = default, bool TrunkSlotBusy = false, bool PreviouslyCleared = false,
    bool ShotSlotBusy = false, byte? WeaponColumn = null, bool PlayerGrounded = false,
    bool StunBlocked = false, bool PlayerDead = false, int ActiveOil = 0, ushort? FirstSlotOilX = null,
    ushort LeftEdge = 0, ushort RightEdge = 0, bool DefeatComplete = false, IMammothFrame? Frame = null, int CustomDamage = 0);

internal readonly record struct MammothSpawn(MammothProjectile Kind, ushort X, ushort Y, bool Right);

internal struct MammothResult
{
    internal bool SpawnTrunk, DetachTrunk, LockPlayer, ReleasePlayer, StartDefeat, EndRefight;
    internal bool FireAttempt, OilAttempt, ContactCheck, Blink;
    internal byte? TrunkAnimation, StageScript;
    internal byte Shake, Stun;
    internal MammothSpawn? Spawn;
}

/// <summary>X1 event 0C, $87:91A7. One call per active update. Upward velocity is positive.
/// Supply shared random bytes only on demand. A rejected choice consumes another byte immediately.</summary>
[XSharp.Serialization.Serializable]
internal sealed class FlameMammothControl
{
    private const int WorldMask = 0xFFFFFF;
    private readonly bool refight;
    private bool hitDisabled;
    private int animationAge;

    internal MammothPhase Phase { get; private set; }
    internal MammothAttack Attack { get; private set; }
    internal byte Step { get; private set; }
    internal byte Animation { get; private set; }
    internal int X256 { get; private set; }
    internal int Y256 { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal bool Right { get; private set; }
    internal byte Timer { get; private set; }
    internal byte Health { get; private set; }
    internal byte HitClock { get; private set; }
    internal byte StunClock { get; private set; }
    internal byte TrunkStrength { get; private set; } = 3;
    internal byte FireRemaining { get; private set; }
    internal byte BeltScript { get; private set; } = 2;
    internal byte Repetitions { get; private set; }

    private FlameMammothControl() { }

    internal FlameMammothControl(ushort x, ushort y, bool refight = false)
    {
        X256 = x << 8;
        Y256 = y << 8;
        this.refight = refight;
    }

    internal MammothResult Advance(MammothInput input, Func<byte>? random = null)
    {
        MammothResult result = default;
        switch (Phase)
        {
            case MammothPhase.Waiting:
                if (Step == 0)
                {
                    if (!refight && input.PreviouslyCleared)
                    {
                        Phase = MammothPhase.Removed;
                        break;
                    }
                    Timer = 60;
                    if (input.TrunkSlotBusy)
                        break;
                    result.SpawnTrunk = true;
                    Step = 1;
                }
                if (--Timer == 0)
                {
                    Phase = MammothPhase.Entrance;
                    Step = 0;
                }
                break;
            case MammothPhase.Entrance:
                Enter(input, ref result);
                break;
            case MammothPhase.Combat:
                bool recovering = IsRecovering();
                switch (Attack)
                {
                    case MammothAttack.Jump:
                        Jump(input, ref result);
                        break;
                    case MammothAttack.Oil:
                        Oil(input, ref result);
                        break;
                    case MammothAttack.Fire:
                        Fire(input, ref result, random);
                        break;
                    case MammothAttack.Reverse:
                        Reverse(input, ref result);
                        break;
                }
                if (recovering && --Timer == 0)
                    Choose(input, random);
                CombatContact(input.Frame?.AfterMotion(input) ?? input, ref result);
                break;
            case MammothPhase.Defeat:
                if (input.DefeatComplete)
                {
                    result.EndRefight = refight;
                    Phase = MammothPhase.Removed;
                }
                break;
        }
        return result;
    }

    private void Enter(MammothInput input, ref MammothResult result)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Select(0, 6, ref result);
                X256 = (X256 + (64 << 8)) & WorldMask;
                break;
            case 2:
                Resolve(input);
                if (unchecked((ushort) ((X256 >> 8) - input.PlayerX)) < 128)
                {
                    result.LockPlayer = true;
                    Step = 4;
                    Select(12, 19, ref result);
                }
                break;
            case 4:
                if (++animationAge == 21)
                    Step = 6;
                break;
            case 6:
                // The fill clock doubles as the following wait timer.
                if ((++Timer & 1) != 0 && ++Health == 32)
                    Step = 8;
                break;
            case 8:
                if (--Timer == 0)
                {
                    Step = 0;
                    Phase = MammothPhase.Combat;
                    result.ReleasePlayer = true;
                }
                break;
        }
    }

    private void Jump(MammothInput input, ref MammothResult result)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Face(input);
                Select(1, 7, ref result);
                Horizontal = unchecked((short) ((input.PlayerX - (X256 >> 8)) * 4));
                Upward = 0x593;
                break;
            case 2:
                Resolve(input);
                if (++animationAge == 17)
                {
                    Step = 4;
                    Move();
                }
                break;
            case 4:
                Move();
                Resolve(input);
                if (Upward < 0)
                {
                    Step = 6;
                    Select(3, 9, ref result);
                }
                break;
            case 6:
                Move();
                if (Resolve(input).Ground)
                {
                    Step = 8;
                    Select(4, 10, ref result);
                    StunClock = 30;
                    result.Shake = 75;
                }
                break;
            case 8:
                Resolve(input);
                if (++animationAge == 10)
                    Recover(10, 60, ref result);
                break;
            case 10:
                Face(input);
                Resolve(input);
                break;
        }
    }

    private void Move()
    {
        Upward = unchecked((short) (Upward - 48));
        X256 = (X256 + Horizontal) & WorldMask;
        Y256 = (Y256 - Upward) & WorldMask;
    }

    private void Oil(MammothInput input, ref MammothResult result)
    {
        if (Step != 2)
            Face(input);
        Resolve(input);
        if (Step == 0)
        {
            Step = 2;
            Select(13, 22, ref result);
        }
        else if (Step == 2)
        {
            if (++animationAge == 40)
            {
                result.OilAttempt = true;
                if (!input.ShotSlotBusy)
                    result.Spawn = Shot(MammothProjectile.Oil, 46, 6);
            }
            else if (animationAge == 69)
                Recover(4, 60, ref result);
        }
    }

    private void Fire(MammothInput input, ref MammothResult result, Func<byte>? random)
    {
        if (Step != 0)
            Face(input);
        Resolve(input);
        if (Step == 0)
        {
            Step = 2;
            Select(5, 11, ref result);
            if (FireRemaining == 0)
            {
                int roll = Roll(random);
                FireRemaining = (byte) ((roll & 1) == 0 ? 4 : ((roll >> 1) & 15) < 3 ? 3 : 5);
            }
            return;
        }
        if (Step != 2)
            return;
        animationAge++;
        if (animationAge == 19)
        {
            result.FireAttempt = true;
            if (!input.ShotSlotBusy)
                result.Spawn = Shot(MammothProjectile.Fire, 42, 7);
            FireRemaining--;
            return;
        }
        if (animationAge == 44 && FireRemaining == 0)
            Recover(4, 90, ref result);
        else if (animationAge == 45)
            animationAge = 0;
        CheckOilEdge(input);
    }

    private MammothSpawn Shot(MammothProjectile kind, int dx, int dy) =>
        new(kind, unchecked((ushort) ((X256 >> 8) + (Right ? dx : -dx))),
            unchecked((ushort) ((Y256 >> 8) - dy)), Right);

    private void Reverse(MammothInput input, ref MammothResult result)
    {
        Resolve(input);
        switch (Step)
        {
            case 0:
                Step = 2;
                Select(12, 19, ref result);
                Face(input);
                break;
            case 2:
                if (++animationAge == 21)
                {
                    Timer = 60;
                    Step = 4;
                }
                break;
            case 4:
                if (--Timer == 0)
                {
                    BeltScript ^= 1;
                    result.StageScript = BeltScript;
                    Recover(6, 60, ref result);
                }
                break;
            case 6:
                Face(input);
                break;
        }
    }

    private void Select(byte selector, byte trunk, ref MammothResult result)
    {
        Animation = selector;
        animationAge = 0;
        result.TrunkAnimation = trunk;
    }

    private void Recover(byte step, byte delay, ref MammothResult result)
    {
        Step = step;
        Timer = delay;
        Select(0, 6, ref result);
    }

    private void Face(MammothInput input) => Right = input.PlayerX >= (X256 >> 8);

    private MammothTerrain Resolve(MammothInput input)
    {
        var terrain = input.Frame?.Probe(this) ?? input.Terrain;
        X256 = terrain.X256 ?? X256;
        Y256 = terrain.Y256 ?? Y256;
        return terrain;
    }

    private bool IsRecovering() => Attack switch
    {
        MammothAttack.Jump => Step == 10,
        MammothAttack.Reverse => Step == 6,
        _ => Step == 4
    };

    private static byte Roll(Func<byte>? random) =>
        random?.Invoke() ?? throw new InvalidOperationException("A shared X1 random byte is required.");

    // $86:C843. Each band has 16 equally indexed outcomes. The trunkless rows
    // contain only jumping and fire. The farthest intact row skips fire entirely.
    internal static MammothAttack Pick(int distance, bool trunk, byte roll)
    {
        int n = roll & 15;
        if (!trunk)
            return n < (distance < 80 ? 4 : distance < 128 ? 10 : 16) ? MammothAttack.Jump : MammothAttack.Fire;
        if (n < (distance < 80 ? 2 : distance < 128 ? 5 : 12))
            return MammothAttack.Jump;
        if (n < (distance < 80 ? 6 : distance < 128 ? 10 : 14))
            return MammothAttack.Oil;
        return n < (distance < 80 ? 12 : 14) ? MammothAttack.Fire : MammothAttack.Reverse;
    }

    private void Choose(MammothInput input, Func<byte>? random)
    {
        Step = 0;
        if (Attack == MammothAttack.Reverse && FireRemaining != 0)
        {
            Attack = MammothAttack.Fire;
            Repetitions = 1;
            return;
        }
        if (input.PlayerScreenY < 112)
        {
            Repetitions = Attack == MammothAttack.Jump ? unchecked((byte) (Repetitions + 1)) : (byte) 1;
            Attack = MammothAttack.Jump;
            return;
        }

        int distance = System.Math.Abs((X256 >> 8) - input.PlayerX);
        bool trunk = TrunkStrength != 0;
        while (true)
        {
            var next = Pick(distance, trunk, Roll(random));
            if (next == MammothAttack.Oil && input.ActiveOil >= 2)
                continue;
            if (trunk && next == Attack && Repetitions >= 3)
                continue;
            Repetitions = next == Attack ? unchecked((byte) (Repetitions + 1)) : (byte) 1;
            Attack = next;
            CheckOilEdge(input);
            return;
        }
    }

    private void CheckOilEdge(MammothInput input)
    {
        // $87:978C compares the next slot pointer with $0040, so only the
        // first physical slot contributes here. The two-oil cap scans all eight.
        if (TrunkStrength == 0 || input.FirstSlotOilX is not ushort oil)
            return;
        int distance = (BeltScript & 1) == 0 ? input.RightEdge - oil : oil - input.LeftEdge;
        if (distance is >= 0 and < 64)
        {
            Attack = MammothAttack.Reverse;
            Repetitions = 1;
            Step = 0;
        }
    }

    private void CombatContact(MammothInput input, ref MammothResult result)
    {
        if (!hitDisabled && (input.WeaponColumn.HasValue || input.CustomDamage > 0))
        {
            int damage = input.WeaponColumn is byte column ? Damage(column, HitClock != 0)
                : HitClock == 0 ? input.CustomDamage : 0;
            if (damage >= Health)
            {
                Health = 0;
                Phase = MammothPhase.Defeat;
                Step = 0;
                Face(input);
                Select(20, 21, ref result);
                if (!refight)
                    result.StageScript = 4;
                result.StartDefeat = true;
                return;
            }
            if (damage > 0)
            {
                Health -= (byte) damage;
                HitClock = 60;
                if ((input.WeaponColumn is 13 or 22) && TrunkStrength > 0 && --TrunkStrength == 0)
                    result.DetachTrunk = true;
            }
        }
        if (HitClock > 0)
            result.Blink = (--HitClock & 3) == 0;
        result.ContactCheck = true;
        hitDisabled |= input.PlayerDead;
        if (StunClock == 0)
            return;
        if (input.PlayerGrounded && !input.StunBlocked)
        {
            result.Stun = StunClock;
            StunClock = 0;
        }
        else
            StunClock--;
    }

    // Selectors 8 and 5 in the X1 damage table. Column 27 defeats even during recovery.
    internal static int Damage(byte column, bool recovering)
    {
        if (column == 27)
            return 127;
        if (column >= 30 || recovering)
            return 0;
        return column switch
        {
            4 => 32,
            20 => 4,
            11 => 3,
            2 or 3 or 5 or 6 or 16 or 18 or 19 or 21 or 22 or 23 => 2,
            17 => 0,
            _ => 1
        };
    }
}

internal enum MammothShotPhase { New, Flying, Impact, Puddle, Igniting, Rising, Burning, Removed }

internal readonly record struct MammothShotInput(ushort PlayerX, MammothTerrain Terrain = default,
    bool ParentDefeated = false, bool TouchingFire = false, bool TouchingPlayer = false,
    ushort PreviousPlayerX = 0, IMammothShotFrame? Frame = null);

internal struct MammothShotResult
{
    internal bool ContactCheck, Splash, Ignite;
    internal ushort? AdjustedPlayerX;
    internal byte FlameContactOffset;
}

/// <summary>Enemy projectile 20 ($87:8637) or 21 ($87:86E2). The host supplies slot overlap and terrain.</summary>
[XSharp.Serialization.Serializable]
internal sealed class FlameMammothShotControl
{
    private readonly bool right;
    private int age;
    internal MammothShotPhase Phase { get; private set; }
    internal MammothProjectile Kind { get; }
    internal int X256 { get; private set; }
    internal int Y256 { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal byte Animation { get; private set; }
    internal byte BurnRemaining { get; private set; }

    private FlameMammothShotControl() { }

    internal FlameMammothShotControl(MammothSpawn spawn, byte fractionX = 0, byte fractionY = 0)
    {
        Kind = spawn.Kind;
        right = spawn.Right;
        X256 = (spawn.X << 8) | fractionX;
        Y256 = (spawn.Y << 8) | fractionY;
    }

    internal MammothShotResult Advance(MammothShotInput input, Func<byte>? random = null)
    {
        MammothShotResult result = default;
        if (input.ParentDefeated)
            Phase = MammothShotPhase.Removed;
        if (Phase == MammothShotPhase.Removed)
            return result;
        if (Phase == MammothShotPhase.New)
        {
            if (Kind == MammothProjectile.Oil)
            {
                int roll = random?.Invoke() ?? throw new InvalidOperationException("Oil launch requires an X1 random byte.");
                Horizontal = (short) ((right ? 640 : -768) + (roll & 127));
                Upward = 512;
                Select(MammothShotPhase.Flying, 14);
                return result;
            }
            int distance = System.Math.Abs((X256 >> 8) - input.PlayerX);
            Horizontal = (short) ((right ? 1 : -1) * (distance < 80 ? 608 : 1088));
            Select(MammothShotPhase.Flying, 23);
        }
        age++;
        if (Phase == MammothShotPhase.Flying)
        {
            Upward = unchecked((short) (Upward - (Kind == MammothProjectile.Fire ? 16 : 48)));
            X256 = (X256 + Horizontal) & 0xFFFFFF;
            Y256 = (Y256 - Upward) & 0xFFFFFF;
        }
        input = input.Frame?.AfterMotion(input) ?? input;
        var terrain = input.Terrain;
        X256 = terrain.X256 ?? X256;
        Y256 = terrain.Y256 ?? Y256;
        if (Kind == MammothProjectile.Fire)
        {
            if (Phase == MammothShotPhase.Flying && (terrain.Ground || terrain.Side || terrain.Ceiling))
                Select(MammothShotPhase.Impact, 24);
            else if (Phase == MammothShotPhase.Impact && age == 17)
                Phase = MammothShotPhase.Removed;
            result.ContactCheck = Phase != MammothShotPhase.Removed;
            return result;
        }
        if (Phase == MammothShotPhase.Flying)
        {
            if (terrain.Ground)
            {
                Select(MammothShotPhase.Puddle, 15);
                result.Splash = true;
            }
            return result;
        }

        if (Phase == MammothShotPhase.Puddle && input.TouchingPlayer)
        {
            // $87:8886 rounds the midpoint toward the current X on odd displacements.
            int sum = unchecked((ushort) (input.PreviousPlayerX + input.PlayerX));
            result.AdjustedPlayerX = (ushort) ((sum >> 1) + (input.PreviousPlayerX < input.PlayerX ? sum & 1 : 0));
        }
        if (terrain.Side)
        {
            Phase = MammothShotPhase.Removed;
            return result;
        }
        switch (Phase)
        {
            case MammothShotPhase.Puddle:
                if (input.TouchingFire)
                {
                    result.Ignite = true;
                    Select(MammothShotPhase.Igniting, 17);
                }
                break;
            case MammothShotPhase.Igniting:
                if (age == 10)
                {
                    Y256 = (Y256 - (16 << 8)) & 0xFFFFFF;
                    Select(MammothShotPhase.Rising, 2);
                }
                break;
            case MammothShotPhase.Rising:
                result.ContactCheck = true;
                result.FlameContactOffset = (byte) (age switch
                {
                    2 or 3 or 10 or 11 => 4,
                    4 or 5 or 8 or 9 => 8,
                    6 or 7 => 12,
                    _ => 0
                });
                if (age == 14)
                {
                    BurnRemaining = 180;
                    Select(MammothShotPhase.Burning, 0);
                }
                break;
            case MammothShotPhase.Burning:
                if (--BurnRemaining == 0)
                    Phase = MammothShotPhase.Removed;
                else
                    result.ContactCheck = true;
                break;
        }
        return result;
    }

    private void Select(MammothShotPhase phase, byte animation)
    {
        Phase = phase;
        Animation = animation;
        age = 0;
    }
}
