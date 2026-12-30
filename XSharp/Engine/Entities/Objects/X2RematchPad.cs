using System;
using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Type 1 ID $40 gets one opportunity in the effect pass to
/// allocate the larger type 0 ID $0D. The child is visited independently.</summary>
internal sealed class X2RematchMarker : Entity, IX2CameraEffectPlacement, IMovieActorState
{
    public byte Selector { get; set; }

    [Precache]
    internal static void Precache()
    {
        Players.X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<X2RematchPad>();
        Engine.PrecacheEntityAssets<X2RematchFlash>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x40, subtype = Selector,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites) return;
        // $2A:F185 tests the completion mask before trying $00:DA7D.
        if (!X2RematchPad.Enabled(Selector, Engine.X2RematchMask))
        {
            if (X2RematchPad.IsSelector(Selector)) ClosePanel();
        }
        else if (SnesObjectPoolController.TryGetEffectPool(Engine, 0x1518, 48, 16, out var objects))
        {
            var pad = Engine.Entities.Create<X2RematchPad>(new { Origin = PixelOrigin }).Target;
            pad.Selector = Selector;
            pad.Spawn();
            if (objects != null)
            {
                var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
                if (slots.TryReserveUntilDeath(pad, out var slot))
                {
                    pad.CameraEventSlotAddress = slot.Address;
                    pad.Origin = slot.ApplyFractions(PixelOrigin);
                }
                else pad.Kill();
            }
        }
        Kill();
    }

    // $2A:F19F calls the relative foreground edit with selector three.
    // Resolve all three vertical strips before touching a custom arena.
    private void ClosePanel()
    {
        var layout = Engine.World?.ForegroundLayout;
        if (layout == null || Engine.CurrentLevelPackage?.NativeControllersEnabled == false) return;
        ReadOnlySpan<int> open = [26, 27, 28, 29, 30, 31, 45, 46, 47, 61, 62, 63, 61, 62, 63, 77, 78, 79];
        ReadOnlySpan<int> closed = [26, 27, 28, 29, 75, 76, 90, 91, 92, 0, 0, 0, 0, 0, 0, 93, 94, 95];
        Vector Cell(int i) => PixelOrigin + ((i % 3 - 1) * 16, (i / 3 - 3) * 16);
        var maps = new Map[closed.Length];
        try
        {
            for (int i = 0; i < open.Length; i++)
            {
                if (!layout.BoundingBox.Contains(Cell(i)) ||
                    layout.GetMapFrom(Cell(i)) != Engine.ResolveLevelMap("ForegroundTilemap", open[i])) return;
                maps[i] = Engine.ResolveLevelMap("ForegroundTilemap", closed[i]);
            }
        }
        catch (ArgumentOutOfRangeException) { return; }
        for (int column = 0; column < 3; column++)
            for (int i = column; i < maps.Length; i += 3)
                layout.SetMapLocal(Cell(i), maps[i]);
    }
}

/// <summary>$2A:F02D. The first update sets up the receiver. Contact and
/// the floor test run on different visits, before the two shaking phases.</summary>
internal sealed class X2RematchPad : Entity, IRoomTransferSource, IMovieActorState
{
    internal enum Phase : byte { Idle, Floor = 2, Increasing = 4, Countdown = 6, Queued = 8 }
    private bool initialized;
    private Phase phase;
    private byte timer;
    private Box savedBounds;
    private bool savedVisibility;
    [XSharp.Serialization.NamedSnapshotOnly] private bool checkSupport;

    public byte Selector { get; set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 100 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1518) / 48);
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => new(-2, -20, 4, 40);
    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "stage", dispatch = 0x0D, subtype = Selector, initialized, phase = (byte)phase, timer,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    internal static bool IsSelector(byte value) => value is >= 1 and <= 9;

    // $06:E698. The entrance uses a combined mask. The other eight
    // destinations each have a single bit in $1FD9.
    internal static byte Mask(byte selector) => selector switch
    {
        1 => 0x14,
        >= 2 and <= 9 => (byte)(1 << (selector - 2)),
        _ => 0
    };

    internal static bool Enabled(byte selector, byte completed) =>
        IsSelector(selector) && (Mask(selector) & completed) == 0;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        initialized = false;
        phase = Phase.Idle;
        timer = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites) return;
        if (!initialized)
        {
            initialized = true;
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false, MarkedToRemove: false } || player.Health <= 0)
        {
            Cancel(player);
            return;
        }

        switch (phase)
        {
            case Phase.Idle:
                if (!Enabled(Selector, Engine.X2RematchMask) || player.MountedVehicle != null ||
                    player.PlayerSpawning || !X2BusterControl.Intersects(Hitbox, player.Hitbox) ||
                    !player.TryLockSceneInput(this)) return;
                // $2A:F04A copies just the two integer words. Normal
                // vertical integration remains active until floor contact.
                checkSupport = player.HasFloorContact;
                player.Origin += PixelOrigin - player.PixelOrigin;
                player.Velocity = (0, player.Velocity.Y);
                savedVisibility = player.Visible;
                phase = Phase.Floor;
                return;
            case Phase.Floor:
                // $08:CDE4..CDF9 retains the six-pixel support probe for
                // grounded entries. $08:D261 corrects Y after the wait
                // selects its air pose. The pad sees contact next visit.
                if (checkSupport)
                {
                    checkSupport = false;
                    if (!player.HasFloorContact)
                    {
                        player.TryMoveContactFloor(6, sprite: false);
                        return;
                    }
                }
                if (!player.HasFloorContact) return;
                player.BeginEncounterHold(this);
                if (!player.IsEncounterHeldBy(this))
                {
                    Cancel(player);
                    return;
                }
                savedBounds = Engine.CameraConstraintsBox;
                SetHorizontal(new Box(Engine.Camera.Left, savedBounds.Top, Engine.Camera.Width, savedBounds.Height));
                phase = Phase.Increasing;
                return;
            case Phase.Increasing:
                if (++timer == 24)
                {
                    // The hiding visit keeps the preceding X. The first
                    // displacement of 24 belongs to the next visit.
                    phase = Phase.Countdown;
                    player.Visible = false;
                    X2RematchFlash.Emit(Engine);
                }
                else Displace(player, timer);
                return;
            case Phase.Countdown:
                if (--timer > 0) Displace(player, 24);
                else if (Engine.RequestRoomTransfer(this)) phase = Phase.Queued;
                else Cancel(player);
                return;
        }
    }

    private void Displace(Player player, int amplitude)
    {
        int dx = (ILogicClockSource.GetTick(this) & 1) == 0 ? amplitude : -amplitude;
        player.Origin += (PixelOrigin.X + dx - player.PixelOrigin.X, 0);
    }

    private void SetHorizontal(Box target)
    {
        foreach (var actor in Engine.Entities)
            if (actor is NativeCameraBoundsController { Alive: true, MarkedToRemove: false } bounds)
            {
                var previous = bounds.RequestedBounds;
                var limits = new Box(target.Left, previous.MinY, target.Width, previous.MaxY - previous.MinY + Engine.Camera.Height);
                if (bounds.TrySetSceneBounds(limits, out var old))
                {
                    if (phase == Phase.Floor) savedBounds = old;
                    return;
                }
            }
        Engine.CameraConstraintsBox = target;
    }

    private void Cancel(Player player)
    {
        if (phase == Phase.Idle) return;
        if (player != null)
        {
            player.Visible = savedVisibility;
            player.EndEncounterHold(this);
            player.ReleaseSceneInput(this);
        }
        if (phase != Phase.Floor && Engine.Camera != null) SetHorizontal(savedBounds);
        phase = Phase.Idle;
        timer = 0;
    }

    protected override void OnDeath()
    {
        if (!Engine.ReloadingRoom) Cancel(Engine.Player);
        base.OnDeath();
    }

    public void Complete()
    {
        if (phase != Phase.Queued) return;
        if (!Enabled(Selector, Engine.X2RematchMask) || !Engine.TryReloadRoom(Selector))
            Cancel(Engine.Player);
    }
}
