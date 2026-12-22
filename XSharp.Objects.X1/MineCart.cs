using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>X1 USA common object 2B, entry $88:97BA. Rideable mine cart with original slope
/// acceleration, five-pixel speed cap, ledge launch history and quarter-speed landing rebound.</summary>
public sealed class MineCart : OriginalObjectSprite
{
    public static OriginalObjectDefinition Data { get; } = new(typeof(MineCart));
    public override OriginalObjectDefinition Definition => Data;
    private static readonly ControlData Control = LoadControl();
    public Direction StartDirection { get; set; } = Direction.RIGHT;
    private FixedSingle[] historyY = new FixedSingle[8];
    private byte historyIndex, mode, animationTick, bodyFrame, crashTimer;
    private short vx, vy;
    private bool hadRider;
    private CollisionData floor;
    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        mode = historyIndex = bodyFrame = 0;
        animationTick = 3;
        crashTimer = 0;
        vx = vy = 0;
        hadRider = false;
        historyY = Enumerable.Repeat(Origin.Y, 8).ToArray();
        CollisionData = CollisionData.SOLID;
        floor = CollisionData.NONE;
        CheckCollisionWithWorld = false;
        Direction = StartDirection;
    }
    protected override void OnThink()
    {
        base.OnThink();
        historyY[historyIndex] = Origin.Y.Floor();
        historyIndex = (byte) ((historyIndex + 1) & 7);
        if (mode == 4)
        {
            SetCurrentAnimationByName("Original", crashTimer > 5 ? 0 : 7);
            Animating = false;
            if (--crashTimer == 0)
                Kill(); // Native crash debris/effects are a separate content helper.
            return;
        }
        if (mode == 0)
        {
            if (HasRider())
            {
                vx = (short) (StartDirection.GetHorizontalSignal() * 0x100);
                mode = 1;
                hadRider = true;
                if (FindRail(Origin.X.Floor(), Origin.Y.Floor() + RailFoot, 4, Origin.Y.Floor() + RailFoot, out floor, out int height))
                {
                    var old = Origin;
                    Origin += (0, height - RailFoot - 1 - Origin.Y.Floor());
                    Engine.Player.Origin += Origin - old;
                }
            }
            return;
        }
        if (mode == 1)
        {
            if ((Engine.FrameCounter & 3) == 0)
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x37, "Mine Cart rolling", GetType().FullName); // $8898D7.
            int tile = (int)floor & 127;
            int category = tile is 1 or 2 ? 0 : tile is 3 or 4 ? 1 : tile is >= 5 and <= 8 ? 2 : tile is >= 9 and <= 12 ? 3 : 4;
            if (vx >= 0 && category < 4)
                category = Control.SlopeReverse[category];
            int acceleration = Control.AccelerationFlags[category * 2];
            bool inverted = (Control.AccelerationFlags[category * 2 + 1] & 32) != 0;
            vx = (short) System.Math.Clamp(vx + (vx >= 0 ? 1 : -1) * (inverted ? -acceleration : acceleration), -0x500, 0x500);
            vy = 0;
            bool landed = MoveOnRail();
            if (mode == 4) return;
            if (!landed || inverted && !floor.IsSlope())
            {
                mode = 2;
                // $88:98E7 reads one word beyond the advanced ring cursor
                // on the following dispatch. Include this resolved position.
                int earlier = historyY[(historyIndex + 2) & 7].Floor();
                int launch = inverted ? (earlier - Origin.Y.Floor()) * 32 : 0;
                vy = (short) System.Math.Clamp(launch, 0, short.MaxValue);
                SetCurrentAnimationByName("Original", 0);
            }
            else
            {
                TickRolling();
            }
        }
        else
        {
            vy = (short) System.Math.Max(vy - 13, -0x300);
            short impact = vy;
            bool landed = MoveOnRail();
            if (mode == 4) return;
            TickRolling();
            if (landed)
            {
                short rebound = (short) (-impact / 4);
                if (rebound < 0xC0)
                {
                    mode = 1;
                    vy = 0;
                }
                else
                    vy = rebound;
            }
        }
        Direction = vx < 0 ? Direction.LEFT : Direction.RIGHT;
    }

    // $86:CE43 holds two different rectangles. The 24x11 half extents
    // support the player. Terrain uses (0,+4), half extents 15x12.
    private const int RailFoot = 16, RailHalfWidth = 15;

    private static bool SlopeBase(CollisionData cell) =>
        cell is CollisionData.UP_SLOPE_BASE or CollisionData.DOWN_SLOPE_BASE;

    private static CollisionData TerrainAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    // $84:9242, $84:95C4. Only the center can resolve slopes. The base
    // metatile redirects the center probe to the slope one cell above.
    private static bool FindRail(int x, int foot, int reach, int previousFoot, out CollisionData material, out int height)
    {
        int sample = foot + reach;
        material = TerrainAt(x, sample);
        if (SlopeBase(material))
        {
            sample -= 16;
            material = TerrainAt(x, sample);
        }
        height = sample & ~15;
        if (SnesSlopeSurface.TryGetHeight(material, x & 15, out int offset))
        {
            height += offset;
            return height <= foot + reach;
        }
        if (material.IsSolidBlock()) return true;
        height = (foot + reach) & ~15;
        foreach (int sign in SideProbes)
        {
            material = TerrainAt(x + sign * RailHalfWidth, foot + reach);
            // When falling beside a vertical face, a lateral probe can
            // enter the side of a block below its top. Only accept a new
            // landing on an exposed top crossed during this step.
            if (material.IsSolidBlock() && previousFoot < height &&
                !TerrainAt(x + sign * RailHalfWidth, height - 1).IsSolidBlock()) return true;
        }
        material = CollisionData.NONE;
        return false;
    }

    private static ReadOnlySpan<int> SideProbes => [-1, 1];

    private bool MoveOnRail()
    {
        var old = Origin;
        bool riding = HasRider();
        var next = old + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        int x = next.X.Floor();
        // $84:92AC tests only the leading side. All three Y offsets
        // coincide for the cart because the vertical inset is 12.
        int sign = System.Math.Sign(vx);
        int edge = x + sign * RailHalfWidth;
        int cy = next.Y.Floor() + 4;
        var wall = TerrainAt(edge, cy);
        if (x != old.X.Floor() && wall.IsSolidBlock() && !SlopeBase(wall))
        {
            int stop = sign > 0 ? (edge & ~15) - RailHalfWidth - 1 : (edge & ~15) + 16 + RailHalfWidth;
            next += (stop - x, 0);
            x = stop;
            if (wall == CollisionData.SOLID2)
            {
                mode = 4;
                crashTimer = 7;
                CollisionData = CollisionData.NONE;
                vx = vy = 0;
            }
            else if (wall == CollisionData.BREAKABLE)
            {
                for (int dy = 16; dy >= -16; dy -= 16)
                    Engine.World.ForegroundLayout.TryBreakMap(new Vector(x + sign * 27, next.Y.Floor() + dy) + Consts.WORLD_OFFSET);
            }
            else
                vx = (short)-vx;
        }
        bool grounded = false;
        floor = CollisionData.NONE;
        if (vy <= 0 && FindRail(x, next.Y.Floor() + RailFoot, mode == 1 ? 4 : 0, old.Y.Floor() + RailFoot, out floor, out int height))
        {
            next += (0, height - RailFoot - 1 - next.Y.Floor());
            grounded = true;
        }
        else if (vy > 0 && TerrainAt(x, next.Y.Floor() - 8).IsSolidBlock())
        {
            next += (0, 16 - ((next.Y.Floor() - 8) & 15));
            vy = 0;
        }
        Origin = next;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        // $88:982C..984F adds the resolved cart delta to the rider.
        // Sweeping X independently against a low overhang can strand the
        // player behind the deck while the cart clears the shaft.
        // First contact only aligns the feet. Sustained contact also writes
        // the signed cart speed to the player's independent $0C21 field.
        if (riding && hadRider)
            Engine.Player.CarryWithMomentum(next - old, Velocity.X);
        else if (riding)
            Engine.Player.Origin += (next - old).YVector;
        hadRider = riding;
        return grounded;
    }

    private void TickRolling()
    {
        if (--animationTick == 0)
        {
            animationTick = 3;
            bodyFrame ^= 1;
        }
        SetCurrentAnimationByName("Original", bodyFrame);
        Animating = false;
    }
    private bool HasRider()
    {
        if (Engine.Player is not { Alive: true, NoClip: false, Static: false, MarkedToRemove: false } player ||
            player.Dying || !player.CanBeCarriedWhenLanded || player.Velocity.Y < 0)
            return false;
        var box = player.Hitbox;
        return box.Right > Origin.X - 24 && box.Left < Origin.X + 24 && (box.Bottom - (Origin.Y - 11)).Abs <= 1;
    }
    protected override void DoPhysics()
    {
    }
    private static ControlData LoadControl()
    {
        using var stream = typeof(MineCart).Assembly.GetManifestResourceStream("XSharp.Objects.X1.Assets.Objects.MineCart.control.json")
            ?? throw new InvalidDataException("Missing mine-cart original tables.");
        var data = JsonSerializer.Deserialize<ControlData>(stream) ?? throw new InvalidDataException("Missing cart control metadata.");
        if (data.RomSha1 != Data.Art.RomSha1 || data.SlopeReverse.Length != 4 || data.AccelerationFlags.Length != 12)
            throw new InvalidDataException("Invalid original mine-cart control tables.");
        return data;
    }
    private sealed class ControlData
    {
        public ControlData()
        {
        }
        public string RomSha1
        {
            get; set;
        }
        public int[] SlopeReverse { get; set; } = [];
        public int[] AccelerationFlags { get; set; } = [];
    }
}
