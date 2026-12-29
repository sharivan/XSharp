using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

namespace XSharp.Enemies.X3;

// $3F:E1C9 with the normal palette task at $00:96F6. The visible
// destruction ends before the actor releases its room and slot.
[XSharp.Serialization.Serializable]
internal sealed class X3RoomDefeat
{
    private NativeMusicFadeControl fade;
    private X3PlayerWaitControl wait;
    private EntityReference<Player> lockedPlayer;
    private static BaseEngine Engine => Entity.Engine;

    internal float MusicGain => fade?.Gain ?? 1;
    internal void AdvanceAudioFrame() => fade?.Advance();
    internal static int? PaletteTick(int nextVisit) =>
        nextVisit > Schedule.PaletteVisit ? nextVisit - 1 - Schedule.PaletteVisit : null;

    internal void Update(Sprite owner, int visit, Sprite fixedActor = null)
    {
        // $3F:E1E5 masks the ordinary object pools and submits $F6/$03.
        // $3F:E2BA restores them after 60 visits and requests action $1E.
        if (visit == Schedule.WorkerVisit)
        {
            fade = new();
            fade.Submit(0xF6, 3);
            if (Engine.Player is { } player && player.TryLockSceneInput(owner))
                lockedPlayer = Engine.Entities.GetReferenceTo(player);
            // The active $0CC8 record stays in the fixed dispatch.
            if (fixedActor == null) Engine.FreezeSprites(60, owner);
            else Engine.FreezeSprites(60, owner, fixedActor);
        }
        else if (visit == Schedule.PaletteVisit - 1 && lockedPlayer?.Target != null)
        {
            wait = new();
        }
    }

    internal bool ControlsPlayer(Player player) => wait?.Active == true && lockedPlayer?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false };
    internal PlayerControlFrame AdvancePlayerControl(Player player) => wait.AdvancePlayer(player);

    internal void Release(Sprite owner, byte? returnTrack = null)
    {
        if (fade != null && wait == null)
            Engine.CancelTimedSpriteFreezeFor(owner, 60);
        if (returnTrack.HasValue && fade != null)
            Engine.ResumeStageMusic(OriginalGame.X3, returnTrack.Value);
        lockedPlayer?.Target?.ReleaseSceneInput(owner);
        lockedPlayer = null;
        fade = null;
        wait = null;
    }

    internal static readonly X3DefeatSchedule Schedule = new(1 + 30 + 1);
    internal enum Step { Active, Hide, Done }

    internal static Step Advance(ref int defeatTick, ref int nextBurst, out int radius)
    {
        int visit = defeatTick++;
        // Phases three and four share a row at $06:B799.
        radius = Schedule.NextBurst(visit, ref nextBurst) is byte phase
            ? 8 * (1 + System.Math.Min(3, (int)phase)) : 0;
        if (visit == Schedule.HideVisit) return Step.Hide;
        if (visit < Schedule.DoneVisit) return Step.Active;
        defeatTick = -1;
        return Step.Done;
    }
}
