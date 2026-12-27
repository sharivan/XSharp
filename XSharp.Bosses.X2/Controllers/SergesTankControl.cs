namespace XSharp.Bosses.X2;

public enum SergesTankPhase { Waiting, Approaching, Filling, Cannons, Exposed, Defeat, Dialogue, Falling, Landed, Exit, Victory }
public enum SergesTankAction { Choose, Hit, Up, Down, Fire, Interrupted }

/// <summary>Shared state of $61 and $63. The support pass reads the preceding
/// values, then the hull and four guns run before the pilot publishes a row.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesTankControl
{
    public const int CameraStop = 2688;
    public SergesTankPhase Phase { get; private set; }
    public SergesTankAction Action { get; private set; }
    public int HullX256 { get; private set; } = 3040 * 256;
    public int HullX => HullX256 >> 8;
    public int HullY { get; private set; } = 352;
    public int PilotX => HullX - 8;
    public int PilotY256 { get; private set; } = 343 * 256;
    public int PilotY => PilotY256 >> 8;
    public int VelocityY { get; private set; }
    public int Signal { get; private set; }
    public int Remaining { get; private set; } = 4;
    public int Destroyed { get; private set; }
    public int RequestedRow { get; private set; } = -1;
    public int Health { get; private set; }
    public int Flash { get; private set; }
    public int Cooldown { get; private set; }
    public int CabinCommand { get; private set; }
    public int Sequence { get; private set; } = 5;
    public int AnimationAge { get; private set; }
    public int Delay { get; private set; }
    public bool TreadsMoving => Phase == SergesTankPhase.Approaching || moveTimer > 0;
    public bool PilotLanded => Phase >= SergesTankPhase.Landed;

    private int approach = 240, observed = 4, moveTimer;
    private int interruptTimer;
    private bool loss, started, savedStep;
    private SergesTankAction savedAction;

    // $03:D173 and $02:CD2A overwrite integer words. The hull integrates
    // its own low X byte. The pilot only reads that hull's integer X.
    internal void SetHullFraction(int x) => HullX256 = (HullX256 & ~255) | (x & 255);
    internal void SetPilotFraction(int y) => PilotY256 = (PilotY256 & ~255) | (y & 255);

    // $03:D240, D263, D2FC. Each observed loss initiates a distinct 64-visit
    // move. A zero count takes precedence over any still-unobserved losses.
    public void AdvanceHull(int cameraLeft)
    {
        if (PilotLanded)
        {
            HullY = 360;
            return;
        }
        if (Phase == SergesTankPhase.Waiting)
        {
            if (cameraLeft == CameraStop) Phase = SergesTankPhase.Approaching;
        }
        else if (Phase == SergesTankPhase.Approaching)
        {
            HullX256 -= 128;
            if (--approach == 0) Signal = 1;
        }
        else if (moveTimer > 0)
        {
            HullX256 -= 128;
            moveTimer--;
        }
        else if (Remaining != observed && Signal < 3)
        {
            if (Remaining == 0)
            {
                Signal = 3;
                CabinCommand = 4;
            }
            else
            {
                observed--;
                moveTimer = 64;
            }
        }
    }

    // $03:D42B. The last gun publishes its loss before the delayed decrement.
    public void BreakGun(int row)
    {
        if ((uint)row >= 4 || (Destroyed & (1 << row)) != 0)
            throw new ArgumentOutOfRangeException(nameof(row));
        loss = true;
        Destroyed |= 1 << row;
        if (Remaining > 1) Remaining--;
    }

    public void FinishSweep()
    {
        if (Remaining != 1 || Destroyed != 15)
            throw new InvalidOperationException("The last gun has not begun its sweep.");
        Remaining = 0;
    }

    public bool ConsumeRequest(int row)
    {
        if (row != RequestedRow || (uint)row >= 4) return false;
        RequestedRow = -1;
        return true;
    }

    private void Select(int script)
    {
        Sequence = script;
        AnimationAge = 0;
    }

    private void Choose(SergesTankAction action)
    {
        Action = action;
        started = false;
    }

    private void Interrupt(SergesTankAction action)
    {
        savedAction = Action;
        savedStep = started;
        Choose(action);
    }

    private void Resume()
    {
        Action = savedAction;
        started = savedStep;
    }

    // $02:CD81..CF1E. Return true on a single splitter request. Gun requests
    // remain in the shared latch until the matching gun attempts allocation.
    public bool AdvancePilot(int playerY)
    {
        switch (Phase)
        {
            case SergesTankPhase.Waiting:
            case SergesTankPhase.Approaching:
                if (Signal == 1)
                {
                    Phase = SergesTankPhase.Filling;
                    Delay = 60;
                    Select(6);
                }
                AnimationAge++;
                return false;
            case SergesTankPhase.Filling:
                if (--Delay == 0)
                {
                    Delay = 2;
                    if (Health < 32)
                    {
                        Health++;
                        return false;
                    }
                    Signal = 2;
                    Phase = SergesTankPhase.Cannons;
                }
                AnimationAge++;
                return false;
            case SergesTankPhase.Cannons:
                if (loss && Action != SergesTankAction.Interrupted)
                {
                    loss = false;
                    Interrupt(SergesTankAction.Interrupted);
                }
                break;
            case SergesTankPhase.Exposed:
                break;
            default:
                return false;
        }

        if (Cooldown > 0) Cooldown--;
        bool exposed = Phase == SergesTankPhase.Exposed;
        switch (Action)
        {
            case SergesTankAction.Choose:
                if (!exposed && Signal == 3)
                {
                    Phase = SergesTankPhase.Exposed;
                    CabinCommand = 6;
                    break;
                }
                // The pilot tracks X in the first phase and evades him in the second.
                bool up = (PilotY >= playerY) != exposed;
                bool blocked = PilotY == (up ? 313 : 403);
                if (blocked && !exposed) Choose(SergesTankAction.Fire);
                else Choose(up != blocked ? SergesTankAction.Up : SergesTankAction.Down);
                break;
            case SergesTankAction.Up:
            case SergesTankAction.Down:
                if (!started)
                {
                    started = true;
                    Select(5);
                    VelocityY = Action == SergesTankAction.Up ? -512 : 512;
                    Delay = 15;
                    if (VelocityY > 0) break; // $02:CE6E returns before the first down step.
                }
                PilotY256 += VelocityY;
                if (--Delay == 0) Choose(Cooldown == 0 ? SergesTankAction.Fire : SergesTankAction.Choose);
                AnimationAge++;
                break;
            case SergesTankAction.Fire:
                bool fire = !started && exposed;
                if (!started)
                {
                    if (!exposed)
                    {
                        RequestedRow = (PilotY - 313) / 30;
                        if ((Destroyed & (1 << RequestedRow)) != 0)
                        {
                            Choose(SergesTankAction.Choose);
                            break;
                        }
                    }
                    Cooldown = exposed ? 90 : 120;
                    Delay = 60;
                    started = true;
                    Select(exposed ? 9 : 7);
                    CabinCommand = exposed ? 8 : 2;
                }
                if (--Delay == 0)
                {
                    Choose(SergesTankAction.Choose);
                    CabinCommand = exposed ? 4 : 0;
                }
                AnimationAge++;
                return fire;
            case SergesTankAction.Interrupted:
                if (!started)
                {
                    started = true;
                    interruptTimer = 60;
                    Select(6);
                }
                if (--interruptTimer == 0) Resume();
                AnimationAge++;
                break;
            case SergesTankAction.Hit:
                if (!started)
                {
                    started = true;
                    Select(8);
                    CabinCommand = 6;
                }
                // $02:CFCA tests the marker before ticking the animation.
                if (AnimationAge >= 9)
                {
                    Resume();
                    CabinCommand = 4;
                }
                AnimationAge++;
                break;
        }
        return false;
    }

    // $02:CF35. The caller resolves the weapon scan after the action.
    public void FinishPilotVisit(int health)
    {
        if (Phase != SergesTankPhase.Exposed) return;
        if (health < Health)
        {
            Health = health;
            if (Health <= 0)
            {
                Phase = SergesTankPhase.Defeat;
                Delay = 60;
                return;
            }
            Flash = 60;
            if (Action != SergesTankAction.Hit) Interrupt(SergesTankAction.Hit);
        }
        if (Flash > 0) Flash--;
    }

    // $06:DBFD gives a foot offset of -2 + 32 and horizontal radius 19.
    // $08:CDE2..CE4B probes center, left and right with four pixels of
    // lookahead. $08:D51F..D535 rejects a shallow spike sample, then removes
    // its two-pixel inset before $08:D242 adjusts the integer byte alone.
    public static int? LandingY(int x, int y256, Func<int, int, int> materialAt)
    {
        const int lookahead = 4;
        int foot = (y256 >> 8) + 30 + lookahead;
        int depth = foot & 15;
        foreach (int offset in (ReadOnlySpan<int>)[0, -19, 19])
        {
            int material = materialAt(x + offset, foot) & 0x3F;
            if (material < 0x33 && material != 0x13) continue;
            int inset = material >= 0x3E ? 2 : 0;
            if (inset != 0 && depth < lookahead + inset) continue;
            return y256 + ((lookahead + inset - 1 - depth) << 8);
        }
        return null;
    }

    // $02:D045..D11E. Dialogue duration is external to the actor clock.
    public void AdvanceDefeat(bool dialogueOpen, Func<int, int, int> materialAt)
    {
        switch (Phase)
        {
            case SergesTankPhase.Defeat:
                if (--Delay < 0) Phase = SergesTankPhase.Dialogue;
                break;
            case SergesTankPhase.Dialogue:
                if (!dialogueOpen)
                {
                    Phase = SergesTankPhase.Falling;
                    VelocityY = 0;
                }
                break;
            case SergesTankPhase.Falling:
                if (VelocityY == 0)
                {
                    CabinCommand = 10;
                    Select(8);
                }
                VelocityY += 32;
                PilotY256 += VelocityY;
                if (LandingY(PilotX, PilotY256, materialAt) is int corrected)
                {
                    PilotY256 = corrected;
                    Phase = SergesTankPhase.Landed;
                    Delay = 40;
                }
                AnimationAge++;
                break;
            case SergesTankPhase.Landed:
                if (--Delay == 0) Phase = SergesTankPhase.Exit;
                AnimationAge++;
                break;
            case SergesTankPhase.Exit:
                Phase = SergesTankPhase.Victory;
                break;
        }
    }
}
