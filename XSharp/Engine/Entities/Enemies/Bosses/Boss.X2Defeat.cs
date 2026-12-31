using System;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Enemies.Bosses;

public abstract partial class Boss
{
    // $2A:BFE7 initializes +$34, $2A:BFFC decrements on the next 60
    // visits and $2A:C016 requests the palette task on the following one.
    private const int X2HoldTicks = 60;

    // $2A:D766 starts $00:93A8 with $1F72 = FF after the last message.
    // This room has its own clock. It never starts the standard explosion.
    protected internal virtual int? X2FinalPaletteTick => null;
    protected internal virtual bool X2FinalEffectColors => false;
    protected internal virtual int BackgroundMosaicSize => 1;
    protected static byte FinalPaletteStatus(int tick) => X2DefeatPalette.Status(tick, 0xFF);
    [XSharp.Serialization.NamedSnapshotOnly] private int x2Opening;
    [XSharp.Serialization.NamedSnapshotOnly] private int x2BurstTimer;

    // $2A:C055 arms a separate countdown at status FF. Most callers poll
    // +$33 before $2A:BFCB. Morph Moth checks after the call at $29:8D65.
    protected const int X2CompletionWrite = 520 + X2HoldTicks;
    private const int X2CompletionPoll = X2CompletionWrite + 1;
    protected bool X2Dying => x2Opening != 0 || Exploding;
    protected bool X2MotionReleased => x2Opening == 1 || Exploding;

    // Project the two +$34 waits from the shared defeat dispatcher.
    // No second timer runs in the stage-specific body.
    protected int X2DefeatCountdown => x2Opening > 0 ? x2Opening - 1 :
        Exploding && ExplodingFrameCounter > X2CompletionWrite - X2HoldTicks
            ? System.Math.Max(0, X2CompletionPoll - ExplodingFrameCounter) : 0;

    // Slot $20 runs after the body. After an update this is the newly
    // published $0058. Before the next increment it is the value polled
    // by $2A:C02C. A body returning from base.OnThink reads X2DefeatStatus.
    internal byte X2PublishedDefeatStatus => X2DefeatPalette.Status(ExplodingFrameCounter);

    // $08:DB39..DB46 writes $1F2D from the signed 8.8 shot speed.
    // Only a stationary shot falls back to the two integer X words.
    protected bool X2HitFacesRight(Sprite attacker)
    {
        int speed = attacker.Velocity.X.RawValue >> 8;
        return speed < 0 || speed == 0 && attacker.Origin.X.Floor() >= Origin.X.Floor();
    }

    private void PrepareX2Defeat()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Blinking = false;
        if (LockPlayerOnDefeat && Engine.Player is { Alive: true } player)
        {
            player.Invincible = player.InputLocked = true;
            player.Blinking = false;
        }
    }

    // The body continues receiving the native defeat dispatcher during
    // the hold. The opening cannot schedule an independent Explode callback
    // because Flame Stag and the split Wire Sponge have intervening states.
    protected void FreezeX2Defeat()
    {
        BeginDefeatMusicFade();
        FreezeX2DefeatMotion();
    }

    // $29:A75A and $02:D045 stop motion before the defeat message.
    // Only the later common opening at $2A:BFE7 sends $F6/$03.
    protected void FreezeX2DefeatMotion() => Engine.FreezeSprites(X2HoldTicks, this);

    protected void BeginX2Opening() => x2Opening = X2HoldTicks + 2;

    // The old actor had already requested its freeze. Restore only the
    // remaining visits. Morph Moth released motion at 60, while Wire Sponge
    // called Explode on that same visit. Never replace a live shared clock.
    protected void RestoreX2Opening(int elapsed, bool motionFirst)
    {
        if (X2Dying) return;
        int remaining = X2HoldTicks - System.Math.Clamp(elapsed, 0, X2HoldTicks);
        x2Opening = motionFirst ? remaining + 1 : System.Math.Max(1, remaining);
    }

    private void AdvanceX2Opening()
    {
        if (x2Opening == X2HoldTicks + 2)
            FreezeX2Defeat();
        if (--x2Opening == 0)
            Explode();
    }

    private void StartX2Defeat()
    {
        x2Opening = 0;
        x2BurstTimer = 1;
    }

    private void AdvanceX2Defeat()
    {
        // $2A:C02C reads $0058 on each poll, stopping both producers
        // before the $29 cue. $2A:C04B only gates smoke on statuses 0..2.
        int count = ExplodingFrameCounter;
        byte status = X2PublishedDefeatStatus;
        if (status >= 5)
        {
            if (count == 488)
                PlayNativeSound(0x29, "Boss defeat");
            return;
        }
        // $2A:C0DC uses $09CC even when an imported scene starts partway
        // through the four-tick period. Resolve the stage's restored phase.
        if (status < 3 && (ILogicClockSource.GetTick(this) & 3) == 0)
            EmitDefeatSmoke();

        // $2A:C12A samples the new interval only when the old one expires.
        // A change of palette status does not restart this timer.
        if (DefeatBurstClock.Poll(count, ref x2BurstTimer, [10, 9, 8, 7, 7]) is byte phase) // $06:B581
            EmitDefeatBurst(phase);
    }
}
