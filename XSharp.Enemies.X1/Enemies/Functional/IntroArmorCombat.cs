using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// Actor $32, immediately after $83:D6C6. Position and speeds retain
// the incoming slot fractions. Upward velocity is positive.
[XSharp.Serialization.Serializable]
internal sealed class IntroArmorCombat(RoadAttackerArrival arrival)
{
    internal Vector Position = arrival.Position;
    internal int Phase = 4, Step, Horizontal, Upward = arrival.Upward;
    internal int Image = arrival.Image, ImageTime = arrival.ImageTime;
    internal bool Right;
    internal bool Landed => (contact & 4) != 0;
    private byte contact = 4, airborne, dustCount;
    internal bool Recoiling => recoil != 0;
    internal int Recoil => recoil;
    private int timer, recoil, combo;
    [XSharp.Serialization.NamedSnapshotOnly] private bool reverseJump;
    private readonly NativeSpriteAnimation animation = new();
    internal int Fist { get; private set; } = -1;
    internal int Sound { get; private set; }
    private int Sign => Right ? 1 : -1;

    internal void Hit(int damage, bool fromLeft)
    {
        dustCount = 0; // $83:CBC1, shared with the next dash.
        recoil = System.Math.Clamp(damage, 0, 7) * (fromLeft ? 256 : -256);
    }

    // $83:CDB3 charges the four-puff budget only after allocation.
    private void TryDust(Func<Vector, bool> emit)
    {
        if (dustCount < 4 && emit?.Invoke(Position) == true)
            dustCount++;
    }

    private void Enter(int next)
    {
        Phase = next;
        Step = 0;
    }

    internal void Pose(int image, int duration)
    {
        Image = image;
        ImageTime = duration;
    }

    // $83:D6E7 and $86:CFFE..D015. Do not draw the second random number
    // when the first choice has already selected an attack.
    private static int Range(int dx) => dx < 32 ? 0 : dx < 160 ? 1 : 2;
    private static bool ChooseWalk(Func<int> random) => (random() & 7) is 2 or 7;
    private static int Attack(int phase, int health) => health < 4 ? 0x18 : phase;

    internal static int Decide(int dx, int health, Func<int> random)
    {
        if (dx < 32)
            return (random() & 7) is 0 or 3 or 4 ? 10 : Attack(8, health);
        if (dx < 160)
            return ChooseWalk(random) ? 6 : 14;
        if ((random() & 1) != 0)
            return Attack(0x26, health);
        return ChooseWalk(random) ? 14 : 6;
    }

    internal void Advance(int playerX, int health, bool captureReady, Func<int> random,
        Func<X1TerrainSample, byte> terrain, Action<Vector, bool> shoot, Func<Vector, bool> emitDust = null)
    {
        Fist = -1;
        Sound = 0;
        int dx = System.Math.Abs(Position.X.Floor() - playerX);
        // $83:D755 / $83:EEC3 are explicit exits of individual actions.
        // Testing the resulting phase also catches early returns such as
        // the retreat shot, yet misses a decision that selected a jump.
        bool checkCapture = false;
        switch (Phase)
        {
            case 4:
                // $83:D0DC skips facing and selector setup when the
                // previous walk crossed the outer distance boundary.
                if (Step == 0)
                {
                    Right = playerX >= Position.X.Floor();
                    Pose(0, 8);
                }
                Enter(Decide(dx, health, random));
                reverseJump = Phase == 10;
                checkCapture = true;
                break;
            case 6:
                if (!Landed)
                {
                    Fall();
                    break;
                }
                Right = playerX >= Position.X.Floor();
                Horizontal = Sign * 376;
                if (Step == 0)
                    StartShared(1);
                Step = 1;
                Move(Horizontal, 0, terrain);
                if (Range(dx) != Range(System.Math.Abs(Position.X.Floor() - playerX)))
                    Phase = 4; // $83:D18B retains the walk substep.
                if (System.Math.Abs(Position.X.Floor() - playerX) < 32)
                    Enter(Attack(8, health));
                else
                {
                    Walk();
                    checkCapture = true;
                }
                break;
            case 8:
                if (Step == 0)
                {
                    Step = 2;
                    timer = 15 + (random() & 15);
                    Pose(0, 8);
                }
                if (Step == 2 && --timer == 0)
                {
                    Step = 4;
                    StartShared(2);
                }
                else if (Step == 4)
                {
                    if (Ended)
                        Enter(4);
                    else
                    {
                        AdvanceShared(punch: true);
                        checkCapture = true;
                    }
                }
                break;
            case 10:
                if (Step == 0)
                {
                    // The near decision sets bit 7 at $83:D10F. Only
                    // jump entry consumes it, even after a full punch.
                    if (reverseJump)
                        Horizontal = -Horizontal;
                    reverseJump = false;
                    Step = 1;
                    Upward = 1363;
                    airborne = 2;
                    Sound = 0x38;
                    Pose(12, 8);
                }
                if (Upward < 0 || (contact & 8) != 0)
                    Enter(20);
                else
                    AirStep(terrain);
                break;
            case 12:
            case 14:
            case 16:
            case 0x26:
                checkCapture = Dash(dx, health, random, terrain, emitDust);
                break;
            case 18:
                if (Step == 0)
                {
                    Step = 1;
                    StartShared(7);
                }
                if (Ended)
                    Enter(4);
                else
                    AdvanceShared();
                break;
            case 20:
                if (Landed)
                    Enter(22);
                else
                {
                    Pose(12, 8);
                    AirStep(terrain);
                }
                break;
            case 22:
                if (Step == 0)
                {
                    Step = 1;
                    Sound = 0x39;
                    StartShared(4);
                }
                if (Ended)
                    Enter(4);
                else
                    AdvanceShared();
                break;
            case 0x18:
                Retreat(random, terrain, shoot);
                break;
            case 0x1A:
                if (Step == 0)
                {
                    Step = 2;
                    Horizontal = playerX + 32 >= Position.X.Floor() ? 376 : -376;
                    Pose(0, 8);
                    timer = 120;
                }
                else if (Step == 2 && --timer == 0)
                {
                    Step = 4;
                    Right = Horizontal > 0;
                    StartShared(1);
                }
                else if (Step == 4)
                {
                    int distance = playerX + 32 - Position.X.Floor();
                    if (distance is >= -8 and < 8)
                    {
                        Step = 6;
                        Right = false;
                        Pose(0, 8);
                    }
                    else
                    {
                        Walk();
                        Move(Horizontal, 0, terrain);
                    }
                }
                else if (Step == 6 && --ImageTime == 0)
                {
                    // $83:D4C8, $AF:C768. Hold the final pose for dialogue.
                    if (Image == 32)
                        Step = 8;
                    Pose(Image switch { 0 => 9, 9 => 33, _ => 32 }, 6);
                }
                break;
        }
        if (checkCapture && captureReady)
            Enter(0x1A);

        // $83:CBB2..CC45 applies a second displacement without changing
        // the actor's own stored velocity, including the zero-X final tick.
        // $83:CC02 checks contact after the action but before recoil.
        if (Recoiling && Landed)
            TryDust(emitDust);
        ApplyRecoil(terrain);
    }

    internal void ApplyRecoil(Func<X1TerrainSample, byte> terrain)
    {
        if (recoil != 0)
        {
            recoil -= System.Math.Sign(recoil) * 64;
            Move(recoil, 64, terrain);
        }
    }

    // The bytecode at $AF:C637/57/73/A4/B2/BD also exists in assembly
    // $4F. Reuse its precached animation metadata for the shared sequences.
    private bool Ended => (animation.Flags & 128) != 0;
    private void StartShared(int selector)
    {
        var data = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Set(data.Table, selector, data.Read);
        Pose(animation.Frame, animation.Remaining);
    }

    private void AdvanceShared(bool punch = false)
    {
        if (punch && (animation.Flags & 64) != 0)
            Fist = (animation.Flags & 48) >> 4;
        var data = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Advance(data.Table & 0xFF0000, data.Read);
        Pose(animation.Frame, animation.Remaining);
    }

    // The fortress escort uses the same walk and terrain response.
    // Its carrying pose advances separately from the armor's feet.
    internal void BeginCarryWalk() => StartShared(1);

    internal void CarryStep(Func<X1TerrainSample, byte> terrain, bool walking)
    {
        Move(Horizontal, 0, terrain);
        if (walking) Walk();
    }

    private void Walk()
    {
        AdvanceShared();
        if ((animation.Flags & 3) != 0)
            Sound = 0x38 | (animation.Flags & 3);
    }

    private void Fall()
    {
        Upward = 0;
        Enter(20);
    }

    private bool Dash(int dx, int health, Func<int> random, Func<X1TerrainSample, byte> terrain,
        Func<Vector, bool> emitDust)
    {
        if (Phase == 0x26 && Step == 0)
        {
            Step = 2;
            timer = 60;
            Pose(16, 2);
            return false;
        }
        // $83:D301 sets selector $16. $D310 advances it on every
        // nonzero countdown tick. $AF:C79F loops all seven entries.
        if (Step == 2 && --timer > 0)
        {
            ReadOnlySpan<byte> windup = [16, 0, 13, 14, 15, 14, 13];
            int elapsed = 60 - timer;
            Pose(windup[elapsed / 2 % windup.Length], 2 - elapsed % 2);
            return false;
        }
        if (Step == 0 || Step == 2)
        {
            Step = Phase == 0x26 ? 4 : 1;
            if (Phase != 16)
            {
                Horizontal = Sign * 1024;
                timer = 64;
                dustCount = 0; // $83:D249 and $83:D328
                Sound = 0x3B;
            }
            if (Phase == 0x26)
            {
                // $83:D33A advances selector $15 once before any movement.
                combo = 1;
                Pose(23, 1);
                return false;
            }
            StartShared(Phase is 12 or 14 ? 6 : 8);
        }
        // $83:D25B and $83:D33F precede the timer and movement checks.
        // The dash punch at $83:D2C0 has no emission of its own.
        if (Phase != 16)
            TryDust(emitDust);
        if (--timer == 0)
            Enter(18);
        else if (!Landed)
            Fall();
        else if ((contact & 3) != 0)
            Enter(Phase is 12 or 14 ? 10 : 18);
        else if (Phase is 12 or 14 && dx < 32)
            Enter(Attack((random() & 7) == 5 ? 16 : 8, health));
        else
        {
            Move(Horizontal, 0, terrain);
            if (Phase != 0x26)
                AdvanceShared(punch: Phase == 16);
            else
            {
                // $AF:C779 repeats three identical punches. The terminal
                // flags $90, like $00, leave bit 6 clear on withdrawal.
                int pose = combo / 2;
                if (pose < 3)
                    Fist = pose;
                combo = (combo + 1) % 8;
                pose = combo / 2;
                Pose(pose == 3 ? 24 : 23 + pose, 2 - combo % 2);
            }
            return true;
        }
        return false;
    }

    private void Retreat(Func<int> random, Func<X1TerrainSample, byte> terrain, Action<Vector, bool> shoot)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Horizontal = (random() & 7) == 0 ? 0 : -Sign * 376;
                Upward = 1363;
                contact = 0;
                airborne = 2;
                Pose(12, 8);
                break;
            case 2:
                if (Landed)
                {
                    Step = 4;
                    Pose(42, 2);
                    timer = 8;
                }
                // $83:D410 integrates once more on the contact transition.
                AirStep(terrain);
                break;
            case 4:
                if (timer == 0)
                {
                    shoot(Position.RoundToFloor() + (Sign * 22, -30), Right);
                    Enter(4);
                }
                else
                {
                    timer--;
                    if (--ImageTime == 0)
                        Pose(timer == 4 ? 44 : 43, 2);
                }
                break;
        }
    }

    private void AirStep(Func<X1TerrainSample, byte> terrain)
    {
        Upward -= 64;
        Move(Horizontal, -Upward, terrain);
    }

    private void Move(int dx, int dy, Func<X1TerrainSample, byte> terrain)
    {
        var delta = new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy));
        var result = X1EnemyTerrain.Resolve(Position + delta, (ushort)Position.X.Floor(), (ushort)Position.Y.Floor(),
            (short)-dy, 64, airborne, Right, new(0, 1, 15, 32, 10), terrain);
        Position = result.Origin;
        contact = result.Contact;
        airborne = result.Airborne;
    }
}

// $81:B3DD, $86:C072 and the velocity table shared with Flammingle.
[XSharp.Serialization.Serializable]
internal sealed class IntroStunMotion(Vector position)
{
    internal Vector Position = position;
    internal int Horizontal, Upward;
    internal bool Attached;

    internal void Aim(Vector player, bool right, int roll)
    {
        int angle = NativeAim32.SelectX1((ushort)Position.X.Floor(), (ushort)Position.Y.Floor(),
            (ushort)player.X.Floor(), (ushort)player.Y.Floor());
        byte direction = X1FlammingleData.Aim(angle + (right ? 32 : 0));
        int scale = (roll & 3) == 0 ? 2 : 1;
        Horizontal = X1FlammingleData.Horizontal(direction) * scale;
        Upward = X1FlammingleData.Upward(direction) * scale;
    }

    internal void Advance(Vector player)
    {
        if (Attached)
            Position += player.RoundToFloor() - Position.RoundToFloor();
        else
            Position += new Vector(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    }

    // $84:9B03 checks the previous display byte before $84:9C0E tests
    // the newly integrated integer centers, including both edges.
    internal bool Touches(Vector center, int halfWidth, int halfHeight, bool previouslyVisible) =>
        previouslyVisible &&
        System.Math.Abs(Position.X.Floor() - center.X.Floor()) <= halfWidth + 8 &&
        System.Math.Abs(Position.Y.Floor() - center.Y.Floor()) <= halfHeight + 8;
}

// X1 player mode $2E. The shot sticks immediately. The player launches
// on the following update and slides until the capture flag is set.
[XSharp.Serialization.Serializable]
internal sealed class IntroCaptureMotion(Vector origin, bool left)
{
    internal Vector Position = origin;
    // $81:B47E samples X before his final terrain correction.
    internal Vector AttachmentPoint = origin;
    private int age, upward = 512;
    private byte airborne = 2;
    private bool grounded;
    internal bool Ready => age >= 31 && grounded;
    internal bool Started => age != 0;
    // $81:8E90 selector $44 holds image $33 for four updates. The first
    // $34 entry sets bit 0 on the change of pose only.
    internal bool ReleasePulse => age == 5;
    // $81:8E90 initializes the speed from $86:BA3B on the first update
    // after impact. The held pose stops integration but keeps both values.
    internal Vector ControllerVelocity => new(FixedSingle.FromSubpixels(left ? -138 : 138), FixedSingle.FromSubpixels(-upward));

    internal void Grip(IntroArmorCombat armor)
    {
        // $83:D760 uses integer offsets from $86:D016, preserving X's
        // subpixels. The attached projectile has sampled the position already.
        if (armor.Phase != 0x1A || armor.Step is not (6 or 8) || armor.Image is not (33 or 32))
            return;
        var offset = armor.Image == 33 ? new Vector(-45, 9) : new Vector(-41, 3);
        Position += armor.Position.RoundToFloor() + offset - Position.RoundToFloor();
    }

    internal void Advance(Func<X1TerrainSample, byte> terrain)
    {
        AttachmentPoint = Position;
        if (Ready)
            return;
        age++;
        if (age == 1 || Ready)
            return;
        upward = grounded ? -64 : upward - 64;
        var moved = Position + ControllerVelocity;
        AttachmentPoint = moved;
        var result = X1EnemyTerrain.Resolve(moved, (ushort)Position.X.Floor(), (ushort)Position.Y.Floor(),
            (short)upward, 64, airborne, false, new(0, -1, 7, 17, 8), terrain);
        Position = result.Origin;
        airborne = result.Airborne;
        grounded = (result.Contact & 4) != 0;
    }
}
