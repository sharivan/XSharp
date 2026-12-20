using System;
using XSharp.Engine.Demos;
using XSharp.Engine.Timing;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Fixed-color subtraction on foreground tiles and high OBJ palettes.
/// The camera's left edge determines the distance to either light source.</summary>
[Entity("env_highway_light")]
public sealed class HighwayLight : LogicalEntity
{
    private string anchors;

    /// <summary>Increasing horizontal scroll positions, in pixels, separated by spaces.</summary>
    [Property]
    public string Anchors
    {
        get => anchors;
        set
        {
            Control.SetAnchors(value);
            anchors = value;
        }
    }

    public X1HighwayColor Control { get; } = new();
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        if (!Engine.IsInterfaceEntity(this) && Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1 && Engine.CurrentLevel == 0)
            ReserveController(CameraEventSpawner.IntroEventSlots(Engine));
    }

    private bool awaitingReady;
    private SnesObjectPoolController MarkerPool => SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31);

    internal void ReserveController(SnesObjectPoolController events)
    {
        if (!awaitingReady && CameraEventSlotAddress == 0 && events.TryReserveUntilDeath(this, out var slot))
            CameraEventSlotAddress = slot.Address;
    }

    internal void RestoreIntro(ReadOnlySpan<byte> ram, X1StageOpening? opening)
    {
        Control.Reset();
        bool restored = Control.RestoreFromSlots(ram.Slice(0x1D08, 0x100));
        if (!Engine.UseOriginalObjectSlots)
            return;

        // Rewind the resident controller of the warmed-up level before restoring
        // the event bank. A mid-stage state can place the light in any free slot.
        awaitingReady = opening.HasValue && !restored;
        var events = CameraEventSpawner.IntroEventSlots(Engine);
        if (events.Pool.TryGetOwnedSlot(Index, out _))
            events.ReleaseSlot(this, Origin);
        if (CameraEventSlotAddress is >= 0x1928 and < 0x1D08)
            MarkerPool.ReleaseSlot(this, (128, 368));
        if (restored)
        {
            for (ushort address = 0x1D08; address < 0x1E08; address += 16)
            {
                var record = ram.Slice(address, 16);
                if (record[0] != 1 || record[10] != 0x11)
                    continue;
                if (!events.TryRestoreUntilDeath(this, address, record))
                    throw new System.IO.InvalidDataException("The imported highway light slot already has an owner.");
                return;
            }
        }
        if (opening is { } task)
            AdvanceOpening(task);
        else
            ReserveController(events);
    }

    internal void AdvanceOpening(X1StageOpening opening)
    {
        if (!awaitingReady)
            return;
        if (opening.Initialized || opening.Remaining == 0)
        {
            EndOpening();
            return;
        }
        if (!opening.HasHighwayMarker || CameraEventSlotAddress != 0)
            return;

        // $85:82E2, first event in the Intro list. The marker temporarily
        // competes with small effects, not camera locks or splitters.
        var effects = MarkerPool;
        if (!effects.TryReserveUntilDeath(this, out var slot))
            return;
        CameraEventSlotAddress = slot.Address;
        effects.Pool.WriteRetainedWord(Index, 5, 128);
        effects.Pool.WriteRetainedWord(Index, 8, 368);
        effects.Pool.WriteRetainedByte(Index, 10, 0x19);
        effects.Pool.WriteRetainedWord(Index, 12, 0xFA02);
    }

    internal void EndOpening()
    {
        if (!awaitingReady)
            return;
        awaitingReady = false;
        // $82:F0D9 changes the marker type before $82:8398 frees it.
        if (CameraEventSlotAddress != 0)
        {
            var effects = MarkerPool;
            effects.Pool.WriteRetainedByte(Index, 10, 0x11);
            effects.ReleaseSlot(this, (128, 368));
        }
        ReserveController(CameraEventSpawner.IntroEventSlots(Engine));
    }

    protected override void OnThink()
    {
        base.OnThink();
        // The player slot exists with zero HP before the spawn pass. That
        // placeholder must not permanently switch the controller to death mode.
        if (Enabled && Engine.Camera != null && Engine.Player is { Alive: true } player)
            Control.Advance(Engine.Camera.Left.Floor(), player.Dying || player.Health <= 0, player.X1LogicPhase);
    }
}
