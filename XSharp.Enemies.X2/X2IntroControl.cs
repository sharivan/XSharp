using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 $08:A89D. The player and the two bikes have independent
/// selectors. Only the opening player action owns the camera requests.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X2IntroControl
{
    internal enum Phase { Arriving = -1, Start = 0, Approach = 2, Ride = 4, Jump = 6, Falling = 8, Wait = 10, Brake = 12, Done }

    private int minimum, requested = 0x500;
    private int step = 4, follow = 4;
    private int horizontal, vertical;
    private ushort savedSeed;
    private bool initialized;
    internal Phase State { get; private set; } = Phase.Arriving;
    internal int CameraX { get; private set; }
    internal int CameraY { get; private set; }
    internal int SpawnX { get; private set; }
    internal int Pose { get; private set; } = 60;
    internal int AnimationTicks { get; private set; } = 255;
    internal int Timer { get; private set; }
    internal int FlybyTimer { get; private set; }
    internal bool RequestBikes { get; private set; }
    internal bool RequestFlyby { get; private set; }
    internal bool RequestLanding { get; private set; }
    internal Vector? Exhaust { get; private set; }

    internal X2IntroControl(Vector camera, int spawnX)
    {
        CameraX = minimum = camera.X.Floor();
        CameraY = camera.Y.Floor();
        SpawnX = spawnX;
    }

    internal void AdvanceReady()
    {
        // $DE1A initializes the camera on its first visit. $E166 advances
        // its lower limit for the next follow, including the hidden ticks.
        if (!initialized)
        {
            initialized = true;
            minimum = System.Math.Min(requested, CameraX + step);
            return;
        }
        SpawnX = Scroll(SpawnX);
    }

    private int Scroll(int playerX)
    {
        int movement = System.Math.Clamp(playerX - CameraX - 128, -follow, follow);
        CameraX = System.Math.Max(minimum, CameraX + movement);
        if (CameraX == minimum)
            playerX = System.Math.Max(playerX, CameraX + 8);
        minimum = System.Math.Min(requested, CameraX + step);
        return playerX;
    }

    internal void CameraLock() => step = 2;

    private void Bob()
    {
        if (--Timer != 0) return;
        Timer = 2;
        vertical = -vertical;
    }

    private void Animate(bool riding)
    {
        if (--AnimationTicks != 0) return;
        AnimationTicks = riding ? 8 : 4;
        Pose = riding ? Pose == 104 ? 106 : 105 : System.Math.Min(25, Pose + 1);
    }

    internal PlayerControlFrame Advance(Vector player, bool landed, byte logic, RNG random)
    {
        RequestBikes = RequestFlyby = RequestLanding = false;
        Exhaust = null;
        int x = player.X.Floor();
        var next = player;
        // $A9F0 changes the timer even when the subsequent slot search fails.
        if (State != Phase.Arriving && x < 0xF00 && --FlybyTimer == 0)
        {
            FlybyTimer = (random.NextValue() & 15) + 1;
            RequestFlyby = true;
        }
        switch (State)
        {
            case Phase.Arriving:
                State = Phase.Start;
                break;
            case Phase.Start:
                State = Phase.Approach;
                FlybyTimer = 1;
                Timer = 2;
                RequestBikes = true;
                next = (CameraX - 32, CameraY + 147);
                horizontal = 0x600;
                vertical = -0x100;
                savedSeed = random.Value;
                random.UpdateSeed(RNG.INITIAL_SEED);
                Pose = 104;
                AnimationTicks = 8;
                break;
            case Phase.Approach:
                Bob();
                next += Speed;
                if (next.X.Floor() > CameraX + 160)
                {
                    State = Phase.Ride;
                    step = 1;
                    follow = 7;
                }
                if ((logic & 3) == 0) Exhaust = next + (-32, 7);
                break;
            case Phase.Ride:
                if (x > 0xD40)
                {
                    requested = CameraX + 0x200;
                    State = Phase.Brake;
                    horizontal = 0x500;
                    step = 6;
                    follow = 8;
                    break;
                }
                if ((logic & 3) == 0) Exhaust = player + (-32, 7);
                Bob();
                next += Speed;
                break;
            case Phase.Brake:
                if (x > 0xEA0)
                {
                    requested = 0xF60;
                    State = Phase.Jump;
                    horizontal = 0x600;
                    vertical = -0x553;
                    step = follow = 8;
                    Pose = 23;
                    AnimationTicks = 4;
                    break;
                }
                Animate(true);
                if ((logic & 3) == 0) Exhaust = player + (-32, 7);
                Bob();
                next += Speed;
                break;
            case Phase.Jump:
                if (vertical > 0)
                {
                    State = Phase.Falling;
                    // $A97D calls the countdown ($C65F), even after LDA #$4D.
                    Animate(false);
                }
                Animate(false);
                vertical += 0x40;
                next += Speed;
                break;
            case Phase.Falling:
                if (!landed)
                {
                    vertical += 0x40;
                    next += Speed;
                    Animate(false);
                    break;
                }
                State = Phase.Wait;
                Timer = 120;
                step = 2;
                Pose = 0;
                AnimationTicks = 80;
                RequestLanding = true;
                break;
            case Phase.Wait:
                if (--Timer == 0)
                {
                    random.UpdateSeed(savedSeed);
                    State = Phase.Done;
                }
                break;
            default:
                throw new InvalidOperationException("The X2 ride has already released control.");
        }

        int projected = next.X.Floor();
        next += (Scroll(projected) - projected, 0);
        var pose = State == Phase.Jump ? PlayerState.JUMP : State == Phase.Falling ? PlayerState.FALL : PlayerState.STAND;
        return new(Speed, next - player, pose, AnimationStart: -1);
    }

    private Vector Speed => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(vertical));
}
