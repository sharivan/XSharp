using XSharp.Serialization;

namespace XSharp.Engine.Entities.Enemies.Bosses;

public abstract partial class Boss
{
    [NamedSnapshotOnly] internal byte RematchPad;
    protected bool InDopplerRematch => RematchPad != 0;

    protected override bool OnPreThink() =>
        (!InDopplerRematch || Engine.AdmitDopplerBoss(this)) && base.OnPreThink();
}

// Markers in the same camera band are evaluated in their native order.
// A mismatched marker has no HUD, body, collision or victory callback.
public sealed class DopplerRejectedCandidate : Enemy
{
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = CheckTouchingEntities = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected override void OnThink()
    {
        Unplace();
        Kill();
    }
}
