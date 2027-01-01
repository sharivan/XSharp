using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// The per-update selector owned by Sponge's native small-pool controller 0x19.
/// A low-memory import cannot reconstruct the upper-bank queue.
/// </summary>
public sealed partial class WeatherSelectionController : Entity, IX2WeatherSource, IX2LogicClockReceiver, IX2StormDisplay, IX2SkyDisplay
{
    private X2WeatherTransition transition = new();
    private byte initialCounter;
    private long initialFrame;
    [XSharp.Serialization.NotSerializable] private long? pickupFrame;
    private byte LogicCounter => unchecked((byte) (initialCounter + Engine.FrameCounter - initialFrame));
    private bool openingOwner;
    [XSharp.Serialization.NamedSnapshotOnly] private bool initialized;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Entity>? storm;
    [XSharp.Serialization.NamedSnapshotOnly] private byte rainPage, rainScroll;
    X2StormFrame? IX2StormDisplay.StormFrame => MovesAir
        ? new(rainScroll, transition.RainY, transition.RainPalette, transition.Phase == 6, rainPage) : null;

    X2SkyFrame? IX2SkyDisplay.SkyFrame => AppliedWeather.HasValue ? transition.Action switch
    {
        2 => new(false, transition.Wave, transition.Transition, false, 0),
        10 => new(true, transition.Wave, transition.RainPalette, transition.Phase == 6, rainScroll),
        _ => null
    } : null;

    public byte? AppliedWeather => transition.AppliedWeather;
    public bool MovesAir => transition.AppliedWeather != null && transition.Action == 8;
    public bool LightningBlocked => transition.LightningBlocked;
    public void RequestClimate(byte code) => transition.Request(code);

    private bool AcquireStorm()
    {
        var actor = IX2WeatherEffects.Find(this)?.RequestStormTransfer();
        if (actor == null) return false;
        storm = Engine.Entities.GetReferenceTo<Entity>(actor);
        return true;
    }

    private void ReleaseStorm()
    {
        if (storm?.Target is { Alive: true, MarkedToRemove: false } actor) actor.Kill();
        storm = null;
    }

    /// <summary>
    /// Supply PrepareAfterCamera or PrepareFromWeather before advancing this
    /// owner. Requires continuous ordinary low-band visits without external
    /// weather requests, the original active slot and matching pre-visit RAM.
    /// A low-memory import needs a region change to establish the refresh word.
    /// </summary>
    public X2WeatherQueueInput QueueForVisit(ReadOnlySpan<byte> lowRam)
    {
        if (!Alive || MarkedToRemove)
            throw new NotSupportedException("Expected a live X2 weather owner.");
        return transition.QueueForVisit(lowRam, CameraEventSlotAddress);
    }

    public void AlignLogicClock(byte counter)
    {
        initialCounter = counter;
        initialFrame = Engine.FrameCounter;
    }

    public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter)
    {
        AlignLogicClock(logicCounter);
        initialized = true;
        transition = X2WeatherTransition.Restore(lowRam);
        // The cached region is independent of both the next PRNG draw and
        // the queue code. Do not draw a candidate while importing a state.
        CandidateDefined = false;
        ushort owner = X2WeatherSlots.FindOwner(lowRam);
        openingOwner = owner != 0 && (!Engine.UseOriginalObjectSlots || CameraEventSlotAddress == owner);
        Region = CameraEventSlotAddress != 0 && CameraEventSlotAddress == owner
            ? lowRam[CameraEventSlotAddress + 16] : byte.MaxValue;
    }

    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    public override int ControllerPriority => 100;
    public byte Candidate
    {
        get; private set;
    }
    public byte Region { get; private set; } = byte.MaxValue;
    public bool CandidateDefined
    {
        get; private set;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
        transition = new();
        openingOwner = initialized = false;
        pickupFrame = null;
        storm = null;
        rainPage = rainScroll = 0;
        initialCounter = 0;
        initialFrame = Engine.FrameCounter;
        Candidate = 0;
        Region = byte.MaxValue;
        CandidateDefined = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        SelectWeather();
    }

    void IX2WeatherSource.AdvanceOpeningWeather()
    {
        if (openingOwner)
            SelectWeather();
    }

    void IX2WeatherSource.ObserveHeartTankPass(bool restricted)
    {
        if (pickupFrame == Engine.FrameCounter) return;
        if (restricted)
            transition.OmitVisit(LogicCounter);
        else
            SelectWeather();
        // Release can reach the ordinary caller in this same update.
        pickupFrame = Engine.FrameCounter;
    }

    // Recover the original selector $19 placement in the initial
    // ten-column scan. Subsequent markers do not reset a live owner.
    private (byte X, byte Y) InitialScroll()
    {
        static int Field(JsonElement row, string name) =>
            row.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.Number &&
            item.TryGetInt32(out int value) ? value : -1;
        if (Engine.CurrentLevelPackage is { NativeControllersEnabled: true } package &&
            package.Entries.TryGetValue("events/native.json", out var rows) && rows.ValueKind == JsonValueKind.Array)
        {
            var camera = Engine.Camera.EventScroll;
            int left = (camera.X.Floor() & ~31) - 32, top = camera.Y.Floor() - 32;
            foreach (var row in rows.EnumerateArray())
            {
                if (row.ValueKind != JsonValueKind.Object || Field(row, "type") != 1 || Field(row, "id") != 0x19)
                    continue;
                int x = Field(row, "x"), y = Field(row, "y");
                if ((uint)x < 8192 && (uint)y <= ushort.MaxValue &&
                    (uint)(x - left) < 320 && unchecked((ushort)(y - top)) < 288)
                    return (unchecked((byte)x), unchecked((byte)y));
            }
        }
        return (unchecked((byte)Origin.X.Floor()), unchecked((byte)Origin.Y.Floor()));
    }

    private void SelectWeather()
    {
        if (pickupFrame == Engine.FrameCounter) return;
        var player = Engine.Player;
        if (player == null || !player.Alive)
            return;
        if (!initialized)
        {
            if (Engine.CurrentStage == 2)
            {
                if (!IX2WeatherEffects.AdmitOwner(this)) return;
                var initial = InitialScroll();
                transition.SeedScroll(initial.X, initial.Y);
            }
            initialized = true;
        }
        // $07:F75D bypasses the candidate and budget during Giga Crush.
        if (player.GigaCrushing) return;
        CandidateDefined = X2WeatherSelection.TrySelect(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            Engine.RNG.NextValue, out byte candidate, out byte region);
        Candidate = candidate;
        Region = region;
        // The enemy pass submits the page before this small-pool pass.
        // A failed allocation or a pending request leaves the old page.
        if (storm?.Target is IX2StormTransfer { SubmittedPage: > 0 and <= 4 } transfer)
            rainPage = transfer.SubmittedPage;
        transition.Advance(region, candidate, LogicCounter, AcquireStorm, ReleaseStorm);
        if (AppliedWeather.HasValue && transition.DisplayBrightness < 15)
            Engine.LimitFrameBrightness(transition.DisplayBrightness);
        if (MovesAir || transition.Action == 10)
            rainScroll = unchecked((byte)((Engine.Camera.EventScroll.X.Floor() >> 1) + transition.RainX));
        // $07:F6CE performs this signed test after the owner's visit. A
        // map-only selector has no imported slot lifetime to retire.
        if (CameraEventSlotAddress != 0 && unchecked((short)(player.Origin.X.Floor() - 0x1780)) >= 0)
            Kill();
    }
}
