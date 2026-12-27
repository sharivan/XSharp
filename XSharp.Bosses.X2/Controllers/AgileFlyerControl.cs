using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

public enum AgileFlyerPhase { Waiting, Preparing, Linking, Descending, Fading, Filling, Active, Defeat, Dialogue, Retiring, Victory }
public enum AgileFlyerAction { Drift = 0, Choose = 2, Extend = 4, Align = 6, Drop = 8, Charge = 10, Volley = 12 }

/// <summary>$15:F029..F5E8. The two command bytes are written by the
/// hull and acknowledged by the corresponding arms on their own visits.</summary>
[XSharp.Serialization.Serializable]
public sealed class AgileFlyerControl
{
    private static ReadOnlySpan<byte> DriftCounts => [8, 10, 12, 15, 18, 19, 20, 23];
    private static ReadOnlySpan<byte> HoldCounts => [4, 5, 6, 7, 9, 10, 11, 13];
    private int segments, acceleration;

    public AgileFlyerPhase Phase { get; private set; }
    public AgileFlyerAction Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int X256 { get; private set; } = 3192 << 8;
    public int X => X256 >> 8;
    public int Y { get; private set; } = 2880;
    public int VelocityX { get; private set; }
    public int PlatformY { get; private set; } = 3248;
    public int Top => PlatformY - 176;
    public int Health { get; private set; }
    public int Brightness { get; private set; }
    public int Flash { get; private set; }
    public int Receiver => Action == AgileFlyerAction.Charge && Step != 0 ? 0 : Flash > 0 ? 5 : 0x1E;
    public int LeftCommand { get; internal set; }
    public int RightCommand { get; internal set; }
    public int Handshake { get; internal set; }
    public int PublishedX { get; internal set; }
    public int PublishedY { get; internal set; }
    public int PublishedSpeed { get; internal set; }
    public bool Retired { get; internal set; }

    internal void InitializeFraction(int value) => X256 |= value & 255;

    internal void Intro(bool odd)
    {
        switch (Phase)
        {
            case AgileFlyerPhase.Waiting:
                Phase = AgileFlyerPhase.Preparing;
                break;
            case AgileFlyerPhase.Preparing:
                Brightness = 31;
                Phase = AgileFlyerPhase.Linking;
                break;
            case AgileFlyerPhase.Linking:
                Y = 3048;
                Phase = AgileFlyerPhase.Descending;
                break;
            case AgileFlyerPhase.Descending:
                Y += 2;
                if (Y == 3112) Phase = AgileFlyerPhase.Fading;
                break;
            case AgileFlyerPhase.Fading:
                if (odd && --Brightness == 0)
                {
                    Timer = 2;
                    Phase = AgileFlyerPhase.Filling;
                }
                break;
            case AgileFlyerPhase.Filling:
                if (--Timer != 0) return;
                Timer = 2;
                if (Health < 32) Health++;
                else Phase = AgileFlyerPhase.Active;
                break;
        }
    }

    // $15:F513 reverses only at equality. Zero is a full eight-visit
    // segment and consumes the same single random byte as a moving one.
    private void Drift(byte draw)
    {
        Timer = 8;
        VelocityX = (draw & 15) switch
        {
            < 6 => X == 0xCA8 ? -512 : 512,
            < 12 => X == 0xC58 ? 512 : -512,
            _ => 0
        };
    }

    private void Select(AgileFlyerAction action)
    {
        Action = action;
        Step = 0;
    }

    public static AgileFlyerAction Choose(int top, byte draw) => top == 0x200
        ? draw < 0x30 ? AgileFlyerAction.Charge : AgileFlyerAction.Volley
        : draw < 0x6C ? AgileFlyerAction.Extend : draw < 0xAA ? AgileFlyerAction.Charge : AgileFlyerAction.Volley;

    internal void Advance(int playerX, Func<byte> random, Func<bool> createSatellite,
        Action<byte> launch, Action<int, int, int> patch, Action impact, Func<int, int, CollisionData> sample)
    {
        switch (Action)
        {
            case AgileFlyerAction.Drift:
                if (Step == 0)
                {
                    segments = DriftCounts[random() & 7];
                    Timer = 1;
                    Step = 1;
                    return;
                }
                if (--Timer == 0)
                {
                    if (--segments == 0) { Select(AgileFlyerAction.Choose); return; }
                    Drift(random());
                }
                X256 += VelocityX;
                break;
            case AgileFlyerAction.Choose:
                Select(Choose(Top, random()));
                break;
            case AgileFlyerAction.Extend:
                if (Step == 0)
                {
                    LeftCommand = RightCommand = 2;
                    Step = 1;
                }
                else if (LeftCommand == 4 && RightCommand == 4)
                    Select(AgileFlyerAction.Align);
                break;
            case AgileFlyerAction.Align:
                Select(AgileFlyerAction.Drop);
                break;
            case AgileFlyerAction.Drop:
                Drop(random, patch);
                break;
            case AgileFlyerAction.Charge:
                Charge(playerX, impact, sample);
                break;
            case AgileFlyerAction.Volley:
                Volley(playerX, random, createSatellite, launch);
                break;
        }
    }

    private void Drop(Func<byte> random, Action<int, int, int> patch)
    {
        switch (Step)
        {
            case 0:
                segments = HoldCounts[random() & 7];
                Timer = 1;
                Step = 2;
                return;
            case 2:
                if (--Timer == 0)
                {
                    if (--segments == 0)
                    {
                        LeftCommand = RightCommand = 6;
                        Step = 4;
                        return;
                    }
                    Drift(random());
                }
                X256 += VelocityX;
                return;
            case 4:
                if (LeftCommand == 8 && RightCommand == 8)
                    Select(AgileFlyerAction.Drift);
                else if ((LeftCommand | RightCommand) == 0)
                {
                    patch(8, 3088, PlatformY - 256);
                    Timer = 8;
                    Step = 6;
                }
                return;
            case 6:
                Y -= 2;
                PlatformY -= 2;
                if (--Timer == 0)
                {
                    patch(9, 3088, PlatformY + 64);
                    patch(8, 3088, PlatformY + 80);
                    Select(AgileFlyerAction.Drift);
                }
                return;
        }
    }

    private void Charge(int playerX, Action impact, Func<int, int, CollisionData> sample)
    {
        switch (Step)
        {
            case 0:
                VelocityX = playerX < 0xC80 ? -512 : 512;
                acceleration = 32;
                Brightness = Flash = 0;
                Step = 2;
                break;
            case 2:
                Brightness += 2;
                if (Brightness == 32) { Brightness = 31; Step = 4; }
                break;
            case 4:
                int previous = X256;
                VelocityX += System.Math.Sign(VelocityX) * acceleration;
                X256 += VelocityX;
                if (System.Math.Abs(VelocityX) >= 1024) acceleration = 0;
                var hit = X2FlatTerrain.Resolve(X256, Y << 8, previous, Y << 8, 0,
                    0, 0, 40, 20, 0, sample, flight: true);
                X256 = hit.X256;
                if (hit.Wall)
                {
                    impact();
                    VelocityX = -VelocityX;
                    acceleration = 32;
                    Step = 6;
                }
                break;
            case 6:
                VelocityX -= System.Math.Sign(VelocityX) * acceleration;
                X256 += VelocityX;
                if (System.Math.Abs(VelocityX) < 512) acceleration = 0;
                if (System.Math.Abs(X - 3192) < 4)
                {
                    X256 += (3192 - X) << 8;
                    Step = 8;
                }
                break;
            case 8:
                Brightness -= 2;
                if (Brightness >= 0) return;
                Brightness = 0;
                Select(Top == 0x200 ? AgileFlyerAction.Drift : AgileFlyerAction.Extend);
                break;
        }
    }

    private void Volley(int playerX, Func<byte> random, Func<bool> createSatellite, Action<byte> launch)
    {
        switch (Step)
        {
            case 0:
                Handshake = 0;
                if (createSatellite()) Step = 2;
                else Select(AgileFlyerAction.Drift);
                break;
            case 2:
                if (Handshake == 0) return;
                foreach (var route in VolleyRoutes(random())) launch(route);
                VelocityX = playerX < 0xC80 ? -512 : 512;
                Timer = 1;
                Step = 4;
                break;
            case 4:
                if (--Timer == 0)
                {
                    if (Handshake < 0) { Select(AgileFlyerAction.Drift); return; }
                    Drift(random());
                }
                X256 += VelocityX;
                break;
        }
    }

    // $06:D9CD. Only the sixth route publishes. Failed allocations still
    // consume their table position and never promote a previous projectile.
    public static ReadOnlySpan<byte> VolleyRoutes(byte draw)
    {
        ReadOnlySpan<byte> table =
        [
            4,7,5,2,3,128, 5,6,7,3,2,129, 6,5,4,0,1,130, 7,4,6,1,0,131,
            0,3,1,7,6,132, 1,2,0,6,4,133, 2,1,3,5,7,134, 3,0,2,4,5,135
        ];
        return table.Slice(6 * (draw & 7), 6);
    }

    internal void FinishContact(int health)
    {
        if (health <= 0)
        {
            Health = Flash = Brightness = Timer = 0;
            Phase = AgileFlyerPhase.Defeat;
            return;
        }
        if (health < Health) Flash = 60;
        Health = health;
        if (Flash > 0) Flash--;
    }

    internal void Defeat(bool busy)
    {
        switch (Phase)
        {
            case AgileFlyerPhase.Defeat:
                if (Timer == 0) Timer = 30;
                else if (--Timer == 0) Phase = AgileFlyerPhase.Dialogue;
                break;
            case AgileFlyerPhase.Dialogue:
                if (!busy) Phase = AgileFlyerPhase.Retiring;
                break;
            case AgileFlyerPhase.Retiring:
                if (Retired) Phase = AgileFlyerPhase.Victory;
                break;
        }
    }
}
