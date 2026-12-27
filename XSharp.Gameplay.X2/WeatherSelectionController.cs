using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// The per-update selector owned by Sponge's native small-pool controller 0x19.
/// Only the reviewed low-band transitions publish applied weather.
/// </summary>
public sealed partial class WeatherSelectionController : Entity, IX2WeatherSource, IX2LogicClockReceiver
{
    private X2WeatherTransition transition = new();
    private byte initialCounter;
    private long initialFrame;
    public byte? AppliedWeather => transition.AppliedWeather;

    public void AlignLogicClock(byte counter)
    {
        initialCounter = counter;
        initialFrame = Engine.FrameCounter;
    }

    public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter)
    {
        AlignLogicClock(logicCounter);
        transition = X2WeatherTransition.Restore(lowRam);
        // The cached region is independent of both the next PRNG draw and
        // the queue code. Do not draw a candidate while importing a state.
        CandidateDefined = false;
        Region = CameraEventSlotAddress != 0 && CameraEventSlotAddress == X2WeatherSlots.FindOwner(lowRam)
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
        initialCounter = 0;
        initialFrame = Engine.FrameCounter;
        Candidate = 0;
        Region = byte.MaxValue;
        CandidateDefined = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        if (player == null || !player.Alive)
            return;
        CandidateDefined = X2WeatherSelection.TrySelect(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            Engine.RNG.NextValue, out byte candidate, out byte region);
        Candidate = candidate;
        Region = region;
        byte counter = unchecked((byte) (initialCounter + Engine.FrameCounter - initialFrame));
        transition.Advance(region, candidate, counter);
        // $07:F6CE performs this signed test after the owner's visit. A
        // map-only selector has no imported slot lifetime to retire.
        if (CameraEventSlotAddress != 0 && unchecked((short)(player.Origin.X.Floor() - 0x1780)) >= 0)
            Kill();
    }
}
