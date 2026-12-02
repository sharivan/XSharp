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
    private bool slopedLaunch;
    private short vx, vy;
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
        slopedLaunch = false;
        historyY = Enumerable.Repeat(Origin.Y, 8).ToArray();
        CollisionData = CollisionData.SOLID;
        CheckCollisionWithWorld = true;
        Direction = StartDirection;
    }
    protected override void OnThink()
    {
        base.OnThink();
        FixedSingle oldHeight = historyY[historyIndex];
        historyY[historyIndex] = Origin.Y;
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
            }
            return;
        }
        if (mode == 1)
        {
            if ((Engine.FrameCounter & 3) == 0)
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x37, "Mine Cart rolling", GetType().FullName); // $8898D7.
            int tile = TerrainAt(Origin + (0, 12)) & 127;
            int category = tile is 1 or 2 ? 0 : tile is 3 or 4 ? 1 : tile is >= 5 and <= 8 ? 2 : tile is >= 9 and <= 12 ? 3 : 4;
            if (vx >= 0 && category < 4)
                category = Control.SlopeReverse[category];
            int acceleration = Control.AccelerationFlags[category * 2];
            bool inverted = (Control.AccelerationFlags[category * 2 + 1] & 32) != 0;
            vx = (short) System.Math.Clamp(vx + (vx >= 0 ? 1 : -1) * (inverted ? -acceleration : acceleration), -0x500, 0x500);
            vy = 0;
            Move();
            if (!Landed)
            {
                mode = 2;
                int launch = slopedLaunch ? ((oldHeight - Origin.Y) * 32).Floor() : 0;
                vy = (short) System.Math.Clamp(launch, 0, short.MaxValue);
                SetCurrentAnimationByName("Original", 0);
            }
            else
            {
                slopedLaunch = inverted;
                TickRolling();
            }
        }
        else
        {
            vy = (short) System.Math.Max(vy - 13, -0x300);
            short impact = vy;
            Move();
            TickRolling();
            if (Landed)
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
            if (BlockedUp)
                vy = 0;
        }
        Direction = vx < 0 ? Direction.LEFT : Direction.RIGHT;
        if (!BlockedLeft && !BlockedRight)
            return;
        int wall = TerrainAt(Origin + (vx >= 0 ? 25 : -25, 0)) & 127;
        if (wall == 0x34)
        {
            mode = 4;
            crashTimer = 7;
            CollisionData = CollisionData.NONE;
            vx = vy = 0;
        }
        else if (wall == 0x3C)
            ClearBreakableWall();
        else
            vx = (short) -vx;
    }
    private void Move()
    {
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        base.DoPhysics();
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
        if (Engine.Player is not { Alive: true } player || player.Dying || player.Velocity.Y < 0)
            return false;
        var box = player.Hitbox;
        return box.Right > Origin.X - 24 && box.Left < Origin.X + 24 && (box.Bottom - (Origin.Y - 11)).Abs <= 1;
    }
    private byte TerrainAt(Vector point)
    {
        return (byte) (Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    }

    private void ClearBreakableWall()
    {
        var layout = Engine.World.ForegroundLayout;
        for (int y = -16; y <= 16; y += 16)
        {
            Vector point = Origin + (vx >= 0 ? 27 : -27, y) + Consts.WORLD_OFFSET;
            if (layout.GetMapFrom(point)?.CollisionData == CollisionData.BREAKABLE)
                layout.SetMap(new Vector(point.X.Floor() & ~15, point.Y.Floor() & ~15), null);
        }
    }
    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(13); // Enables native-style floor/slope following.
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return Velocity;
    }

    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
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
