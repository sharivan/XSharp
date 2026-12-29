using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $04:9592..97C5. The fixed partner runs before the player,
/// the carrier in the regular actor pass afterwards. Both riders see
/// the carrier's preceding position. All velocities use subpixels.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3IntroControl
{
    internal enum Phase
    {
        Arriving = -1, Start = 0, WaitPlanes = 2, LaunchPlanes = 4, ChangeBank = 6,
        WaitCarrier = 8, LaunchCarrier = 10, Approach = 12, Jump = 14, Board = 16,
        Hold = 18, Shoot = 20, Fall = 22, Wait = 24, Partner = 26, Clear = 28,
        Reload = 30, Return = 32, Done
    }

    private readonly int top, endX, endY;
    private int horizontal, vertical, timer, animation;
    private int carrierX, carrierY, carrierVx, carrierVy;
    private ushort savedSeed;
    private bool ready, falling;
    internal Phase State { get; private set; } = Phase.Arriving;
    internal int CameraX { get; private set; }
    internal int CameraY { get; private set; }
    internal int SpawnX { get; private set; }
    internal int Frame { get; private set; }
    internal int Pose { get; private set; } = 60;
    internal bool Visible { get; private set; }
    internal bool LaunchPlanes { get; private set; }
    internal bool LaunchShot { get; private set; }
    internal X3IntroAircraft[] Planes { get; } = [new(0), new(1), new(2), new(3)];
    internal bool CarrierVisible { get; private set; }
    internal Vector CarrierSpeed => Point(carrierVx, -carrierVy);
    internal bool CarrierReceiving { get; private set; }
    internal bool CarrierPresent { get; private set; }
    internal bool CarrierBreak { get; private set; }
    internal Vector Carrier => Point(carrierX, carrierY);
    internal Vector Speed => Point(horizontal, -vertical);
    internal X3IntroPartner Partner { get; } = new();
    internal Vector ShotOrigin { get; private set; }

    internal X3IntroControl(Vector start, Vector end, int spawn)
    {
        CameraX = start.X.Floor();
        CameraY = top = start.Y.Floor();
        endX = end.X.Floor();
        endY = end.Y.Floor();
        SpawnX = spawn;
    }

    internal static Vector Point(int x, int y) => (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    private void Pan()
    {
        CameraX = System.Math.Min(endX, CameraX + 2);
        SpawnX = System.Math.Max(SpawnX, CameraX + 8);
    }

    internal void AdvanceReady()
    {
        if (ready) Pan();
        ready = true;
    }

    internal PlayerControlFrame Advance(Vector player, bool landed, bool messageOpen, RNG random,
        Func<int, int, int?> floor)
    {
        LaunchPlanes = LaunchShot = CarrierBreak = false;
        Frame = (Frame + 1) & 255;
        Partner.Advance(CameraX, CameraY, endX, carrierX >> 8, carrierY >> 8, messageOpen, floor);
        var before = State;
        var next = player;
        bool attached = false;
        switch (State)
        {
            case Phase.Arriving:
                State = Phase.Start;
                break;
            case Phase.Start:
                savedSeed = random.Value;
                random.UpdateSeed(RNG.INITIAL_SEED);
                next = (CameraX + 32, CameraY + 192);
                horizontal = 0x280;
                vertical = 0x800;
                timer = 60;
                Pose = 25;
                State = Phase.WaitPlanes;
                break;
            case Phase.WaitPlanes:
                if (--timer == 0) State = Phase.LaunchPlanes;
                break;
            case Phase.LaunchPlanes:
                LaunchPlanes = true;
                State = Phase.ChangeBank;
                break;
            case Phase.ChangeBank:
                if (CameraX >= endX - 0x3A0)
                {
                    timer = 60;
                    State = Phase.WaitCarrier;
                }
                break;
            case Phase.WaitCarrier:
                if (--timer == 0) State = Phase.LaunchCarrier;
                break;
            case Phase.LaunchCarrier:
                State = Phase.Approach;
                break;
            case Phase.Approach:
                if ((carrierX >> 8) >= endX - 0x1C0)
                {
                    next = (CameraX + 32, player.Y);
                    Visible = true;
                    State = Phase.Jump;
                }
                break;
            case Phase.Jump:
                vertical -= 0x40;
                next += Speed;
                if (vertical < 0 && next.Y.Floor() >= top + 0x70)
                {
                    Pose = 39;
                    animation = 6;
                    State = Phase.Board;
                }
                break;
            case Phase.Board:
                if (Pose == 41)
                {
                    timer = 60;
                    State = Phase.Hold;
                }
                else if (--animation == 0)
                {
                    Pose++;
                    animation = 6;
                }
                attached = true;
                break;
            case Phase.Hold:
                if (--timer == 0) State = Phase.Shoot;
                attached = true;
                break;
            case Phase.Shoot:
                if ((Frame & 7) == 0)
                {
                    LaunchShot = true;
                    ShotOrigin = (player.X.Floor() + 20, player.Y.Floor() - 2);
                    Pose = 46;
                }
                if (CameraX == endX - 0xE0)
                    Partner.Request();
                else if (CameraX >= endX)
                {
                    horizontal = vertical = 0;
                    Pose = 35;
                    animation = 2;
                    State = Phase.Fall;
                }
                attached = true;
                break;
            case Phase.Fall:
                if (!landed)
                {
                    // $04:971C clamps the velocity *after* displacement.
                    vertical -= 0x40;
                    next += Speed;
                    vertical = System.Math.Max(vertical, -0x580);
                    if (Pose == 35 && --animation == 0)
                    {
                        Pose = 36;
                        animation = 15;
                    }
                    else if (Pose == 36 && --animation == 0)
                        Pose = 27;
                    break;
                }
                next = (player.X, player.Y.Floor());
                State = Phase.Wait;
                Pose = 0;
                timer = 60;
                break;
            case Phase.Wait:
                if (--timer == 0) State = Phase.Partner;
                break;
            case Phase.Partner:
                if (!Partner.Active)
                {
                    timer = 20;
                    State = Phase.Clear;
                }
                break;
            case Phase.Clear:
                if (--timer == 0)
                {
                    timer = 220;
                    State = Phase.Reload;
                }
                break;
            case Phase.Reload:
                if (--timer == 0) State = Phase.Return;
                break;
            case Phase.Return:
                random.UpdateSeed(savedSeed);
                State = Phase.Done;
                break;
            default:
                throw new InvalidOperationException("The opening scene has returned control.");
        }

        if (attached)
        {
            // The actor copies only the integer bytes. The player's
            // subpixels survive both the landing and the second drop.
            next += ((carrierX >> 8) - 32 - player.X.Floor(), (carrierY >> 8) - 16 - player.Y.Floor());
        }
        foreach (var plane in Planes) plane.Advance(LaunchPlanes, CameraX, CameraY);
        AdvanceCarrier(before == Phase.LaunchCarrier, floor);
        if (before != Phase.Start) Pan();
        if (next.X.Floor() < CameraX + 8) next += (CameraX + 8 - next.X.Floor(), 0);
        if (CameraX == endX) CameraY = System.Math.Clamp(next.Y.Floor() - 128, top, endY);
        var pose = State == Phase.Jump ? PlayerState.JUMP : State == Phase.Fall ? PlayerState.FALL : PlayerState.STAND;
        return new(Speed, next - player, pose, AnimationStart: -1);
    }

    private void AdvanceCarrier(bool launch, Func<int, int, int?> floor)
    {
        CarrierReceiving = CarrierPresent && !falling;
        if (launch)
        {
            CarrierPresent = true;
            carrierX = (CameraX - 128) << 8;
            carrierY = ((CameraY + 128) << 8) | Planes[3].VerticalFraction;
            carrierVx = 0x300;
            return;
        }
        if (!CarrierPresent) return;
        if (!falling)
        {
            if ((carrierX >> 8) > CameraX + 128)
            {
                carrierX = (CameraX + 128) << 8;
                carrierVx = 0x200;
            }
            carrierX += carrierVx;
            CarrierVisible = X3IntroAircraft.InView(carrierX >> 8, carrierY >> 8, CameraX, CameraY);
            if (CameraX >= endX)
            {
                carrierVx = 0;
                falling = true;
            }
            return;
        }
        carrierVy = System.Math.Max(carrierVy, -0x580) - 0x40;
        carrierY -= carrierVy;
        if (floor(carrierX >> 8, (carrierY >> 8) + 44) is not int ground) return;
        carrierY = ((ground - 42) << 8) | (carrierY & 255);
        CarrierBreak = true;
        CarrierPresent = false;
    }
}
