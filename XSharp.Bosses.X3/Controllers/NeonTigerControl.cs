using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

public enum NeonTigerPhase { Waiting, Preparing, Entering, Falling, Landing, Roaring, Filling, Combat, Defeat, Removed }
public enum NeonTigerAction { Idle, Traverse, ToWall, WallChoice, Dive, Volley, Charge, Recoil }
public enum NeonTigerProjectileKind { Ray, GroundClaw, AirClaw }

/// <summary>One update's external observations. Terrain flags and optional corrected origin
/// describe the proposed move. Damage is the host's resolved hit after weapon and immunity checks.</summary>
public readonly record struct NeonTigerInput(Vector Player, Vector Camera)
{
    public bool Rematch { get; init; }
    public bool RematchSelected { get; init; }
    public bool AlreadyCleared { get; init; }
    public bool PlayerBusy { get; init; }
    public bool IntroBusy { get; init; }
    public bool PlayerGrounded { get; init; }
    public bool PlayerUnavailable { get; init; }
    public bool GuardRequested { get; init; }
    public byte Random { get; init; }
    public bool Floor { get; init; }
    public bool Ceiling { get; init; }
    public bool Wall { get; init; }
    public Vector? CorrectedOrigin { get; init; }
    public bool PoolFull { get; init; }
    public byte Damage { get; init; }
    public byte WeaponId { get; init; }
}

public struct NeonTigerOutput
{
    public bool ConsumedRandom { get; internal set; }
    public bool CheckPlayerContact { get; internal set; }
    public int Sound { get; internal set; }
    public int HitSound { get; internal set; }
    public bool Attempted { get; internal set; }
    public NeonTigerProjectile? Projectile { get; internal set; }
}

/// <summary>X3 event 56, $13:DCA0. One call advances a single native actor update.
/// The host supplies room, terrain and resolved hit observations and owns defeat effects.</summary>
[XSharp.Serialization.Serializable]
public sealed class NeonTigerControl
{
    public NeonTigerPhase Phase { get; private set; }
    public NeonTigerAction Action { get; private set; }
    public int Step { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Right { get; private set; }
    public int Health { get; private set; }
    public int ContactDamage => 3;
    public int Receiver { get; private set; }
    public int Invulnerability { get; private set; }
    public int Timer { get; private set; }
    public int ChargeLevel { get; private set; }
    public int Leg { get; private set; }
    public int LegStep { get; private set; }
    public int Script { get; private set; }
    public int ScriptAge { get; private set; }

    // $3F:BC68, assembly 79. Sample the old flags before $04:B94A advances
    // the selected script. Only logical timing is retained here.
    public bool AttackMarker => Script switch
    {
        13 or 14 => ScriptAge is 14 or 15,
        15 => ScriptAge is >= 6 and < 16,
        16 => ScriptAge is >= 3 and < 15,
        _ => false
    };
    public bool Terminal => ScriptAge >= (Script switch
    {
        2 => 50, 3 => 6, 4 or 5 or 6 or 11 => 4, 7 => 12,
        12 => 10, 13 or 14 => 22, 15 => 36, 16 => 15,
        17 => 14, 19 => 2, _ => 0
    });

    private int savedReceiver;
    private bool onWall;
    private int aim, shotIndex, targetX;

    public NeonTigerControl() { }
    public NeonTigerControl(Vector placement) => Origin = placement;

    public NeonTigerOutput Advance(NeonTigerInput input)
    {
        NeonTigerOutput output = default;
        switch (Phase)
        {
            case NeonTigerPhase.Waiting:
                if (input.Rematch ? !input.RematchSelected : input.AlreadyCleared)
                    Phase = NeonTigerPhase.Removed;
                else if (!input.Rematch || !input.PlayerBusy)
                    Phase = NeonTigerPhase.Preparing;
                return output;
            case NeonTigerPhase.Preparing:
                if (input.IntroBusy || !input.PlayerGrounded)
                    return output;
                Face(input.Player);
                Receiver = savedReceiver = 0x19;
                Origin = (input.Camera.X.Floor() + 208, input.Camera.Y.Floor() - 32);
                Velocity = (0, 3);
                Phase = NeonTigerPhase.Entering;
                return output;
            case NeonTigerPhase.Entering:
                Select(11);
                Phase = NeonTigerPhase.Falling;
                break;
            case NeonTigerPhase.Falling:
                Origin += Velocity;
                if (unchecked((short) (input.Camera.Y.Floor() + 152 - Origin.Y.Floor())) < 0)
                {
                    Origin = input.CorrectedOrigin ?? Origin;
                    if (input.Floor)
                    {
                        Select(12);
                        Phase = NeonTigerPhase.Landing;
                    }
                }
                break;
            case NeonTigerPhase.Landing:
                if (Terminal)
                {
                    Select(2);
                    Phase = NeonTigerPhase.Roaring;
                }
                break;
            case NeonTigerPhase.Roaring:
                if (Terminal)
                {
                    Timer = 2;
                    Phase = NeonTigerPhase.Filling;
                }
                break;
            case NeonTigerPhase.Filling:
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health == 32)
                        Phase = NeonTigerPhase.Combat;
                    else
                    {
                        Health++;
                        output.Sound = 0x15;
                    }
                }
                break;
            case NeonTigerPhase.Combat:
                Fight(input, ref output);
                break;
            default:
                return output;
        }
        AdvanceScript();
        return output;
    }

    private void Select(int script)
    {
        Script = script;
        ScriptAge = 0;
    }

    private void AdvanceScript()
    {
        int period = Script switch
        {
            2 => 305, 3 => 12, 4 or 5 or 6 or 8 or 10 or 11 => 8,
            7 => 18, 9 or 19 => 4, 12 => 265, 13 or 14 => 26,
            15 => 291, 16 => 270, 17 => 269, _ => 255
        };
        if (++ScriptAge == period)
            ScriptAge = Script is 16 or 17 ? period - 255 : 0;
    }

    private void Face(Vector player) =>
        Right = unchecked((short) (player.X.Floor() - Origin.X.Floor())) >= 0;

    private void Move(NeonTigerInput input, bool gravity = false, bool resolve = true)
    {
        if (gravity)
            Velocity = (Velocity.X, Velocity.Y + FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        if (resolve)
            Origin = input.CorrectedOrigin ?? Origin;
    }

    private void Fight(NeonTigerInput input, ref NeonTigerOutput output)
    {
        if (Invulnerability != 0 && --Invulnerability == 0)
            Receiver = savedReceiver;

        switch (Action)
        {
            case NeonTigerAction.Idle:
                Idle(input, ref output);
                break;
            case NeonTigerAction.Traverse:
            case NeonTigerAction.ToWall:
                Traverse(input, ref output);
                break;
            case NeonTigerAction.WallChoice:
                if (--Timer == 0)
                {
                    output.ConsumedRandom = true;
                    Action = (input.Random & 3) switch
                    {
                        0 => NeonTigerAction.Traverse,
                        2 => NeonTigerAction.Dive,
                        _ => NeonTigerAction.Volley
                    };
                    Leg = 1;
                    Step = 0;
                    if (Action == NeonTigerAction.Traverse)
                        StartLeg();
                }
                break;
            case NeonTigerAction.Dive:
                Dive(input, ref output);
                break;
            case NeonTigerAction.Volley:
                Volley(input, ref output);
                break;
            case NeonTigerAction.Charge:
                Charge(input, ref output);
                break;
            case NeonTigerAction.Recoil:
                Recoil(input);
                break;
        }

        // $13:DE4D runs the weapon check after the action and before the script tick.
        if (input.Damage == 0)
        {
            output.CheckPlayerContact = !input.PlayerUnavailable;
            return;
        }
        Health = System.Math.Max(0, Health - input.Damage);
        if (Health == 0)
        {
            Phase = NeonTigerPhase.Defeat;
            Action = NeonTigerAction.Idle;
            Step = 0;
            Select(18);
            return;
        }
        if (input.WeaponId is 0x0A or 0x13)
        {
            Timer = 30;
            Action = NeonTigerAction.Recoil;
            Step = 0;
            Select(18);
        }
        output.HitSound = 0x21;
        Invulnerability = 60;
        Receiver = 1;
    }

    private void Idle(NeonTigerInput input, ref NeonTigerOutput output)
    {
        if (Step == 0)
        {
            Step = 2;
            Timer = 60;
            Select(0);
            return;
        }
        if (Step == 2)
            Face(input.Player);
        if (--Timer != 0)
        {
            if (Step == 2 && input.GuardRequested)
            {
                Step = 4;
                Timer = 60;
                Receiver = savedReceiver = 0x0D;
                Select(17);
            }
            return;
        }
        Step = 0;
        if (input.PlayerUnavailable)
            return;

        // $06:ECCF / ECD3. Exactly ten HP uses the normal table.
        output.ConsumedRandom = true;
        onWall = false;
        Leg = 0;
        Receiver = savedReceiver = 0x19;
        Action = (input.Random & 3) switch
        {
            0 => NeonTigerAction.Traverse,
            1 => NeonTigerAction.Volley,
            _ when Health < 10 => NeonTigerAction.Charge,
            2 => NeonTigerAction.ToWall,
            _ => NeonTigerAction.Volley
        };
    }

    // $13:E284. Even legs test the wall, odd legs test vertical contact.
    private void StartLeg()
    {
        Step = 2;
        LegStep = 2;
        // $06:ECAB gives signed 8.8 velocities in native upward-positive Y.
        int speed = (Leg & 1) == 0 ? 4 : 2;
        int dy = Leg switch { 0 => -2, 1 => -4, 2 => 2, _ => 4 };
        Velocity = (Right ? speed : -speed, dy);
        if (Leg != 2)
            Select(Leg == 0 ? 3 : 9);
    }

    private void Traverse(NeonTigerInput input, ref NeonTigerOutput output)
    {
        if (Step == 0)
        {
            Leg = 0;
            StartLeg();
            return;
        }
        if (Step == 4)
        {
            if (!Terminal)
                return;
            if (Action == NeonTigerAction.ToWall)
            {
                Action = NeonTigerAction.WallChoice;
                onWall = true;
                Timer = 30;
                Step = 0;
            }
            else if (++Leg < 4)
                StartLeg();
            else
            {
                Leg = LegStep = 0;
                ReturnToIdle();
            }
            return;
        }

        switch (LegStep)
        {
            case 2 when Terminal:
                LegStep = 4;
                Select(Leg < 2 ? 5 : 6);
                break;
            case 4:
                Move(input);
                if ((Leg & 1) == 0)
                {
                    if (!input.Wall)
                        return;
                    Select(7);
                    LegStep = 6;
                }
                else if (input.Floor || input.Ceiling)
                {
                    if (Leg == 3)
                        output.Sound = 0x70;
                    Select(Leg == 1 ? 10 : 12);
                    Step = 4;
                }
                break;
            case 6 when Terminal:
                Right = !Right;
                Select(8);
                Step = 4;
                break;
        }
    }

    private void Dive(NeonTigerInput input, ref NeonTigerOutput output)
    {
        switch (Step)
        {
            case 0:
                int dx = input.Player.X.Floor() - Origin.X.Floor();
                Velocity = (FixedSingle.FromSubpixels(unchecked((short) (dx << 3))), 2);
                Select(11);
                Step = 2;
                break;
            case 2:
                Move(input, gravity: true);
                if (input.Floor)
                {
                    Emit(input, ref output, NeonTigerProjectileKind.GroundClaw);
                    Select(15);
                    Step = 4;
                }
                break;
            case 4 when Terminal:
                ReturnToIdle();
                break;
        }
    }

    private void ReturnToIdle()
    {
        Action = NeonTigerAction.Idle;
        Step = 0;
        Select(0);
    }

    private void Volley(NeonTigerInput input, ref NeonTigerOutput output)
    {
        switch (Step)
        {
            case 0:
                aim = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
                    unchecked((ushort) input.Player.X.Floor()), unchecked((ushort) input.Player.Y.Floor()), Octant);
                shotIndex = 4;
                Select(onWall ? 14 : 13);
                Step = 2;
                break;
            case 2 when AttackMarker:
                int offset = shotIndex switch { 4 => 1, 3 => -1, 2 => 0, 1 => 3, _ => -3 };
                Emit(input, ref output, NeonTigerProjectileKind.Ray, (aim + offset) & 31);
                Step = 4;
                break;
            case 4 when Terminal:
                if (--shotIndex >= 0)
                    Step = 2;
                else
                {
                    Action = onWall ? NeonTigerAction.WallChoice : NeonTigerAction.Idle;
                    Timer = onWall ? 30 : 60;
                    Step = 0;
                    if (onWall)
                        Select(8);
                }
                break;
        }
    }

    private static byte Octant(int index)
    {
        // Reachable entries of the X3 $06:B42C octant map.
        int angle = index & 7;
        if ((index & 8) != 0)
            angle = 8 - angle;
        if ((index & 16) != 0)
            angle = 16 - angle;
        return (byte) (((index & 32) != 0 ? -angle : angle) & 31);
    }

    private void Emit(NeonTigerInput input, ref NeonTigerOutput output, NeonTigerProjectileKind kind, int angle = 0)
    {
        output.Attempted = true;
        output.Sound = kind == NeonTigerProjectileKind.Ray ? 0x72 : 0x73;
        if (input.PoolFull)
            return;

        Vector position = (Origin.X.Floor(), Origin.Y.Floor());
        if (kind == NeonTigerProjectileKind.Ray)
            position += ((Right ? 1 : -1) * (onWall ? 36 : 48), onWall ? -8 : 8);
        output.Projectile = new NeonTigerProjectile(kind, position, angle);
    }

    private bool Near(Vector player) =>
        unchecked((ushort) (player.X.Floor() - Origin.X.Floor() + 48)) < 96 &&
        unchecked((ushort) (player.Y.Floor() - Origin.Y.Floor() + 24)) < 48;

    private void Charge(NeonTigerInput input, ref NeonTigerOutput output)
    {
        switch (Step)
        {
            case 0:
                Face(input.Player);
                ChargeLevel = 0;
                Timer = 10;
                Step = 2;
                Receiver = savedReceiver = 1;
                Select(19);
                break;
            case 2 when --Timer == 0:
                if (++ChargeLevel != 4)
                {
                    Timer = 10;
                    break;
                }
                Face(input.Player);
                Velocity = (Right ? 4 : -4, Velocity.Y);
                targetX = input.Player.X.Floor() & 255;
                Step = 4;
                Select(3);
                break;
            case 4 when Terminal:
                Step = 6;
                Select(4);
                break;
            case 6:
                if (Near(input.Player))
                {
                    Emit(input, ref output, NeonTigerProjectileKind.GroundClaw);
                    Step = 8;
                    Select(15);
                    break;
                }
                Origin += (Velocity.X, 0);
                Origin = input.CorrectedOrigin ?? Origin;
                int x = Origin.X.Floor() & 255;
                if (input.Wall || (Right ? x >= targetX : x < targetX))
                {
                    Step = 12;
                    Select(3);
                }
                break;
            case 8 when AttackMarker:
                Step = 10;
                break;
            case 10 when Terminal:
                Step = 12;
                Select(3);
                break;
            case 12 when Terminal:
                Step = 14;
                Velocity = (0, -8);
                Select(5);
                break;
            case 14:
                Move(input, gravity: true, resolve: false);
                if (Near(input.Player))
                {
                    Emit(input, ref output, NeonTigerProjectileKind.AirClaw);
                    Step = 16;
                    Select(16);
                }
                else if (Velocity.Y > 0)
                {
                    Step = 20;
                    Select(11);
                }
                break;
            case 16:
                Move(input, gravity: true, resolve: false);
                if (AttackMarker)
                    Step = 18;
                break;
            case 18:
                Move(input, gravity: true, resolve: false);
                if (Terminal)
                    Step = 20;
                break;
            case 20:
                Move(input, gravity: true);
                if (input.Floor)
                {
                    Step = 22;
                    output.Sound = 0x70;
                    Select(12);
                }
                break;
            case 22 when Terminal:
                Step = 24;
                Timer = 10;
                Select(0);
                break;
            case 24 when --Timer == 0:
                if (--ChargeLevel != 0)
                    Timer = 10;
                else
                {
                    ReturnToIdle();
                    Receiver = savedReceiver = 0x19;
                }
                break;
        }
    }

    private void Recoil(NeonTigerInput input)
    {
        if (Step == 0)
        {
            Invulnerability = 240;
            if (ChargeLevel != 0)
                Timer = 10;
            Velocity = (Right ? -1 : 1, -2);
            Step = 4;
            return;
        }
        if (ChargeLevel > 0 && --Timer == 0)
        {
            Timer = 10;
            ChargeLevel--;
        }
        Move(input, gravity: true);
        if (input.Wall)
            Velocity = (0, Velocity.Y);
        if (input.Floor)
        {
            Invulnerability = 90;
            Action = NeonTigerAction.ToWall;
            Step = 0;
        }
    }
}

/// <summary>Hostile projectile 25, $08:AAB6. Call once per child update, including
/// its separate initialization and retirement updates. The host owns the parent reference.</summary>
[XSharp.Serialization.Serializable]
public sealed class NeonTigerProjectile
{
    private bool initialized, hadContact;
    public NeonTigerProjectileKind Kind { get; private set; }
    public int Angle { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Contact { get; private set; }
    public bool Retiring { get; private set; }
    public bool Removed { get; private set; }
    public int ContactDamage => Kind == NeonTigerProjectileKind.Ray ? 2 : 8;

    public NeonTigerProjectile() { }
    internal NeonTigerProjectile(NeonTigerProjectileKind kind, Vector origin, int angle)
    {
        Kind = kind;
        Origin = origin;
        Angle = angle;
    }

    public void Advance(Vector camera, NeonTigerControl owner)
    {
        Contact = false;
        if (Removed)
            return;
        if (Retiring)
        {
            Removed = true;
            return;
        }
        if (!initialized)
        {
            initialized = true;
            if (Kind == NeonTigerProjectileKind.Ray)
                Velocity = (Component(Angle), -Component(Angle + 8));
            return;
        }
        if (Kind != NeonTigerProjectileKind.Ray)
        {
            Origin = ((Origin.X.Floor() & ~255) | (owner.Origin.X.Floor() & 255),
                (Origin.Y.Floor() & ~255) | (owner.Origin.Y.Floor() & 255));
            Contact = owner.AttackMarker;
            Retiring = hadContact && !Contact;
            hadContact |= Contact;
            return;
        }
        if (owner.Phase == NeonTigerPhase.Defeat)
        {
            Retiring = true;
            return;
        }
        Origin += Velocity;
        Contact = unchecked((ushort) (Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort) (Origin.Y.Floor() - camera.Y.Floor() + 32)) < 288;
        Retiring = !Contact;
    }

    private static FixedSingle Component(int angle)
    {
        // $08:AAE4 doubles each $06:E18E component. Fold the symmetric quadrants.
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int step = angle & 15;
        int magnitude = quarter[step <= 8 ? step : 16 - step];
        return FixedSingle.FromSubpixels((angle & 16) == 0 ? 2 * magnitude : -2 * magnitude);
    }
}
