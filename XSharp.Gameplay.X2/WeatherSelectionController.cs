using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// The per-update selector owned by Sponge's native small-pool controller 0x19.
/// Candidate output is simulation state; weather effects and the native transition queue remain separate.
/// </summary>
public sealed class WeatherSelectionController : Entity
{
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
    }
}
