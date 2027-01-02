using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>X1 $81:F483. A single resident effect runs the four water columns.</summary>
public sealed class X1WhirlpoolController : Entity, IX1SmallPoolEffect, IX1CameraEffectPlacement
{
    // $86:DE03 defines the rectangles, $86:DE13 the centers and $86:DE23
    // the map origins. The warning strip is two rows above the lower edge.
    private readonly record struct Column(int X, int Y, int HalfHeight, int MapY, int Rows);
    private static readonly Column[] columns =
    [
        new(4592, 584, 136, 688, 16), new(5072, 576, 128, 672, 15),
        new(5296, 560, 112, 640, 13), new(5712, 568, 120, 656, 14)
    ];

    private static Color[][] colors;
    private bool initialized, reversing;
    private byte motionTimer, retry, quota;
    private short up;
    private int paletteDelay;
    public int NativeSlot { get; private set; } = -1;
    public int Remaining { get; private set; }
    public int Phase { get; private set; }
    public int PaletteFrame { get; private set; }
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<X1WhirlpoolBubble>();
        using var stream = Engine.OpenAssetForPrecache("Objects/X1/LaunchWhirlpool.bin");
        using var reader = new BinaryReader(stream);
        var rows = new Color[5][];
        for (int row = 0; row < rows.Length; row++)
        {
            rows[row] = new Color[16];
            for (int i = 0; i < 16; i++)
            {
                int word = reader.ReadUInt16();
                rows[row][i] = new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, i == 0 ? 0 : 255);
            }
        }
        if (stream.ReadByte() != -1) throw new InvalidDataException("Unexpected Launch Octopus palette size.");
        colors = rows;
    }

    public static X1WhirlpoolController Create(BaseEngine engine, Vector origin, ushort subtype)
    {
        if (subtype != 0 || engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 1 ||
            engine.FindFreeX1SmallEffectSlot(engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !engine.Entities.TryCreate<X1WhirlpoolController>(out var reference)) return null;
        var controller = reference.Target;
        controller.Origin = origin.RoundToFloor();
        controller.ReserveEffectSlot(slot);
        controller.Spawn();
        return controller;
    }

    public bool TryReserveEffectSlot()
    {
        if (NativeSlot >= 0 || Alive || Spawning || MarkedToRemove ||
            Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentStage != 1 ||
            Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        ReserveEffectSlot(slot);
        return true;
    }

    private void ReserveEffectSlot(int slot)
    {
        NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(this, slot);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!initialized)
        {
            initialized = true;
            Remaining = 240;
            StartPalette(2);
            return;
        }

        if (Engine.Player is not { Alive: true } player) return;
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        if (x < 4444 || x >= 6144 || (uint)y >= 848) return;
        int hp = player.Health.Floor() & 255;
        if (hp == 0x80 || player.Dying) { Publish(0); return; }
        if ((hp & 127) == 0) return;

        AdvanceMotion();
        TickPalette();
        if (Phase == 4)
        {
            // $81:F543 uses the global clock before testing the last active
            // visit. One centered command covers all four columns.
            if ((player.X1LogicCounter & 15) == 0)
                Engine.PlayNativeSound(OriginalGame.X1, 0x75, "Whirlpool", GetType().FullName);
            TickPalette();
        }
        if (--Remaining != 0)
        {
            if (Phase == 4) Scan(player);
            return;
        }

        switch (Phase)
        {
            case 0:
                StartPalette(0);
                Remaining = 60;
                Phase = 2;
                for (int i = columns.Length - 1; i >= 0; i--)
                    WritePair(columns[i].X, columns[i].MapY, 0x33, 0x34);
                motionTimer = 37;
                reversing = false;
                retry = 1;
                quota = 8;
                up = 73;
                // $81:F528 clears only the integer word of the displacement.
                Origin -= (0, Origin.Y.Floor());
                break;
            case 2:
                StartPalette(2);
                Remaining = 255;
                Phase = 4;
                DrawColumns(true);
                break;
            case 4:
                Remaining = 240;
                Phase = 0;
                DrawColumns(false);
                // $81:F561 uses M8 and clears only the fractional speed byte.
                int nativeUp = -(player.Velocity.Y.RawValue >> 8);
                player.Velocity = (player.Velocity.X, FixedSingle.FromSubpixels(-(nativeUp & ~255)));
                break;
        }
    }

    private void AdvanceMotion()
    {
        // $81:F5FE. The branch selected before the timer expires still
        // supplies this call's acceleration after the new speed is installed.
        bool add = reversing;
        motionTimer = unchecked((byte)(motionTimer - 1));
        if (motionTimer == 0)
        {
            motionTimer = 33;
            reversing = !reversing;
            up = (short)(reversing ? -131 : 131);
        }
        up += (short)(add ? 2 : -2);
        Origin -= (0, FixedSingle.FromSubpixels(up));
    }

    private void StartPalette(int frame)
    {
        PaletteFrame = frame;
        paletteDelay = frame == 0 ? 4 : 6;
        Publish(frame);
    }

    private void TickPalette()
    {
        if (--paletteDelay != 0) return;
        bool warning = PaletteFrame < 2;
        PaletteFrame = warning ? (PaletteFrame + 1) % 2 : 2 + (PaletteFrame - 1) % 3;
        paletteDelay = warning ? 4 : 6;
        Publish(PaletteFrame);
    }

    private static void Publish(int frame)
    {
        if (colors == null) return;
        var foreground = Engine.ForegroundPalette;
        var background = Engine.BackgroundPalette;
        foreground?.SetColors(80, colors[frame]);
        if (background != foreground) background?.SetColors(80, colors[frame]);
    }

    private static void WritePair(int x, int y, int left, int right)
    {
        var layout = Engine.World.ForegroundLayout;
        layout.SetMapLocal(new Vector(x - 16, y) + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", left));
        layout.SetMapLocal(new Vector(x, y) + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", right));
    }

    private static void DrawColumns(bool active)
    {
        // Absolute foreground programs $10..13 and $0C..0F.
        for (int i = 0; i < columns.Length; i++)
        {
            var column = columns[i];
            int restore = i == 0 ? 1 : 0x14A;
            for (int row = 0; row < column.Rows; row++)
            {
                int first = active ? row == 0 ? 0x33 : 0x167 : restore;
                WritePair(column.X, 448 + 16 * row, first, active ? first + 1 : first);
            }
        }
    }

    private void Scan(Player player)
    {
        var position = player.Origin.RoundToFloor();
        var box = player.Hitbox - player.Origin + position;
        for (int i = columns.Length - 1; i >= 0; i--)
        {
            var column = columns[i];
            int x = column.X, y = column.Y + Origin.Y.Floor();
            OfferBubble(x, y);
            int top = y - column.HalfHeight, bottom = y + column.HalfHeight;
            if (box.Right < x - 16 || box.Left > x + 16 || box.Top > bottom || box.Bottom < top) continue;

            // $81:F5A4. Preserve both player fractions. The four pixels at
            // each vertical edge stop a downward fall without lifting X yet.
            player.GrantWhirlpoolJump();
            if (player.Velocity.Y > 0) player.Velocity = (player.Velocity.X, 0);
            int average = ((position.X.Floor() + player.LastOrigin.X.Floor()) & 0xFFFF) >> 1;
            int lift = box.Bottom >= top + 4 && box.Top <= bottom - 4 ? 1 : 0;
            player.Origin += (average - position.X.Floor(), -lift);
            return;
        }
    }

    private void OfferBubble(int x, int y)
    {
        if (quota == 0 || !X1WhirlpoolBubble.InRange(Engine.Camera, x, y, 64) || --retry != 0) return;
        retry = 15;
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES,
            NativeSlot + 1) is not int slot || !Engine.Entities.TryCreate<X1WhirlpoolBubble>(out var reference)) return;

        quota--;
        int dx = Engine.RNG.NextAccumulatorValue() & 7, dy = Engine.RNG.NextAccumulatorValue() & 63;
        var bubble = reference.Target;
        bubble.Controller = Engine.Entities.GetReferenceTo<X1WhirlpoolController>(this);
        bubble.NativeSlot = slot;
        bubble.Origin = (x - 16 + dx, y + dy);
        Engine.RetainX1SmallEffectPosition(bubble, slot);
        bubble.Spawn();
    }
}
