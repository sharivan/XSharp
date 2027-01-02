using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum PressPhase { Filling, Waiting, Warning, Descending, Down, Flooding, Rising, Defeated }
public enum TetherPhase { Hidden, Opening, Extending, Retracting, Closing }
public enum NozzlePhase { Idle, Outward, Inward, BetweenShots, Cooling, Breaking, Broken }

public readonly record struct PressStep(bool Start = false, bool Impact = false, bool Launch = false,
    bool Extend = false, bool Release = false, bool Break = false, bool Drop = false, bool Flood = false);

/// <summary>Doppler I, X3 $13:C5FD. Positions are relative to the chamber's top left.</summary>
[XSharp.Serialization.Serializable]
public sealed class PressDisposerControl
{
    public const int Event = 0x5A;
    public PressPhase Phase { get; private set; }
    public TetherPhase Tether { get; private set; }
    public NozzlePhase Nozzle { get; private set; }
    public int Timer { get; private set; } = 30;
    public int Fill { get; private set; }
    public int Offset { get; private set; }
    public int NozzleHealth { get; private set; } = 32;
    public int NozzleX { get; private set; } = 162;
    public int NozzleY { get; private set; } = 57;
    public int DispenserX => dispenser >> 8;
    public Vector Tip { get; private set; } = new(221, 43);
    public Vector TipVelocity { get; private set; }
    public int TipAge { get; private set; }
    public int NozzleTimer { get; private set; }
    public bool Holding { get; private set; }
    private int request, shots, dispenser = 136 << 8, speed = 128, dropTimer, dropCount, travelTimer;
    private bool nozzleDestroyed;
    public bool Flooded { get; private set; }
    public bool ConveyorActive => Phase is not (PressPhase.Filling or PressPhase.Defeated) && !Flooded;

    public static int Damage(int column)
    {
        // $06:E4A5 receiver $1B.
        ReadOnlySpan<byte> damage = [1,1,16,2,8,4,1,1,1,1,1,2,0,1,2,1,1,1,1,1,5,0,1,5,1,2,3,1,2,2,128,3,2,1,2,1,1,0];
        return (uint)column < damage.Length ? damage[column] : 0;
    }

    public void DamageNozzle(int amount)
    {
        if (amount <= 0 || NozzleHealth == 0) return;
        NozzleHealth = System.Math.Max(0, NozzleHealth - amount);
        if (NozzleHealth != 0) return;
        Nozzle = NozzlePhase.Breaking;
        NozzleTimer = 32;
    }

    public void Defeat()
    {
        Phase = PressPhase.Defeated;
        Holding = false;
        Tether = TetherPhase.Hidden;
    }

    public PressStep Advance(Vector player, bool touch = false, bool blocked = false,
        bool canHold = true, int? cargoX = null, bool flooded = false)
    {
        if (Phase == PressPhase.Defeated) return default;
        if (Phase == PressPhase.Filling)
        {
            if (--Timer != 0) return default;
            Timer = 2;
            if (Fill < 32) { Fill++; return default; }
            Phase = PressPhase.Waiting;
            return new(Start: true);
        }

        bool impact = false, launch = false, extend = false, release = false, broken = false, drop = false;
        int previous = Offset;
        // $13:C86F..C97A. The first idle pass inherits the final two-tick HP delay.
        switch (Phase)
        {
            case PressPhase.Waiting:
                // $13:CEC4..CF4C. The core must wait for a child to
                // acknowledge a recall before it starts the warning.
                if (!Flooded && request == 3)
                {
                    nozzleDestroyed = true;
                    request = 6;
                }
                else if (!Flooded && request is not (5 or 6) &&
                    (nozzleDestroyed || (player.X >= 208 ? player.Y >= 128 : cargoX >= 192)))
                {
                    request = nozzleDestroyed ? 4 : request switch { 1 => 6, 2 => 5, _ => 4 };
                    if (request == 4) { Phase = PressPhase.Warning; Timer = 48; }
                }
                // $13:C87D reads the request even on an update with no warning.
                if (request == 0)
                {
                    Timer = (Timer - 1) & 255;
                    if (Timer == 0) { request = Flooded ? 1 : 2; Timer = 60; }
                }
                break;
            case PressPhase.Warning:
                if (--Timer == 0) { Phase = PressPhase.Descending; Offset = 0; Timer = 20; }
                else Offset ^= 2;
                break;
            case PressPhase.Descending:
                if (--Timer == 0)
                {
                    Offset = 80;
                    impact = true;
                    Phase = nozzleDestroyed ? PressPhase.Flooding : PressPhase.Down;
                    Timer = 120;
                }
                else Offset += 4;
                break;
            case PressPhase.Flooding:
                if (flooded)
                {
                    Flooded = true;
                    Phase = PressPhase.Down;
                    Timer = 50;
                }
                break;
            case PressPhase.Down:
                if (--Timer == 0) { Phase = PressPhase.Rising; Timer = 80; }
                break;
            case PressPhase.Rising:
                if (--Timer == 0)
                {
                    Offset = 0;
                    Phase = PressPhase.Waiting;
                    Timer = 60;
                    if (request != 3) request = 1;
                }
                else Offset--;
                break;
        }
        NozzleY += Offset - previous;
        // $13:C97B, independent four-shot nozzle.
        switch (Nozzle)
        {
            case NozzlePhase.Idle:
                if (request == 2) { shots = 4; StartShot(); }
                break;
            case NozzlePhase.Outward:
                NozzleX += 2;
                NozzleY -= 2;
                if (--NozzleTimer == 0) { Nozzle = NozzlePhase.Inward; NozzleTimer = 4; }
                break;
            case NozzlePhase.Inward:
                NozzleX -= 2;
                NozzleY += 2;
                if (--NozzleTimer == 0) { launch = true; Nozzle = NozzlePhase.BetweenShots; }
                break;
            case NozzlePhase.BetweenShots:
                if (request == 5) { Nozzle = NozzlePhase.Idle; request = 0; }
                else if (--shots > 0) StartShot();
                else { Nozzle = NozzlePhase.Cooling; NozzleTimer = 60; }
                break;
            case NozzlePhase.Cooling:
                if (--NozzleTimer == 0) { Nozzle = NozzlePhase.Idle; request = 1; }
                break;
            case NozzlePhase.Breaking:
                if (--NozzleTimer == 0) { Nozzle = NozzlePhase.Broken; request = 3; broken = true; }
                break;
        }

        // $13:CAF6. The return run reverses both components until x >= $D8.
        TipAge++;
        switch (Tether)
        {
            case TetherPhase.Hidden:
                if (request == 1) { Tether = TetherPhase.Opening; TipAge = 0; }
                else if (request == 6) request = 0;
                break;
            case TetherPhase.Opening:
                if (request == 6) { Tether = TetherPhase.Hidden; request = 0; }
                else if (TipAge == 9)
                {
                    Tether = TetherPhase.Extending;
                    TipVelocity = Aim(Tip, player);
                    extend = true;
                }
                break;
            case TetherPhase.Extending:
                Tip += TipVelocity;
                if (blocked || touch || Tip.X < 16 || Tip.Y >= 192 || Tip.Y < 0)
                {
                    Holding = touch && canHold && !blocked;
                    TipVelocity = -TipVelocity;
                    Tether = TetherPhase.Retracting;
                }
                break;
            case TetherPhase.Retracting:
                Tip += TipVelocity;
                if (Holding && (!canHold || player.X >= 200 || Tip.X >= 216))
                {
                    Holding = false;
                    release = true;
                }
                if (Tip.X >= 216)
                {
                    Tip = new(216, 43);
                    TipVelocity = Vector.NULL_VECTOR;
                    Tether = TetherPhase.Closing;
                    TipAge = 0;
                }
                break;
            case TetherPhase.Closing:
                if (request == 6 || TipAge >= 60) { Tether = TetherPhase.Hidden; request = 0; }
                break;
        }

        // $13:CC77 and $13:CE70, the overhead dispenser moves separately from the press.
        // $13:CFAD tests occupancy bit 0 before distance. A second
        // delivery would overwrite $CD92 and lose the load under the press.
        if (dropTimer == 0)
        {
            if (DispenserX < 40 && speed < 0 || DispenserX >= 128 && speed > 0)
            {
                dispenser = ((DispenserX < 40 ? 40 : 128) << 8) | (dispenser & 255);
                speed = -speed;
                if (!cargoX.HasValue)
                {
                    dropTimer = 30;
                    dropCount = 0;
                }
            }
            if (dropTimer == 0)
            {
                if (--travelTimer == 0) { dropTimer = 30; dropCount = 0; }
                else dispenser += speed;
            }
        }
        else if (--dropTimer != 0) dispenser ^= 256;
        else if (dropCount++ == 0 && !cargoX.HasValue)
        {
            // $13:CD51 blocks allocation only between break and flood
            // completion. Travel and shake continue throughout.
            drop = !nozzleDestroyed || Flooded;
            dropTimer = 30;
        }
        else travelTimer = 120;
        return new(false, impact, launch, extend, release, broken, drop, impact && nozzleDestroyed);
    }

    private void StartShot()
    {
        Nozzle = NozzlePhase.Outward;
        NozzleTimer = 4;
    }

    // $08:D264 forces the nozzle to shoot left, even if X is behind it.
    public static FixedSingle ShotSpeed(int originX, int playerX) =>
        FixedSingle.FromSubpixels(-System.Math.Abs(originX - playerX) * 8);

    public static Vector Aim(Vector source, Vector target)
    {
        int angle = System.Math.Max(17, (int)NativeAim32.SelectX1((ushort)source.X.Floor(), (ushort)source.Y.Floor(),
            (ushort)target.X.Floor(), (ushort)target.Y.Floor()));
        return new(Component(angle), -Component(angle + 8));
    }

    internal static FixedSingle Component(int angle)
    {
        ReadOnlySpan<int> quarter = [0,124,228,307,361,409,457,496,512];
        int step = angle & 15;
        return FixedSingle.FromSubpixels(((angle & 16) == 0 ? 2 : -2) * quarter[step <= 8 ? step : 16 - step]);
    }
}
