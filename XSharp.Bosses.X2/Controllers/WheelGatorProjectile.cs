using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Kind = XSharp.Bosses.X2.WheelGatorControl.ChildKind;

namespace XSharp.Bosses.X2;

/// <summary>Wheel Gator projectile $1F and drill debris $37/10. Q8 positions and speeds, positive Y speed upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class WheelGatorProjectile
{
    public enum Phase
    {
        Requested, Load, Splash, Rise, CeilingWait, Cross, Fall, Surf,
        ArcUp, ArcDown, WallWait, Climb, Drop, Spit, Chip, Removed
    }

    public Phase State { get; private set; }
    private int role = -1;
    public Kind? Role => role < 0 ? null : (Kind)role;
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public bool FacingRight { get; private set; }
    public int Timer { get; private set; }
    public int Pause { get; private set; }
    public int Age { get; private set; }
    public int Script { get; private set; }
    public int Group => Role is null or Kind.SpitA or Kind.SpitB ? 0x61 : 0x62;
    public bool Active => State != Phase.Removed;
    public bool HoldsDrill => Active && State != Phase.Requested && Group == 0x62;
    public bool Visible { get; private set; }
    internal int ContactPower => Role is null or Kind.Splash ||
        State is Phase.Requested or Phase.Load or Phase.Removed ? 0 : 2;
    public int Damage => Visible ? ContactPower : 0;
    public byte Cue { get; private set; }
    [XSharp.Serialization.NotSerializable] internal bool UploadedGraphics;
    public Box Hitbox => Role switch
    {
        null or Kind.Splash => Box.EMPTY_BOX,
        Kind.SpitA or Kind.SpitB => new(0, 0, -3, -3, 6, 6),
        _ => new(0, 0, -8, -8, 16, 16)
    };

    private bool surfing;
    private int parity;

    public WheelGatorProjectile() { }

    public WheelGatorProjectile(WheelGatorControl.Child child, byte column = 0)
    {
        role = (int)child.Kind;
        FacingRight = child.FacingRight;
        X256 = child.X << 8;
        Y256 = child.Y << 8;
        Script = Role switch
        {
            Kind.Splash => 2,
            Kind.SpitA or Kind.SpitB => SpitScript(column),
            _ => 1
        };
    }

    // $06:E145 is indexed by the swallowed attack, not the launch trajectory.
    public static int SpitScript(byte column) => column switch
    {
        <= 6 or 0x1D => 14,
        9 or 0x1B or 0x1C => 13,
        11 => 12,
        13 => 15,
        _ => 0
    };

    public static WheelGatorProjectile Chip(int x, int y, bool right, int slot, Func<ushort> random)
    {
        int speed = random() & 0x3FF;
        return new()
        {
            X256 = (x + (right ? 35 : -35)) << 8,
            Y256 = y << 8,
            FacingRight = right,
            Horizontal = right ? -speed : speed,
            Upward = (random() & 0x7FF) - 0x400,
            Script = 0x12,
            parity = slot & 1
        };
    }

    internal void RetainSlot(Vector origin, bool displayed)
    {
        Visible = displayed;
        X256 |= (origin.X.RawValue >> 8) & 255;
        Y256 |= (origin.Y.RawValue >> 8) & 255;
    }

    private bool Outside(int left, int top) =>
        (ushort)(X - left + 64) >= 384 || (ushort)(Y - top + 64) >= 352;

    // $00:D859 controls the display latch. $00:D813 above uses wider
    // margins to decide when to retire a resident wheel.
    internal bool InDisplayWindow(int left, int top) =>
        (ushort)(X - left + 32) < 320 && (ushort)(Y - top + 16) < 256;

    private void Move(bool gravity = false, bool verticalOnly = false)
    {
        if (gravity) Upward = unchecked((short)(Upward - 64));
        if (!verticalOnly) X256 = (X256 + Horizontal) & 0xFFFFFF;
        Y256 = (Y256 - Upward) & 0xFFFFFF;
    }

    private X2FlatTerrain.Contact Sweep(int oldX, int oldY, Func<int, int, CollisionData> material)
    {
        bool spit = State == Phase.Spit;
        int radius = spit ? 3 : 7;
        var hit = X2FlatTerrain.Resolve(X256, Y256, oldX, oldY, Upward, 0, 0,
            radius, radius, spit ? 0 : 6, material);
        X256 = hit.X256;
        Y256 = hit.Y256;
        return hit;
    }

    private void SetX(int x) => X256 = (x << 8) | (X256 & 255);
    private void SetY(int y) => Y256 = (y << 8) | (Y256 & 255);

    public void Advance(int left, int top, int playerX, Func<int, byte> sample,
        Func<int, int, CollisionData> material, bool loading = false)
    {
        Cue = 0;
        UploadedGraphics = false;
        Visible = false;
        if (!Active) return;
        if (State == Phase.Requested)
        {
            if (Role == null)
            {
                State = Phase.Chip;
                return;
            }
            if (Role is Kind.SpitA or Kind.SpitB)
            {
                State = Phase.Spit;
                Horizontal = FacingRight ? 1024 : -1024;
                Upward = Role == Kind.SpitB ? 640 : 0;
            }
            else if (Role == Kind.Splash)
            {
                if (loading) return;
                UploadedGraphics = true;
                State = Phase.Splash;
            }
            else
            {
                if (Role == Kind.Submerged)
                {
                    SetX(System.Math.Clamp(X, left + 32, left + 224));
                    SetY(top + 192);
                }
                State = Phase.Load;
                if (Role is Kind.FirstWheel or Kind.SecondWheel) return;
            }
        }

        if (State == Phase.Load)
        {
            if (loading)
            {
                // $03:E363 returns through the caller's window test. The
                // lure has not yet snapped to the player's column.
                if (Role == Kind.Lure && Outside(left, top))
                    State = Phase.Removed;
                return;
            }
            UploadedGraphics = true;
            Cue = 0x4D;
            Timer = 96;
            if (Role is Kind.Lure or Kind.Submerged)
            {
                if (Role == Kind.Lure)
                {
                    SetX((playerX & ~15) + 8);
                    SetY(top + 192);
                }
                Upward = 832;
                Pause = 16;
                State = Role == Kind.Lure ? Phase.Rise : Phase.Surf;
            }
            else
            {
                Horizontal = FacingRight ? 640 : -640;
                Upward = 1280;
                Pause = 20;
                State = Phase.ArcUp;
            }
        }

        int oldX = X256, oldY = Y256;
        switch (State)
        {
            case Phase.Chip:
                if (Outside(left, top))
                {
                    State = Phase.Removed;
                    return;
                }
                Move(gravity: true);
                Visible = (++Age & 1) != parity && InDisplayWindow(left, top);
                return;
            case Phase.Splash:
                if ((WheelGatorAnimation.Flags(Group, Script, Age) & 128) != 0)
                {
                    State = Phase.Removed;
                    return;
                }
                break;
            case Phase.Surf:
                Move();
                if (Sweep(oldX, oldY, material).Wall)
                {
                    Horizontal = 0;
                    Upward = 832;
                    State = Phase.Rise;
                }
                else
                {
                    int surface = (byte)(sample(X) + 192);
                    if (!surfing && (byte)Y <= surface)
                    {
                        surfing = true;
                        FacingRight = X < playerX;
                        Horizontal = FacingRight ? 832 : -832;
                    }
                    // $03:E716 overwrites only the low integer byte. The
                    // vertical speed and fraction still advance underwater.
                    if (surfing) SetY((Y & 0xFF00) | surface);
                }
                break;
            case Phase.Rise:
                Move();
                Timer = (Timer - 1) & 255;
                if (Pause > 0) Pause--;
                else if (Sweep(oldX, oldY, material).Ceiling)
                {
                    Upward = 0;
                    Horizontal = X <= left + 128 ? 832 : -832;
                    Pause = 10;
                    State = Phase.CeilingWait;
                }
                break;
            case Phase.CeilingWait:
                Timer = (Timer - 1) & 255;
                if (--Pause < 0) State = Phase.Cross;
                break;
            case Phase.Cross:
                Move();
                Timer = (Timer - 1) & 255;
                if (Timer == 0) State = Phase.Fall;
                break;
            case Phase.Fall:
                Move(gravity: true);
                break;
            case Phase.ArcUp:
            case Phase.ArcDown:
                Timer = (Timer - 1) & 255;
                Move(gravity: true);
                if (State == Phase.ArcUp && Upward < 0) State = Phase.ArcDown;
                else if (State == Phase.ArcDown && Y > top + 184)
                {
                    Upward = 1280;
                    State = Phase.ArcUp;
                }
                if (Sweep(oldX, oldY, material).Wall) State = Phase.WallWait;
                break;
            case Phase.WallWait:
                Timer = (Timer - 1) & 255;
                if (--Pause == 0)
                {
                    Upward = 832;
                    Horizontal = -Horizontal;
                    State = Phase.Climb;
                }
                break;
            case Phase.Climb:
                Timer = (Timer - 1) & 255;
                if (Timer != 0)
                {
                    Move(verticalOnly: true);
                    if (!Sweep(oldX, oldY, material).Ceiling) break;
                }
                State = Phase.Drop;
                Upward = 0;
                break;
            case Phase.Drop:
                Move(gravity: true);
                if (Y > top + 240) State = Phase.Removed;
                break;
            case Phase.Spit:
                Move();
                var hit = Sweep(oldX, oldY, material);
                if (hit.Wall || hit.Ceiling || hit.Floor)
                {
                    Cue = 0x23;
                    State = Phase.Removed;
                }
                break;
        }

        if (Group == 0x62 && State != Phase.Splash && Outside(left, top))
            State = Phase.Removed;
        Visible = Active && InDisplayWindow(left, top);
        if (Active && State is not (Phase.Fall or Phase.Drop)) Age++;
    }
}
