using XSharp.Engine.Parity;

namespace XSharp.Bosses.X2;

/// <summary>$2A:D0D4. The virus has its own health, three rotation
/// channels and two independently submitted wireframes.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class X2SigmaVirusControl
{
    public enum Phase { Approach, Fight, Defeat, Done }
    public readonly record struct Input(int PlayerX, int PlayerY, bool Grounded)
    {
        public bool PlayerReady { get; init; }
        public bool ButtonPressed { get; init; }
        public bool MessageOpen { get; init; }
        public bool PaletteDone { get; init; }
        public Func<byte>? Random { get; init; }
    }

    public struct Output
    {
        public bool Align, Release, StartBeam, Sweep, EndBeam, Projectiles;
        public bool Hold, Resume, Face, Message, Particles, Clear;
        public byte? Music, Sound;
        public int? FloorBurstX;
    }

    public Phase State { get; private set; }
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int X256 { get; private set; } = 3712 << 8;
    public int Y256 { get; private set; } = 3456 << 8;
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Scale { get; private set; }
    public int Segments { get; private set; }
    public int Jaw { get; private set; }
    public int Bias { get; private set; }
    public int Pitch => rotation[0];
    public int Yaw => rotation[1];
    public int Roll => rotation[2];
    public int Heading { get; private set; }
    public int ViewYaw
    {
        get
        {
            int index = Bias >> 1;
            return Yaw + (index <= 8 ? index : index <= 24 ? 16 - index : index - 32);
        }
    }
    public bool Visible { get; private set; }
    public bool Contact { get; private set; }
    public int Health { get; private set; }
    public int Receiver => recovery > 0 ? 5 : 28;
    public int Colors => Health switch { >= 53 => 0, >= 45 => 1, >= 33 => 2, >= 25 => 3, >= 17 => 4, >= 9 => 5, _ => 6 };
    public int? PaletteTick { get; private set; }
    public int BackgroundMosaicSize { get; private set; } = 1;
    private int mosaic;
    private int[] rotation = new int[3], ticks = new int[3], delta = new int[3];
    private bool sway, alternate, fromRight;
    private int dx, dy, recovery, wait, burst;

    public static byte Response(int row, int column)
    {
        if (row != 28) return CrystalSnailContact.Response(row, column);
        return column switch
        {
            2 or 3 or 21 or 29 => 1,
            4 or 12 => 2, 36 => 7, 37 => 127,
            < 0 or >= CrystalSnailContact.ColumnCount => 0,
            _ => CrystalSnailContact.Reflect
        };
    }

    public bool ReceiveAppliedDamage(int amount)
    {
        if (!Contact || amount <= 0) return false;
        recovery = 30;
        mosaic = 8;
        Health = System.Math.Max(0, Health - amount);
        if (Health != 0) return false;
        Contact = false;
        State = Phase.Defeat;
        SetAction(0);
        return true;
    }

    // $2A:DCC7 runs after the receiver, including on the lethal hit.
    // $09CB is the free-running frame counter, not the actor's $09CC.
    public void AdvanceBackground(long frame)
    {
        if (mosaic == 0 || (frame & 3) != 0) return;
        ReadOnlySpan<byte> sizes = [1, 2, 3, 4, 5, 4, 3, 2]; // $06:DB1B, $2106 high nibble + 1
        BackgroundMosaicSize = sizes[--mosaic];
    }

    public void FinishScan()
    {
        if (recovery > 0) recovery--;
    }

    public Output Advance(Input input)
    {
        Output result = default;
        switch (State)
        {
            case Phase.Approach:
                Approach(input, ref result);
                break;
            case Phase.Fight:
                Fight(input, ref result);
                Rotate();
                break;
            case Phase.Defeat:
                Defeat(input, ref result);
                if (Action < 26) Rotate();
                break;
        }
        return result;
    }

    private void SetAction(int action)
    {
        Action = action;
        Step = 0;
    }

    private void Approach(Input input, ref Output result)
    {
        switch (Action)
        {
            case 0 when input.Grounded:
                result.Align = true;
                Action = 2;
                break;
            case 2 when input.PlayerReady:
                Action = 4;
                break;
            case 4:
                result.Music = 0x2E;
                Health = 64;
                Segments = 114;
                Timer = 126;
                Action = 6;
                break;
            case 6 when --Timer == 0:
                Action = 8;
                break;
            case 8:
                Visible = true;
                State = Phase.Fight;
                SetAction(0);
                break;
        }
    }

    private void Fight(Input input, ref Output result)
    {
        switch (Action)
        {
            case 0:
                if (Step == 0)
                {
                    rotation[1] = (Yaw + 3) & 127;
                    if (++Scale == 136) Step = 2;
                }
                else if (Step == 2)
                {
                    rotation[1] += 3;
                    if (Yaw < 128) return;
                    rotation[1] = 0;
                    sway = true;
                    Step = 4;
                    Timer = 126;
                }
                else if (--Timer == 0)
                {
                    result.Release = Contact = true;
                    SetAction(2);
                }
                break;
            case 2:
                SetAction(Health >= 16 ? 4 : (Draw(input) & 3) == 3 ? 8 : 6);
                break;
            case 4:
                Chase(input);
                break;
            case 6:
                Warp(input, ref result);
                break;
            case 8:
                SetAction(alternate ? 10 : 12);
                alternate = !alternate;
                break;
            case 10:
                Pair(input, ref result);
                break;
            case 12:
                Beam(ref result);
                break;
            case 14:
                if (Step == 0)
                {
                    wait = 30;
                    Step = 2;
                    break;
                }
                rotation[1] = (Yaw + 3) & 255;
                MoveTo(input.PlayerX, input.PlayerY);
                // $2A:D65F reads the entire newly pressed word at $0A12.
                // Holding a key and the grace period after damage cost no presses.
                if (input.ButtonPressed && --wait == 0) SetAction(2);
                break;
        }
    }

    private static byte Draw(Input input) => input.Random?.Invoke() ?? 0;

    private void Rotate()
    {
        for (int i = 0; i < 3; i++)
        {
            if (ticks[i] == 0) continue;
            ticks[i]--;
            rotation[i] = (rotation[i] + delta[i]) & 255;
        }
        if (sway) Bias = (Bias + 1) & 63;
    }

    // $2A:DA49 chooses the shorter arc modulo 128 and truncates an
    // odd final degree. A half turn always goes in the positive direction.
    private void Plan(int channel, int target)
    {
        int forward = (target - rotation[channel]) & 127;
        int backward = (-forward) & 127;
        ticks[channel] = System.Math.Min(forward, backward) >> 1;
        delta[channel] = forward <= backward ? 2 : -2;
    }

    private void Center()
    {
        for (int i = 0; i < 3; i++) Plan(i, 0);
    }

    private bool Rotating => (ticks[0] | ticks[1] | ticks[2]) != 0;

    private void MoveTo(int x, int y)
    {
        X256 += (x - X) << 8;
        Y256 += (y - Y) << 8;
    }

    private void Aim(Input input)
    {
        dx = input.PlayerX - X;
        dy = input.PlayerY - Y;
        Heading = X2Cx4Geometry.Heading(dx, dy) & 511;
    }

    private int TravelTime(int speed)
    {
        int distance = (int)System.Math.Sqrt(dx * dx + dy * dy);
        return System.Math.Max(1, (distance << 8) / speed);
    }

    private void Move(int angle, int speed)
    {
        var velocity = X2Cx4Geometry.Velocity(angle, speed);
        X256 += velocity.X.RawValue >> 8;
        Y256 -= velocity.Y.RawValue >> 8;
    }

    // $2A:DC1E writes integer bytes only. A corner returns the Y edge.
    private int KeepInRoom()
    {
        int edge = 0;
        if (X is < 3616 or >= 3808)
        {
            MoveTo(X < 3616 ? 3617 : 3807, Y);
            edge = 1;
        }
        if (Y is < 3360 or >= 3472)
        {
            MoveTo(X, Y < 3360 ? 3361 : 3471);
            edge = 2;
        }
        return edge;
    }

    private void Chase(Input input)
    {
        switch (Step)
        {
            case 0:
                Aim(input);
                // The second LSR leaves bit 1 in carry for ADC #$60.
                Plan(2, 96 - (Heading >> 2) + ((Heading >> 1) & 1));
                ticks[1] = 255;
                delta[1] = 4;
                Plan(0, 0);
                Step = 2;
                break;
            case 2:
                Timer = TravelTime(768);
                Step = 4;
                break;
            case 4:
                Move(Heading, 768);
                if (KeepInRoom() != 0 || --Timer == 0) SetAction(8);
                break;
        }
    }

    private void Warp(Input input, ref Output result)
    {
        switch (Step)
        {
            case 0:
                Contact = false;
                result.Sound = 0x73;
                Step = 2;
                break;
            case 2:
                Segments -= 6;
                if (Segments > 0) break;
                Segments = 1;
                Visible = false;
                Timer = 63;
                Step = 4;
                break;
            case 4 when --Timer == 0:
                if ((Draw(input) & 3) != 0) MoveTo(input.PlayerX, input.PlayerY);
                else
                {
                    ReadOnlySpan<(int X, int Y)> locations =
                    [
                        (3632, 3440), (3648, 3392), (3648, 3472), (3712, 3424),
                        (3712, 3472), (3776, 3392), (3776, 3472), (3792, 3408)
                    ];
                    var target = locations[Draw(input) & 7];
                    MoveTo(target.X, target.Y);
                }
                Visible = true;
                Array.Clear(rotation);
                Center();
                result.Sound = 0x74;
                Step = 6;
                break;
            case 6:
                Segments += 6;
                if (Segments < 114) break;
                Segments = 114;
                Contact = true;
                // $08:E560 retains the carry of each subtraction.
                int x = input.PlayerX - X, y = input.PlayerY - Y;
                SetAction(x is >= -24 and < 23 && y is >= -32 and < 31 ? 14 : 2);
                break;
        }
    }

    private void Pair(Input input, ref Output result)
    {
        switch (Step)
        {
            case 0:
                bool left = input.PlayerX < X;
                Plan(1, left ? -32 : 32);
                Aim(input);
                Plan(2, (left ? 64 : 0) - (Heading >> 2));
                Step = 2;
                break;
            case 2 when ticks[1] == 0 && ticks[2] == 0:
                Step = 4;
                break;
            case 4:
                Jaw = 0;
                Step = 6;
                break;
            case 6 when --Jaw < -8:
                Step = 8;
                break;
            case 8:
                result.Projectiles = true;
                Timer = 31;
                Step = 10;
                break;
            case 10:
                if (Timer > 0 && --Timer != 0) break;
                if (++Jaw < 0) break;
                Timer = 63;
                Step = 12;
                break;
            case 12 when --Timer == 0:
                SetAction(2);
                break;
        }
    }

    private void Beam(ref Output result)
    {
        switch (Step)
        {
            case 0:
                Center();
                Step = 2;
                break;
            case 2 when !Rotating:
                Array.Clear(rotation);
                fromRight = X >= 3712;
                dx = (fromRight ? 3804 : 3620) - X;
                dy = 3424 - Y;
                Timer = TravelTime(640);
                Step = 4;
                break;
            case 4:
                Heading = X2Cx4Geometry.Heading(dx, dy) & 511;
                Step = 6;
                break;
            case 6:
                Move(Heading, 640);
                if (--Timer != 0) break;
                Center();
                Timer = 8;
                Step = 8;
                break;
            case 8 when !Rotating && --Timer == 0:
                Plan(0, 112);
                Timer = 105;
                Step = 10;
                break;
            case 10 when ticks[0] == 0:
                Jaw = 0;
                Step = 12;
                break;
            case 12 when --Jaw < -8:
                wait = burst = 0;
                result.StartBeam = true;
                Step = 14;
                break;
            case 14:
                if (--wait < 0)
                {
                    wait = 8;
                    result.Sound = 0x77;
                }
                X256 += fromRight ? -448 : 448;
                result.Sweep = true;
                // $2A:D5B6 uses a second clock, after the move. The impact
                // leads the column by 16 pixels in either direction.
                if (--burst < 0)
                {
                    burst = 7;
                    result.FloorBurstX = X + (fromRight ? -16 : 16);
                }
                if (--Timer != 0) break;
                result.EndBeam = true;
                Step = 16;
                break;
            case 16 when ++Jaw == 0:
                SetAction(2);
                break;
        }
    }
}
