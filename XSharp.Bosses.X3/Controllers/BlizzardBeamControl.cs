using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 US projectile 20, variant 2. One call advances one allocated projectile turn.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardBeamControl
{
    public const int Group = 0x62;
    public enum State { Inactive, Starting, Charging, Expanding, Sustained, Retracting }

    public State Mode { get; private set; }
    public bool Alive => Mode != State.Inactive;
    public bool Right { get; private set; }
    public Vector Origin { get; private set; }
    public bool Visible { get; private set; }
    public int Frame { get; private set; }
    public int Remaining { get; private set; }
    public int LeadingX { get; private set; }
    public int TrailingX => Origin.X.Floor();
    public int Sound { get; private set; }
    public bool RequestWindow { get; private set; }
    public bool RequestFreeze { get; private set; }
    public bool WindowActive => WindowLeft >= 0;
    public int WindowLeft { get; private set; } = -1;
    public int WindowRight { get; private set; } = -1;
    public int WindowTop => (Origin.Y.Floor() - 24) & 255;
    public const int WindowHeight = 48;
    public bool TipVisible { get; private set; }
    public Vector TipOrigin => new(LeadingX + Sign * 6, Origin.Y.Floor());

    // $06:EE73 is the projectile receiver. The beam's player test is a separate interval.
    public Box Hitbox => new(-10, -26, 20, 52);
    public int ContactDamage => 2;
    private int Sign => Right ? 1 : -1;
    private int minX, maxX, pose;

    /// <summary>Use the body's allocated Shot. Its origin already includes the 26-pixel offset.</summary>
    public void Initialize(Vector origin, bool right, bool rematch = false)
    {
        Origin = origin;
        LeadingX = origin.X.Floor();
        Right = right;
        minX = rematch ? 0x0D00 : 0x1700;
        maxX = minX + 512;
        Mode = State.Starting;
        Visible = TipVisible = RequestWindow = RequestFreeze = false;
        WindowLeft = WindowRight = -1;
        Frame = Remaining = Sound = pose = 0;
    }

    /// <summary>
    /// The body owns the hold duration. Set holding while its command is 2 and interrupted
    /// for forced teardown. The host supplies eligibility, including the shared freeze latch.
    /// Player coordinates are integer world positions. Window bounds are inclusive screen X.
    /// </summary>
    public void Advance(int cameraLeft, int cameraTop, bool holding, bool interrupted,
        int playerX, int playerY, bool canFreeze = true)
    {
        Sound = 0;
        RequestWindow = RequestFreeze = TipVisible = false;
        WindowLeft = WindowRight = -1;
        if (!Alive || interrupted)
        {
            Retire();
            return;
        }

        switch (Mode)
        {
            case State.Starting:
                // $08:9D47 initializes the window, requests 1C/02 and selects 0C without ticking.
                RequestWindow = true;
                Mode = State.Charging;
                Remaining = 6;
                return;

            case State.Charging:
                // $08:9E9A reads the old marker before the common animation tick.
                if (pose == 5)
                {
                    Mode = State.Expanding;
                    Sound = 0x72;
                    Remaining = 255;
                }
                break;

            case State.Expanding:
            case State.Sustained:
                // $08:9EC3 and 9F03 switch to retraction without moving the tail this turn.
                if (!holding)
                    Mode = State.Retracting;
                else if (Mode == State.Expanding)
                {
                    LeadingX += Sign * 4;
                    if (OutsideRoom(LeadingX))
                        Mode = State.Sustained;
                }
                break;

            case State.Retracting:
                Origin += (Sign * 4, 0);
                if (OutsideRoom(TrailingX))
                {
                    Retire();
                    return;
                }
                break;
        }

        if (Mode != State.Charging)
        {
            int left = Right ? TrailingX : LeadingX;
            int right = Right ? LeadingX : TrailingX;
            // $08:9F91..A02E disables a span whose left edge reaches screen X=255.
            if (left <= right && right >= cameraLeft && left < cameraLeft + 255)
            {
                WindowLeft = System.Math.Max(0, left - cameraLeft);
                WindowRight = System.Math.Min(255, right - cameraLeft);
            }

            // $08:A02F and $02:DAB8 trim four pixels at the emitter. The trailing
            // bound follows the tail even when it moves offscreen. Y is half-open.
            if (Right) left += 4;
            else right -= 4;
            RequestFreeze = canFreeze && playerX >= left && playerX < right &&
                (uint)(playerY - Origin.Y.Floor() + 26) < 52;
        }

        Visible = OnScreen(TrailingX, cameraLeft, cameraTop);
        TipVisible = Mode == State.Expanding && OnScreen(TipOrigin.X.Floor(), cameraLeft, cameraTop);
        Animate();
    }

    private bool OutsideRoom(int x) => x < minX || x >= maxX;

    // $02:D636 uses a wider admission rectangle than the displayed window.
    private bool OnScreen(int x, int cameraLeft, int cameraTop) =>
        unchecked((ushort)(x - cameraLeft + 32)) < 320 &&
        unchecked((ushort)(Origin.Y.Floor() - cameraTop + 32)) < 288;

    private void Animate()
    {
        // Group 62, $3F:B62C and B63B. Selectors 0C and 0D share their final pose.
        if (--Remaining > 0) return;
        if (pose < 5) pose++;
        Frame = pose < 5 ? 28 + pose : 32;
        Remaining = pose < 5 ? 4 : 255;
    }

    private void Retire()
    {
        Mode = State.Inactive;
        Visible = TipVisible = false;
        WindowLeft = WindowRight = -1;
    }
}

/// <summary>Small effect 1C/04 at $01:D077. Its lifetime is independent of the beam.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardBeamFreezeControl
{
    public bool Alive { get; private set; }
    public bool Release { get; private set; }
    public int Timer { get; private set; }
    public int Presses { get; private set; }
    public int Sound { get; private set; }
    public int Frame => 13; // Group 62 selector 04 starts on its end marker.
    public Vector Origin { get; private set; }
    private int startup;

    public void Initialize(Vector playerOrigin)
    {
        Alive = true;
        Release = false;
        Timer = Presses = Sound = 0;
        startup = 2;
        Origin = playerOrigin.RoundToFloor();
    }

    /// <summary>Supply the player's continued hold and any newly pressed button on this update.</summary>
    public void Advance(Vector playerOrigin, bool holding, bool playerAlive, bool pressed)
    {
        Release = false;
        Sound = 0;
        if (!Alive) return;
        if (!holding || !playerAlive)
        {
            Finish();
            return;
        }

        Origin = playerOrigin.RoundToFloor();
        // First turn requests the hold. The next sees selector 04's marker and arms the window.
        if (startup > 0)
        {
            if (--startup == 0) Timer = 30;
            return;
        }

        // $01:D114 counts at most one new-button event per turn, including the last.
        if (pressed) Presses++;
        if (--Timer != 0) return;
        if (Presses >= 8)
            Finish();
        else
        {
            Timer = 30;
            Presses = 0;
        }
    }

    private void Finish()
    {
        Alive = false;
        Release = true;
        Sound = 0x2C;
    }
}
