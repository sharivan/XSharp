using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>The stage-seven boss switches to mode two when the room is ready.</summary>
public interface IX2OstrichArena
{
    bool InterleaveMaps { get; }
}

/// <summary>Scenes $28 and $2F. The road, shaft and retry have separate placements
/// but share one horizontal scroll program.</summary>
internal sealed class X2OstrichBands : Entity, IX2CameraEffectPlacement, IBackgroundScrollSource, IMovieActorState
{
    public bool Road { get; set; }
    internal bool Initialized { get; private set; }
    internal bool Published { get; private set; }
    internal bool SecondBuffer { get; private set; }
    internal int CameraX { get; private set; }
    // A type-two marker owns the short blank interval while the map
    // rises. Its enable bit and the list builder advance independently.
    public bool ControlsBackground => Published && Engine.HasOstrichBands &&
        !Engine.Entities.OfType<BackgroundFollow>().Any(other => other.Alive && !other.MarkedToRemove &&
            other.ControlsBackground && !other.BackgroundVisible && !Engine.IsInterfaceEntity(other));
    public bool UpperBackgroundOverTerrain => Engine.Boss is IX2OstrichArena { InterleaveMaps: true };
    public bool RepeatHorizontally => true;
    public int? RepeatingSceneRow => 1;
    public Vector BackgroundCameraPosition => new(0, 256);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = Road ? 0x28 : 0x2F, phase = Initialized ? 2 : 0,
        published = Published, cameraX = CameraX, nextBuffer = SecondBuffer ? 1 : 0,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    internal static void PlaceNative(BaseEngine engine, LevelPackage package)
    {
        static int Field(JsonElement row, string name) =>
            row.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.Number &&
            item.TryGetInt32(out int value) ? value : -1;

        int ordinal = 0;
        foreach (var row in package.Entries["events/native.json"].EnumerateArray())
        {
            int index = ordinal++;
            if (row.ValueKind != JsonValueKind.Object || Field(row, "index") != index ||
                Field(row, "type") != 1 || Field(row, "id") is not (0x28 or 0x2F) ||
                Field(row, "subtype") != 0 || Field(row, "match") != 0) continue;
            int x = Field(row, "x"), y = Field(row, "y");
            if ((uint)x > 0x1FFF || (uint)y > ushort.MaxValue) continue;
            engine.Entities.Create<X2OstrichBands>(new { Origin = new Vector(x, y), Road = Field(row, "id") == 0x28 }).Target.Place();
        }
    }

    // $03:F3BB builds seven forward rows then five in reverse order.
    // The last one-line write persists after the table terminates.
    internal const int Count = 12;
    internal static int Top(int band)
    {
        System.ReadOnlySpan<byte> tops = [0, 20, 32, 40, 48, 56, 64, 88, 96, 104, 120, 144, Consts.SCREEN_HEIGHT];
        return tops[band];
    }

    internal int Left(int band) => ShakenLeft(band, 0);

    internal int ShakenLeft(int band, int shake)
    {
        int shift = band < 7 ? band + 2 : Count - band;
        return ((CameraX + shake) & 0xFFFF) >> shift;
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Initialized = Published = SecondBuffer = false;
        CameraX = 0;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 7)
        {
            Kill();
            return;
        }
        if (Engine.FreezingSprites || Engine.Paused) return;
        if (!Initialized)
        {
            // $08:DEB4 counts occupied peers by selector only. A later
            // duplicate cannot dislodge the admitted owner.
            if (Engine.Entities.OfType<X2OstrichBands>().Any(other => other != this && other.Road == Road &&
                (other.Alive || other.Spawning) && !other.MarkedToRemove && !Engine.IsInterfaceEntity(other)))
            {
                RetireForProximity();
                return;
            }
            Initialized = true;
            return;
        }
        if (Engine.Camera == null) return;
        // $03:F372 builds the road table even when $08DF disables
        // transfer. The slot is released only on climbing out of the road.
        var player = Engine.Player;
        if (Road && (player == null || !player.Alive)) return;
        if (Road && player.PixelOrigin.Y < 0x480)
        {
            Published = false;
            RetireForProximity();
            return;
        }
        CameraX = Engine.Camera.Left.Floor() & 0xFFFF;
        Published = !Road || player.PixelOrigin.X >= 0x630 && player.PixelOrigin.X < 0x16B0;
        SecondBuffer = !SecondBuffer;
    }
}
