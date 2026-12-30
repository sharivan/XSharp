using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Bosses.X2;

/// <summary>The fortress has no encounter door. A placement can share
/// its camera column with another room, but only one checkpoint admits it.</summary>
public abstract class X2Maverick : Boss, IX2RematchBoss, IPlayerControlSource, IPlayerPoseEffect
{
    [XSharp.Serialization.NamedSnapshotOnly] private X2PlayerWaitControl? rematchWait;

    // Each body consumes its pending hit and emits the accepted impact
    // from its own action pass. The weapon notification precedes that pass.
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private bool ControlsArrival(Player player) =>
        FortressRoom && Engine.Boss == this && Engine.BossIntroducing && player.InputLocked &&
        player == Engine.Player && player.Alive && !player.Dying &&
        !player.NoClip && !player.IsCaptured && !player.Teleporting && player.Health > 0;

    bool IPlayerControlSource.ControlsPlayer(Player player) => ControlsArrival(player);

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player) =>
        X2PlayerWaitAdapter.Advance(player, rematchWait ??= new());

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player) =>
        rematchWait != null && ControlsArrival(player) ? X2PlayerWaitAdapter.SelectPose(Engine, rematchWait) : null;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        rematchWait = null;
    }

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
