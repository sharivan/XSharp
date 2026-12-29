namespace XSharp.Bosses.X2;

/// <summary>Bubble Crab's attached shot, ricochets, summoned crabs and their individual shields.</summary>
public sealed class BubbleCrabProjectile
{
    public enum Kind : byte { Linked, Spread = 4, Shield = 6, Crab = 0x25 }
    public enum Phase : byte { Charging, Flying, Burst, Rising, Drift, Float, Dive, Following, Exploding }

    public Kind Role { get; }
    public Phase State { get; private set; }
    internal void Displace(int dx, int dy)
    {
        XRaw = (XRaw + (dx << 8)) & 0xFFFFFF;
        YRaw = (YRaw + (dy << 8)) & 0xFFFFFF;
    }

    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public int X => XRaw >> 8;
    public int Y => YRaw >> 8;
    public bool Right { get; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Active { get; private set; } = true;
    public bool Protected { get; private set; }
    public bool Detached { get; private set; }
    public bool Explode { get; private set; }
    public int Timer { get; private set; }
    public int Script { get; private set; }
    public int Age { get; private set; }
    public int Pose => BubbleCrabAnimation.Pose(0x33, Script, Age);
    public byte Id => Role == Kind.Crab ? (byte) 0x25 : (byte) 9;
    public byte Subtype => Role == Kind.Crab ? (byte) 0 : (byte) Role;
    public int Health { get; private set; }
    public bool Contact => Active && !detaching && State is not (Phase.Charging or Phase.Burst or Phase.Exploding);
    public bool CheckWeapons => Contact && Role != Kind.Linked && !Protected;
    private readonly int target;
    private bool burstPending, aimed, detaching;

    public BubbleCrabProjectile(Kind role, int xRaw, int yRaw, bool right,
        short horizontal = 0, short upward = 0, byte pattern = 0, byte index = 0)
    {
        Role = role;
        Right = right;
        XRaw = xRaw & ~255;
        YRaw = yRaw & ~255;
        Horizontal = horizontal;
        Upward = upward;
        Health = role == Kind.Linked ? 12 : 3;
        switch (role)
        {
            case Kind.Linked:
                XRaw += (right ? 14 : -14) << 8;
                Script = 0x18;
                State = Phase.Charging;
                break;
            case Kind.Spread:
                State = Phase.Flying;
                Script = 0x13;
                break;
            case Kind.Shield:
                State = Phase.Following;
                Script = 0x14;
                break;
            case Kind.Crab:
                State = Phase.Rising;
                Upward = 384;
                Protected = true;
                Script = 0x13;
                target = Target(pattern, index);
                break;
        }
    }

    private static int Target(byte pattern, byte index)
    {
        ReadOnlySpan<byte> positions =
        [
            36, 108, 204, 204, 52, 156, 204, 220,
            60, 92, 212, 212, 44, 148, 204, 188
        ];
        return positions[4 * pattern + index];
    }

    public void Advance(int cameraX, int cameraY, int waterline, int playerX, int playerY,
        bool clear = false, BubbleCrabProjectile? crab = null,
        Func<BubbleCrabProjectile, BubbleCrabControl.Terrain>? resolve = null, bool defeat = false)
    {
        if (!Active) return;
        if (State == Phase.Exploding)
        {
            Active = false;
            Explode = true;
            return;
        }

        switch (Role)
        {
            case Kind.Linked:
                AdvanceLinked(cameraX, cameraY);
                break;
            case Kind.Spread:
                Move();
                if (resolve != null)
                {
                    var terrain = resolve(this);
                    XRaw = terrain.X;
                    YRaw = terrain.Y;
                    if ((terrain.Contacts & 12) != 0) Upward = unchecked((short) -Upward);
                    if ((terrain.Contacts & 3) != 0) Horizontal = unchecked((short) -Horizontal);
                }
                Active = !Outside(cameraX, cameraY);
                if (Active && defeat) State = Phase.Exploding;
                break;
            case Kind.Shield:
                if (crab is not { Active: true } || clear || defeat)
                {
                    Release(crab);
                    return;
                }
                XRaw = crab.X << 8;
                YRaw = crab.Y << 8;
                if (Outside(cameraX, cameraY)) Release(crab);
                break;
            case Kind.Crab:
                AdvanceCrab(cameraX, waterline, playerX, playerY);
                Active = !Outside(cameraX, cameraY);
                break;
        }
        if (Active)
            Age = BubbleCrabAnimation.Advance(0x33, Script, Age);
    }

    private void AdvanceLinked(int cameraX, int cameraY)
    {
        detaching = false;
        if (burstPending)
        {
            burstPending = false;
            State = Phase.Burst;
            Script = 0x17;
            Age = 0;
        }
        if (State == Phase.Flying)
        {
            Upward = unchecked((short) (Upward + 16));
            Move();
            Active = !Outside(cameraX, cameraY);
        }
        else if (BubbleCrabAnimation.Terminal(0x33, Script, Age))
        {
            if (State == Phase.Burst)
            {
                Active = false;
                return;
            }
            State = Phase.Flying;
            Detached = detaching = true;
            XRaw += (Right ? 14 : -14) << 8;
            YRaw -= 6 << 8;
            Horizontal = (short) (Right ? 768 : -768);
            Upward = -256;
            Script = 0x19;
            Age = 0;
        }
    }

    private void AdvanceCrab(int cameraX, int waterline, int playerX, int playerY)
    {
        switch (State)
        {
            case Phase.Rising:
                Move();
                if (waterline >= Y)
                {
                    Upward = 0;
                    Horizontal = unchecked((short) ((target + cameraX - X) * 4));
                    Timer = 64;
                    State = Phase.Drift;
                }
                break;
            case Phase.Drift:
                Move();
                if (--Timer == 0)
                {
                    Horizontal = 0;
                    State = Phase.Float;
                }
                goto case Phase.Float;
            case Phase.Float:
                YRaw = (waterline << 8) | (YRaw & 255);
                break;
            case Phase.Dive:
                if (!aimed)
                {
                    // $04:AB14 submits a single length-$0400 vector to Cx4 command $0D.
                    int dx = playerX - X;
                    int up = Y - playerY;
                    double length = System.Math.Sqrt((long) dx * dx + (long) up * up);
                    if (length > 0)
                    {
                        Horizontal = (short) (dx * 1024 / length);
                        Upward = (short) (up * 1024 / length);
                    }
                    else
                    {
                        Horizontal = 0;
                        Upward = -1024;
                    }
                    aimed = true;
                }
                Move();
                break;
        }
        // $04:AA61 checks the shield latch only after running the current movement.
        if (!Protected)
            State = Phase.Dive;
    }

    private void Move()
    {
        XRaw += Horizontal;
        YRaw -= Upward;
    }

    private bool Outside(int cameraX, int cameraY) =>
        (uint) (X - cameraX + 64) >= 384 || (uint) (Y - cameraY + 64) >= 352;

    public void Touched()
    {
        if (Role == Kind.Linked && Contact)
            burstPending = true;
    }

    public void Release(BubbleCrabProjectile? crab)
    {
        if (crab != null) crab.Protected = false;
        Active = false;
    }

    public void AcceptHit(int health, BubbleCrabProjectile? crab = null)
    {
        if (!CheckWeapons) return;
        Health = System.Math.Max(0, health);
        if (Health != 0) return;
        if (Role == Kind.Shield)
            Release(crab);
        else
            State = Phase.Exploding;
    }
}
