using XSharp.Math.Fixed.Geometry;

using ActionKind = XSharp.Bosses.X2.MorphMothControl.Event;
using Timeline = XSharp.Bosses.X2.MorphMothAnimation;

namespace XSharp.Bosses.X2;

/// <summary>X2 projectile $22/$23 and small effects $10/$37. Coordinates and signed
/// velocities are in 1/256 pixels. Upward is positive towards the top of the room.</summary>
[XSharp.Serialization.Serializable]
public sealed class MorphMothProjectile
{
    public enum Role { Shed, Spin, Scatter, Dust, Shell }

    public Role Kind { get; private set; }
    public bool Active { get; private set; }
    public bool Initialized { get; private set; }
    public bool Retiring { get; private set; }
    public bool Visible { get; private set; }
    public bool FacingRight { get; private set; }
    public bool CheckWeapons { get; private set; }
    public bool SpawnDust { get; private set; }
    public int ScaleDelta { get; private set; }
    internal void Displace(int dx, int dy)
    {
        XRaw = (XRaw + (dx << 8)) & 0xFFFFFF;
        YRaw = (YRaw + (dy << 8)) & 0xFFFFFF;
    }

    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public int X => unchecked((short)(XRaw >> 8));
    public int Y => unchecked((short)(YRaw >> 8));
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public int Timer { get; private set; }
    public int Group => Kind switch { Role.Shell => 0x4E, Role.Shed or Role.Spin => 0x4F, _ => 0x69 };
    public int Script { get; private set; }
    public int ScriptAge { get; private set; }
    public int Pose => Timeline.Pose(Group, Script, ScriptAge);
    public int ContactDamage { get; private set; }
    public byte Health { get; private set; }
    public byte ProjectileId => Kind == Role.Scatter ? (byte)0x23 : (byte)0x22;
    public bool Small => Kind is Role.Dust or Role.Shell;
    public Box Hitbox => Kind switch
    {
        Role.Shed or Role.Spin => new(0, 0, -4, -4, 8, 8),
        Role.Scatter => new(0, 0, -5, -5, 10, 10),
        _ => Box.EMPTY_BOX
    };

    private const int Mask = 0xFFFFFF;
    private bool launched;
    private int slotParity;

    public MorphMothProjectile() { }

    public MorphMothProjectile(MorphMothControl body, MorphMothControl.Signal request, int part = 0, int slot = 0)
    {
        Active = true;
        XRaw = body.X & 0xFFFF00;
        YRaw = body.Y & 0xFFFF00;
        switch (request.Kind)
        {
            case ActionKind.Shed:
                Kind = Role.Shed;
                Health = 3;
                YRaw = (YRaw + (request.Value << 8)) & Mask;
                break;
            case ActionKind.SpinShot:
                Kind = Role.Spin;
                Health = 3;
                // $03:AF6E stores the first Cx4 result as whole pixels and the second as Q8.
                var offset = MorphMothThread.Project(request.Value, 0xC0);
                var speed = MorphMothThread.Project(request.Detail, 0x800);
                XRaw = (XRaw + (offset.X << 8)) & Mask;
                YRaw = (YRaw + (offset.Y << 8)) & Mask;
                Horizontal = speed.X;
                Upward = -speed.Y;
                break;
            case ActionKind.Scatter:
                Kind = Role.Scatter;
                Health = 0xFF;
                break;
            case ActionKind.SplitShell:
                Kind = Role.Shell;
                Script = 4;
                Horizontal = part == 0 ? request.Value : request.Detail;
                FacingRight = part != 0;
                slotParity = slot & 1;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(request));
        }
    }

    // $29:C912 spawns the dust before motion. Retain that origin until the host allocates it.
    public MorphMothProjectile Dust() => new()
    {
        Kind = Role.Dust,
        Active = true,
        XRaw = XRaw,
        YRaw = (YRaw + Upward) & Mask,
        Script = 1,
        Upward = -0x100
    };

    public void Advance(MorphMothControl body, int cameraX, int cameraY, Func<ushort> draw)
    {
        Visible = CheckWeapons = SpawnDust = false;
        ScaleDelta = ContactDamage = 0;
        if (!Active)
            return;
        if (Retiring)
        {
            Active = false;
            return;
        }
        if (!Initialized)
        {
            Initialized = true;
            if (Kind is Role.Spin or Role.Shed)
            {
                Script = 12 + (draw() & 3);
                Timer = 120;
            }
            else if (Kind == Role.Scatter)
                Upward = -0x200;
            return;
        }

        switch (Kind)
        {
            case Role.Shed:
            case Role.Spin:
                Scrap(body, cameraX, cameraY, draw);
                break;
            case Role.Scatter:
                if (Outside(cameraX, cameraY))
                {
                    Active = false;
                    return;
                }
                SpawnDust = (++Timer & 15) == 0;
                Move();
                Visible = true;
                ContactDamage = 2;
                break;
            case Role.Dust:
                // $03:EBC3 tests the marker before advancing. The terminal pose is drawn once.
                if (Timeline.Terminal(Group, Script, ScriptAge))
                {
                    Active = false;
                    return;
                }
                Tick();
                Move();
                Visible = true;
                break;
            case Role.Shell:
                if (Outside(cameraX, cameraY))
                {
                    Active = false;
                    return;
                }
                Upward -= 8;
                Move();
                Tick();
                Visible = (++Timer & 1) != slotParity;
                break;
        }
    }

    private void Scrap(MorphMothControl body, int cameraX, int cameraY, Func<ushort> draw)
    {
        if (Kind == Role.Shed)
        {
            if (Outside(cameraX, cameraY))
            {
                Retiring = true;
                return;
            }
            if (!launched)
            {
                launched = true;
                Horizontal = unchecked((short)(body.Horizontal + (draw() & 0x3FF) - 512));
                Upward = (draw() & 0x3FF) + 512;
            }
            else
            {
                Upward -= 64;
                Move();
            }
        }
        else
        {
            // $29:C879 uses the inclusive $08:D865 overlap before movement. A returning
            // fragment still reaches the normal collision and draw pass on this update.
            int radius = 14 + body.Shape;
            if (System.Math.Abs((body.X >> 8) - X) <= radius && System.Math.Abs((body.Y >> 8) - Y) <= radius)
            {
                if (body.Scale >= 0x0A00)
                    ScaleDelta = -4;
                Retiring = true;
            }
            else
            {
                Move();
                if (--Timer == 0)
                    Retiring = true;
            }
        }
        CheckWeapons = Visible = true;
        ContactDamage = 2;
        Tick();
    }

    public static byte Response(int column) => WireSpongeProjectile.Response(column); // Shared $06:F4C8.

    public void AcceptHit(int remaining)
    {
        if (!CheckWeapons) return;
        Health = (byte)(remaining & 127);
        if (Health == 0)
        {
            Retiring = true;
            Visible = CheckWeapons = false;
            ContactDamage = 0;
        }
    }

    private void Tick() => ScriptAge = Timeline.Advance(Group, Script, ScriptAge);

    private void Move()
    {
        XRaw = (XRaw + Horizontal) & Mask;
        YRaw = (YRaw - Upward) & Mask;
    }

    private bool Outside(int cameraX, int cameraY) =>
        (uint)(X - cameraX + 64) >= 384 || (uint)(Y - cameraY + 64) >= 352;
}
