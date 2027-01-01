namespace XSharp.Engine.Entities.Objects;

/// <summary>X3 actor $02. A single transfer serves all maps sharing the
/// affected tile range. Duplicate suppression is local to the subtype.</summary>
public sealed class X3PropellerTransfer : Sprite
{
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte Program { get; internal set; }
    private bool initialized;
    private bool releasing;
    private X3PropellerClock clock;
    private int? previousImage;

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Static = Invincible = true;
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        initialized = releasing = false;
        clock = default;
        previousImage = null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (!initialized)
        {
            // $07:84FB scans all occupied slots, including a pending exit.
            foreach (var entity in Engine.Entities)
                if (entity is X3PropellerTransfer { Alive: true, MarkedToRemove: false } other &&
                    other != this && Program == other.Program && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other)))
                {
                    Kill();
                    return;
                }
            previousImage = PlayerImage();
            initialized = true;
            return;
        }
        if (releasing)
        {
            Kill();
            return;
        }

        int left = Engine.Camera.LeftTop.X.Floor();
        releasing = !InCameraWindow(Program, left);
        if (Program is 5 or 6)
        {
            // $07:8567 defers subtype zero alone. An outstanding page
            // is committed before even the exit test of the next visit.
            int? ready = Program == 5 ? clock.Advance(releasing, 6, 3) : clock.Advance(releasing, 12, 8);
            if (ready.HasValue) Engine.UpdateDopplerTiles(Program, ready.Value);
            return;
        }
        int? image = PlayerImage();
        bool bodyUpload = image.HasValue && image != previousImage;
        previousImage = image;
        int? page = clock.Advance(releasing || bodyUpload || Engine.Player is { WalkingOnly: true, Shooting: true });
        if (page.HasValue) Engine.UpdateX3Propellers(page.Value);
    }

    internal static bool InCameraWindow(byte program, int x) => program switch
    {
        0 => x is >= 0xE00 and < 0x1000,
        5 => x is >= 0x600 and < 0xB00,
        6 => x is >= 0x100 and < 0x800,
        _ => false
    };

    // The player submits before $07:8567. A body change uses VRAM $6000.
    // A walking shot can also submit its arm at $6300 on a held body pose.
    // The port has no global byte counter for unrelated DMA producers.
    private static int? PlayerImage()
    {
        var player = Engine.Player;
        if (player?.CurrentAnimation is not { } animation) return null;
        if (player.TryGetNativeArmorPose(out var pose))
            return pose.Upward ? 256 + pose.Image : pose.Image;
        if (player.HorizontalDashPresentation is { } dash) return dash.Image;
        if (player.X3StandingShotPresentation is { } shot) return shot.Image;
        if (player.AirPresentation is { } air) return air.Image;
        var sequence = animation.SpriteSheet?.GetFrameSequence(animation.FrameSequenceName);
        int frame = player.WalkingPresentationIndex ?? animation.CurrentFrame;
        return sequence != null && (uint)frame < sequence.Count ? 512 + sequence[frame].Index : null;
    }
}

// $05:DB49 starts at duration four. The queue consumer runs before
// the next actor sweep. Busy visits can show an already submitted page
// even when they must leave the script cursor alone.
[XSharp.Serialization.Serializable]
internal struct X3PropellerClock
{
    private int cursor;
    private int? pending;

    internal int? Advance(bool busy, int duration = 4, int pageCount = 6)
    {
        var ready = pending;
        pending = null;
        if (busy) return ready;
        if (cursor == 0) pending = 0;
        cursor = cursor % (duration * pageCount) + 1;
        if (cursor % duration == 0) pending = cursor / duration % pageCount;
        return ready;
    }
}
