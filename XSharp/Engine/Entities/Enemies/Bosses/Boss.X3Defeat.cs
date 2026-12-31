using XSharp.Engine.Content;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Enemies.Bosses;

/// <summary>A room controller running the X3 palette task independently of the stage boss.</summary>
public interface IX3RoomDefeatSource
{
    int? DefeatPaletteTick { get; }
}

/// <summary>
/// X3 $3F:E1C9. Visits are relative to the caller entering defeat.
/// A caller that already counted down and invokes the worker now uses visit zero.
/// </summary>
public readonly record struct X3DefeatSchedule(int WorkerVisit, int ExitDelay = 1, bool ExitFromHide = false)
{
    // $3F:E1E5 prepares the hold, $E1FA decrements it on the next 60
    // visits, then $E214 starts task $00:96F6 on a separate dispatch.
    public int PaletteVisit => WorkerVisit + 60 + 1;
    public int HideVisit => PaletteVisit + 488 + 1;
    public int DoneVisit => HideVisit + 32 + 60;
    public int ExitVisit => (ExitFromHide ? HideVisit : DoneVisit) + ExitDelay;

    internal byte Phase(int visit) => X2DefeatPalette.Status(visit - PaletteVisit - 1);

    public byte? NextBurst(int visit, ref int delay)
    {
        // $3F:E34A polls the task *before* its next update. On expiry
        // $3F:E352 reloads the delay from $06:B7C1 using the current phase.
        return DefeatBurstClock.Poll(visit - PaletteVisit - 1, ref delay, [16, 14, 12, 10, 10]);
    }
}

public abstract partial class Boss
{
    internal bool UsesX3Defeat => !UseX1DefeatSequence && SoundGame == OriginalGame.X3;

    // $03:D5A3, $13:E39A/E9B7/F0AE and $3F:EB02 tail-call $02:E0BA.
    // The first decrement is on the following visit. A zero on entry
    // passes through $02:E0EE, and negative +$34 selects the final caller.
    protected internal virtual X3DefeatSchedule X3Defeat => new(1 + 60 + 1);
    protected internal virtual bool X3DefeatReleaseFrame =>
        X3Defeat.ExitFromHide && ExplodingFrameCounter == X3Defeat.ExitVisit;
    protected internal virtual bool X3DefeatEffectColors => X3DefeatPaletteTick >= 0;
    protected internal virtual bool ForceX3BurstForeground => false;
    [XSharp.Serialization.NamedSnapshotOnly] private int x3BurstDelay;
    internal int X3DefeatPaletteTick => ExplodingFrameCounter - X3Defeat.PaletteVisit;
    private bool X3DefeatFinished => ExplodingFrameCounter + 1 >= X3Defeat.ExitVisit;
    private bool HideX3DefeatBody => ExplodingFrameCounter >= X3Defeat.HideVisit;
    protected bool X3DefeatBackgroundVisible => !HideX3DefeatBody && (ExplodingFrameCounter & 1) == 0;

    private void ResetX3Defeat() => x3BurstDelay = 1;

    private void BeginX3Dying() => Explode();

    private void StartX3Defeat()
    {
        ResetX3Defeat();
        // $02:E0DE restores the saved body attributes. The damage flash
        // and the former attack must not continue through the hold.
        Blinking = false;
        Animating = false;
        ContactDamage = 0;
        if (X3Defeat.WorkerVisit == 0) BeginX3DefeatWorker();
    }

    private void BeginX3DefeatWorker()
    {
        // $3F:E28E sets the restricted pool masks and promotes this slot
        // to $80. Only the worker hold freezes the other ordinary sprites.
        BeginDefeatMusicFade();
        Engine.FreezeSprites(60, this);
    }

    // The weapon scan may call Die before the controller has installed the
    // lethal selector. Copy the final pose after the scan, without restoring
    // movement, contact damage or a shot requested by the previous action.
    protected bool PresentX3DefeatPose(int frame)
    {
        if (!Exploding) return false;
        if (Visible) SetCurrentAnimationByName("Body", frame);
        Animating = false;
        return true;
    }

    private void AdvanceX3Defeat()
    {
        int visit = ExplodingFrameCounter + 1;
        var schedule = X3Defeat;
        if (visit == schedule.WorkerVisit) BeginX3DefeatWorker();
        if (visit <= schedule.PaletteVisit) return;
        if (visit == schedule.HideVisit)
        {
            // $3F:E23B writes +$34 = 1. Only $3F:E289 later publishes $FF.
            Visible = false;
            PlayNativeSound(0x29, "Boss defeat");
            return;
        }
        if (visit > schedule.HideVisit) return;

        // $3F:E249 -> $3F:E2FC uses the global logic clock, independent of
        // the periodic burst timer. Reserve the smoke slot before its draws.
        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
        if (schedule.Phase(visit) < 3 && (clock & 3) == 0)
            EmitDefeatSmoke();
        if (schedule.NextBurst(visit, ref x3BurstDelay) is byte phase)
            EmitDefeatBurst(phase);
    }
}
