using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// The per-update selector owned by Sponge's native small-pool controller 0x19.
/// Only the reviewed low-band transitions publish applied weather.
/// </summary>
public sealed class WeatherSelectionController : Entity, IX2WeatherSource
{
    private X2WeatherTransition transition = new();
    private byte initialCounter;
    private long initialFrame;
    public byte? AppliedWeather => transition.AppliedWeather;

    public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter)
    {
        initialCounter = logicCounter;
        initialFrame = Engine.FrameCounter;
        transition = X2WeatherTransition.Restore(lowRam);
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
    }
}
