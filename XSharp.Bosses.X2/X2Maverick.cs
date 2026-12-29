using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;

namespace XSharp.Bosses.X2;

/// <summary>The fortress has no encounter door. A placement can share
/// its camera column with another room, but only one checkpoint admits it.</summary>
public abstract class X2Maverick : Boss, IX2RematchBoss
{
    public abstract byte RematchCheckpoint { get; }
    protected bool FortressRoom => Engine is { CurrentGame: OriginalGame.X2, CurrentStage: 12 };

    public override bool CanSpawnFromProximity() =>
        base.CanSpawnFromProximity() && (!FortressRoom || Engine.IsX2RematchRoom(RematchCheckpoint));

    // During a short transfer the enemy pass can start while the beam
    // is still visible. Individual controllers own their later waits.
    protected bool AwaitFortressAdmission()
    {
        if (!FortressRoom || Engine.Boss == this) return false;
        if (!Engine.IsX2RematchRoom(RematchCheckpoint) || Engine.Player is not
            { Alive: true, Dying: false, CrossingBossDoor: false, NoClip: false } player || player.Health <= 0)
            return true;
        return !TryBeginPlacedEncounter(rematch: true);
    }

    protected override void OnDeath()
    {
        if (FortressRoom) X2BossRoom.CancelEntry(this);
        base.OnDeath();
    }
}
