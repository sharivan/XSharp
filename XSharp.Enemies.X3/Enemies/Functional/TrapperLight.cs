using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $01:FB67. Only the scanner follows its parent state. The alarm
/// leaves independent light segments and an endpoint flash at fixed positions.</summary>
public sealed class TrapperLight : Sprite
{
    public enum Kind { Scanner, Segment, Flash }
    public Kind Part { get; private set; }
    // $01:FBF4 clears both priority bits on role 4. Its dark endpoint
    // belongs below the floor. The scanner and beam retain the sensor row.
    public override byte? OriginalObjectPriority => Part == Kind.Flash ? (byte)0 : (byte)2;
    public override byte? OriginalObjectPalette => Trapper.SensorPalette;
    // $01:FCCE parks the closed scanner on list $0C until $01:FD2C.
    protected override byte? OriginalObjectQueue => Part switch
    {
        Kind.Flash => 2,
        Kind.Scanner when previousAction == 0x12 => 12,
        _ => 4
    };
    // $00:DA16 scans the small slots in ascending order after the body
    // pass. A later segment can occupy an earlier slot in the same list.
    private int slotIndex;
    public override int ControllerPriority => 1000 + slotIndex;
    public int Lifetime { get; private set; }
    public bool Retiring { get; private set; }
    public int AnimationTicks => script.Remaining;
    public ushort AnimationAddress => script.ScriptAddress;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    private EntityReference<Trapper> owner;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<TrapperLight> endpoint;
    private int rangeIndex, previousAction;
    private long initializedFrame;
    private NativeSpriteAnimation script = new();

    [Precache]
    internal static void Precache() { }

    internal static bool Emit(Trapper source, Kind kind)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        TrapperLight light = Engine.Entities.Create<TrapperLight>();
        SnesObjectSlot slot = default;
        if (pool != null && !pool.TryReserveUntilDeath(light, out slot))
            throw new InvalidOperationException("Trapper effect slot changed during allocation.");
        light.slotIndex = slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32;
        light.Part = kind;
        light.rangeIndex = (8 - source.AlarmDuration) / 2;
        light.Layer = source.Layer;
        light.UpsideDown = source.UpsideDown;
        if (kind == Kind.Scanner)
            light.owner = Engine.Entities.GetReferenceTo(source);

        // $06:DB10..DBA6. Each row adds 16 vertical pixels and between
        // -8 and +8 horizontal pixels. The flash uses the final row's X.
        int row = kind == Kind.Segment ? source.AlarmSteps : source.AlarmDuration - 1;
        if (kind == Kind.Flash)
            source.Endpoint = Engine.Entities.GetReferenceTo(light);
        else if (kind == Kind.Segment && row == source.AlarmDuration - 1)
            light.endpoint = source.Endpoint;
        int dx = kind == Kind.Scanner ? 0 : row * (16 - source.ScanAngle) * 4;
        int dy = kind switch { Kind.Scanner => 55, Kind.Segment => 8 + row * 16, _ => source.DetectionRange };
        light.Origin = slot.ApplyFractions(source.Origin + (dx, source.UpsideDown ? -dy : dy));
        light.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Trapper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = Visible = Retiring = false;
        initializedFrame = Engine.FrameCounter;
        Direction = DefaultDirection;
        previousAction = 0;
        Lifetime = Part switch { Kind.Segment => 32, Kind.Flash => 48, _ => 0 };
        SetScript(Part switch { Kind.Scanner => 13 + rangeIndex, Kind.Segment => 2, _ => 3 });
        SetCurrentAnimationByName("Original", script.Frame);
    }

    private void SetScript(int selector)
    {
        var data = Trapper.Data.Art.OriginalAnimation;
        script.Set(data.Table, selector, data.Read);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (Retiring) { Kill(); return; }
        bool advance = Part == Kind.Segment;
        Visible = true;
        if (Part == Kind.Scanner)
        {
            if (owner.Target is not { Alive: true, MarkedToRemove: false, Retiring: false } sensor)
            {
                Visible = false;
                Retiring = true;
                return;
            }
            UpdateScanner(sensor);
            advance = sensor.ActionCode != 0x0E;
            byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
            Visible = sensor.ActionCode != 0x12 && (clock & 1) != 0;
        }
        else if (--Lifetime == 0)
            Retiring = true;

        // The effect pass sees the camera after scrolling ($02:D636).
        if (Visible && Engine.Camera is { } camera)
        {
            int x = Origin.X.Floor() - camera.Left.Floor(), y = Origin.Y.Floor() - camera.Top.Floor();
            Visible = x >= -32 && x < camera.Width + 32 && y >= -32 && y < camera.Height + 32;
        }
        if (advance)
        {
            var data = Trapper.Data.Art.OriginalAnimation;
            script.Advance(data.Table & 0xFF0000, data.Read);
            SetCurrentAnimationByName("Original", script.Frame);
        }
    }

    // $01:FCB5 switches scripts only on a parent state change. The
    // inward/outward turns share the same frames mirrored horizontally.
    private void UpdateScanner(Trapper sensor)
    {
        int action = sensor.ActionCode;
        if (action == previousAction) return;
        previousAction = action;
        if (action == 0x12)
        {
            Direction = DefaultDirection;
            return;
        }
        if (action == 8 || action == 0x0E)
            Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        if (action == 0x10)
        {
            // $06:DBA7 holds the angle at the moment of detection.
            SetScript(System.Math.Abs(sensor.ScanAngle - 16) switch
            {
                0 => 13 + rangeIndex,
                1 => 16 + rangeIndex,
                _ => 5 + rangeIndex * 3
            });
        }
        else if (action is 0 or 0x0E)
            SetScript(13 + rangeIndex);
        else
            SetScript(4 + 3 * rangeIndex + (action / 2 - 1) % 3);
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // OBJ selection precedes BG priority. The opaque queue-2 flash
        // wins over queue 4 on half of the final 16x16 segment, even
        // where low BG1 subsequently hides that flash. No flash means
        // no mask. Flipped sensors use the same region before the flip.
        if (Part == Kind.Segment &&
            endpoint?.Target is { Part: Kind.Flash, Alive: true, MarkedToRemove: false,
                Visible: true, InvisibleOnNextFrame: false } flash &&
            flash.PixelOrigin == PixelOrigin + (0, UpsideDown ? -8 : 8))
        {
            animation.RenderRegion(target, new Box(0, 0, 16, 8));
            return;
        }

        base.RenderAnimation(target, animation);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
