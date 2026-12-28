namespace XSharp.Engine.Entities.Objects;

/// <summary>Toxic Seahorse $02/00. One BG1 transfer animates both propellers.</summary>
public sealed class X3PropellerTransfer : Sprite
{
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
                    other != this && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other)))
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
        releasing = left is < 0xE00 or >= 0x1000;
        int? image = PlayerImage();
        bool bodyUpload = image.HasValue && image != previousImage;
        previousImage = image;
        int? page = clock.Advance(releasing || bodyUpload || Engine.Player is { WalkingOnly: true, Shooting: true });
        if (page.HasValue) Engine.UpdateX3Propellers(page.Value);
    }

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
internal struct X3PropellerClock
{
    private int cursor;
    private int? pending;

    internal int? Advance(bool busy)
    {
        var ready = pending;
        pending = null;
        if (busy) return ready;
        if (cursor == 0) pending = 0;
        cursor = cursor % 24 + 1;
        if (cursor % 4 == 0) pending = cursor / 4 % 6;
        return ready;
    }
}
