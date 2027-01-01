using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public enum SlimerPhase
{
    SealApproach, Waiting, Camera, SealRoom, Center, Charge, Recover, Pursue, Bolt,
    Drop, Rise, Flatten, Stretch, Rebound, Dying, Removed
}

public readonly record struct SlimerInput(int PlayerX, bool CameraReady, bool Outage, bool LowHealth,
    bool Captured, byte Clock);
public readonly record struct SlimerStep(int Map = -1, int Pose = -1, int Sound = -1,
    bool Lightning = false, bool Flash = false, bool Spark = false);

/// <summary>X1 $84:AE3D. Velocities use 1/256 pixel per update and positive Y is upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class ThunderSlimerControl
{
    public SlimerPhase Phase { get; private set; }
    public int Timer { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int DX { get; private set; }
    public int Up { get; private set; }
    public byte Contact { get; private set; }
    public int DamageRow { get; private set; } = 10;
    public int HurtTicks { get; private set; }
    public bool Active => Phase >= SlimerPhase.Center && Phase < SlimerPhase.Dying;
    public bool Flash { get; private set; }
    public bool Exploding => Phase == SlimerPhase.Dying;

    // $84:B82B increments the vertical offset above the pivot and
    // decrements it below. Each expired interval adds one extra row.
    // $84:B87F then erases one interleaved set of lines per update.
    public int ShellInterval => !Exploding ? 1 : deathStep switch
    {
        1 => 16 - Timer,
        2 => Timer == 1 ? 0 : 15,
        3 => 0,
        _ => 1
    };

    public int ShellSourceLine(int line)
    {
        int interval = ShellInterval;
        if (interval == 0 || (Exploding && deathStep == 2 && (line & 7) >= Timer - 1))
            return -1;
        if (interval == 1) return line;
        int pivot = (Y >> 8) - 768;
        // The held page wraps at 256 rows. A wrapped sample in the
        // invisible margin is distinct from an erased contraction band.
        int source = line <= pivot ? pivot + 1 + (pivot - line) / interval : pivot - (line - pivot - 1) / interval;
        return source & 255;
    }
    public Vector Origin => new(FixedSingle.FromRawValue(X << 8), FixedSingle.FromRawValue(Y << 8));
    public Vector Velocity => new(FixedSingle.FromRawValue(DX << 8), FixedSingle.FromRawValue(-Up << 8));
    private int map, remaining, gravity;
    private bool resume;
    private int deathStep, reboundX;
    private readonly short[] bend = new short[225];
    private byte below, side, airborne;

    public void Initialize(Vector placement)
    {
        X = (3200 << 8) | (placement.X.RawValue >> 8 & 255);
        Y = (832 << 8) | (placement.Y.RawValue >> 8 & 255);
        Phase = SlimerPhase.SealApproach;
        map = 3;
        Timer = 8;
        gravity = 32;
        DamageRow = 10;
        DX = Up = HurtTicks = remaining = 0;
        Contact = below = side = airborne = 0;
        Flash = resume = false;
    }

    public void Hit()
    {
        DamageRow = 5;
        HurtTicks = 8;
    }

    public void Defeat()
    {
        if (Phase >= SlimerPhase.Dying) return;
        Phase = SlimerPhase.Dying;
        DX = Up = 0;
        Flash = false;
        Timer = deathStep = 0;
    }

    // $84:B59F caps the horizontal correction at five pixels per update.
    private void Aim(int x) => DX = System.Math.Clamp((x - (X >> 8)) * 4, -1280, 1280);

    public SlimerStep Advance(SlimerInput input, Func<int> random, Func<X1TerrainSample, byte> sample)
    {
        int px = X >> 8, py = Y >> 8;
        int pose = -1, sound = -1, patch = -1;
        bool bolt = false, spark = false;
        if (HurtTicks > 0 && --HurtTicks == 0) DamageRow = 3;
        switch (Phase)
        {
            case SlimerPhase.SealApproach:
                if (map == 3) patch = ++map;
                else if (map == 7)
                {
                    // $84:AE77 queues the setup. $84:AE84 moves the body
                    // and falls through to the first action one visit later.
                    pose = 0;
                    Phase = SlimerPhase.Waiting;
                    goto case SlimerPhase.Waiting;
                }
                else if (--Timer == 0)
                {
                    Timer = 8;
                    if (++map == 7) sound = 0x20;
                    else patch = map;
                }
                break;
            case SlimerPhase.Waiting:
                if (input.PlayerX >= 3104) Phase = SlimerPhase.Camera;
                break;
            case SlimerPhase.Camera:
                if (!input.CameraReady) break;
                Phase = SlimerPhase.SealRoom;
                patch = map = 0;
                Timer = 8;
                break;
            case SlimerPhase.SealRoom:
                if (--Timer != 0) break;
                Timer = 8;
                if (++map < 3) { patch = map; break; }
                Phase = SlimerPhase.Center;
                sound = 0x20;
                break;
            case SlimerPhase.Center:
                DX = px <= 3200 ? 256 : -256;
                if ((px & 255) == 128)
                {
                    Phase = SlimerPhase.Charge;
                    pose = 1;
                    Timer = 32;
                }
                else X += DX;
                break;
            case SlimerPhase.Charge:
                if (--Timer == 0) { Timer = 60; Phase = SlimerPhase.Recover; }
                break;
            case SlimerPhase.Recover:
                if (--Timer == 0)
                {
                    Flash = false;
                    Timer = 30;
                    DX = input.PlayerX < px ? -256 : 256;
                    remaining = (random() & 15) < 9 ? 3 : 2;
                    pose = 3;
                    Phase = SlimerPhase.Pursue;
                }
                else if (!input.Outage)
                {
                    Flash = !Flash;
                    spark = (input.Clock & 7) == 0;
                }
                break;
            case SlimerPhase.Pursue:
                if (Timer > 0)
                {
                    if (--Timer == 0) pose = 0;
                    break;
                }
                X += DX;
                int distance = (X >> 8) - input.PlayerX;
                if ((distance > 0 ? -256 : 256) != DX)
                {
                    ChooseRise(input, random);
                    break;
                }
                int mask = input.Captured ? 3 : input.LowHealth ? 7 : 31;
                if (distance >= -12 && distance < 12 || ((X >> 8) & mask) == 0)
                {
                    resume = ((X >> 8) & mask) == 0;
                    Phase = SlimerPhase.Bolt;
                    Timer = 30;
                }
                break;
            case SlimerPhase.Bolt:
                if (--Timer == 0)
                {
                    Flash = false;
                    if (resume) { Phase = SlimerPhase.Pursue; Timer = 0; }
                    else if (--remaining > 0) { Phase = SlimerPhase.Pursue; Timer = 0; }
                    else ChooseRise(input, random);
                }
                else
                {
                    Flash = !Flash;
                    bolt = Timer == 15;
                }
                break;
            case SlimerPhase.Drop:
                if ((Contact & 4) != 0)
                {
                    if ((random() & 15) < 10) StartFlatten();
                    else StartRise(input, random);
                }
                else Move();
                break;
            case SlimerPhase.Rise:
                if ((Contact & 8) != 0 || Up < 0)
                {
                    Phase = SlimerPhase.Drop;
                    Up = 0;
                }
                else Move();
                break;
            case SlimerPhase.Flatten:
                if (--Timer != 0) { Up += gravity; Y -= Up; }
                else { Up = 0; gravity = 32; Phase = SlimerPhase.Stretch; Timer = 114; }
                break;
            case SlimerPhase.Stretch:
                if (--Timer != 0) break;
                if ((Contact & 4) != 0)
                {
                    if ((random() & 15) < 4) StartRise(input, random);
                    else StartFall(random);
                }
                else
                {
                    if ((random() & 15) >= 12) { Aim(input.PlayerX); Phase = SlimerPhase.Drop; }
                    else Phase = SlimerPhase.Center;
                }
                break;
            case SlimerPhase.Rebound:
                if (Timer < 64)
                {
                    int target = bend[32];
                    for (int i = 0; i < bend.Length; i++)
                        bend[i] += (short)System.Math.Sign(target - bend[i]);
                }
                if (Timer < 75)
                {
                    Y -= Up;
                    int line = (Y >> 8) - 768;
                    if ((uint)line < bend.Length)
                        X = ((reboundX - bend[line]) << 8) | (X & 255);
                }
                if (--Timer == 0)
                {
                    int roll = random() & 15;
                    if (roll < 8) Phase = SlimerPhase.Center;
                    else if (roll < 10) StartFlatten();
                    else { Aim(input.PlayerX); Up = 0; Phase = SlimerPhase.Drop; }
                }
                else Array.Copy(bend, 0, bend, 1, bend.Length - 1);
                break;
            case SlimerPhase.Dying:
                // $84:B312..B388. First count 15 odd clocks, then eight
                // distortion steps. The long wait decrements on entry.
                if (deathStep == 0) { sound = 0x21; deathStep = 1; Timer = 15; }
                if (deathStep == 1)
                {
                    if ((input.Clock & 1) != 0 && --Timer == 0) { deathStep = 2; Timer = 8; }
                }
                else if (deathStep == 2)
                {
                    if (--Timer == 0) { deathStep = 3; Timer = 239; }
                }
                else if (--Timer == 0) { Phase = SlimerPhase.Removed; patch = 3; }
                break;
        }

        if (Phase is >= SlimerPhase.Waiting and < SlimerPhase.Dying && Phase != SlimerPhase.Flatten)
        {
            var result = X1EnemyTerrain.Resolve(Origin, (ushort)px, (ushort)py, (short)Up,
                (byte)gravity, airborne, false, new(0, 0, 16, 32, 8), sample, below, side);
            X = result.Origin.X.RawValue >> 8;
            Y = result.Origin.Y.RawValue >> 8;
            Contact = result.Contact;
            below = result.Below;
            side = result.Side;
            airborne = result.Airborne;
        }
        return new(patch, pose, sound, bolt, Flash, spark);

        void Move()
        {
            Up -= gravity;
            X += DX;
            Y -= Up;
        }

        void StartFlatten()
        {
            Phase = SlimerPhase.Flatten;
            Timer = 23;
            pose = 4;
            DX = 0;
            Up = (Contact & 4) != 0 ? -379 : 0;
            if (Up == 0) gravity = 0;
            Up += gravity;
            Y -= Up;
        }

        void ChooseRise(SlimerInput frame, Func<int> rng)
        {
            if ((rng() & 15) >= 10) StartFlatten();
            else { Aim(frame.PlayerX); Up = 0; Phase = SlimerPhase.Drop; }
        }

        void StartRise(SlimerInput frame, Func<int> rng)
        {
            Phase = SlimerPhase.Rise;
            pose = 0;
            int range = System.Math.Abs(frame.PlayerX - (X >> 8)) < 128 ? 6 : 10;
            DX = frame.PlayerX < (X >> 8) ? -256 : 256;
            Up = frame.LowHealth ? 1536 : 1057;
            if ((rng() & 15) < range)
            {
                Up = frame.LowHealth ? 2048 : 1287;
                Aim(frame.PlayerX);
            }
        }

        void StartFall(Func<int> rng)
        {
            Phase = SlimerPhase.Rebound;
            pose = 0;
            DX = 0;
            Up = 2048;
            Timer = 90;
            sound = 0x46;
            // $84:B695 initializes the horizontal scanline offsets. $84:B777
            // feeds the displacement back into the body before terrain resolution.
            reboundX = X >> 8;
            int acceleration = (rng() & 3) == 0 ? 0 : reboundX switch
            {
                < 3136 => -3, < 3200 => -1, < 3264 => 1, _ => 3
            };
            Array.Clear(bend);
            int position = 0, speed = 0;
            for (int i = 149; i >= 0; i--)
            {
                bend[i] = (short)(position >> 8);
                position += speed;
                speed += acceleration;
            }
            Array.Copy(bend, 0, bend, 1, bend.Length - 1);
        }
    }
}
