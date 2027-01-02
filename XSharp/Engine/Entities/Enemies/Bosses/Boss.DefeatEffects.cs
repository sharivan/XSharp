using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses;

internal static class DefeatBurstClock
{
    // Both workers sample the phase only when their previous interval expires.
    // An older snapshot can contain the palette counter but no burst delay.
    // Recover only the clock, without replaying effects, audio or random draws.
    public static byte? Poll(int tick, ref int delay, ReadOnlySpan<byte> intervals)
    {
        if ((uint)tick >= 488)
            return null;

        if (delay <= 0)
        {
            int next = 0;
            while (next < tick)
                next += intervals[X2DefeatPalette.Status(next)];
            delay = next - tick + 1;
        }

        if (--delay != 0)
            return null;

        byte phase = X2DefeatPalette.Status(tick);
        delay = intervals[phase];
        return phase;
    }
}

public abstract partial class Boss
{
    // X2 $2A:BFEF and X3 $3F:E1E9 ask the music driver for F6/03.
    // Limit the fade to the encounter track. A rematch can restore the
    // fortress track before the defeated actor's last update.
    [XSharp.Serialization.NamedSnapshotOnly]
    [XSharp.Serialization.SnapshotMember("XSharp.Bosses.X2.OverdriveOstrich, XSharp.Bosses.X2/musicFade")]
    private NativeMusicFadeControl defeatMusic;

    // New explosions start their burst counter at one and never store zero.
    // The original X2 Ostrich was the only old actor with its own fade. Its
    // loop ran on channel 2 so the battle track could continue on channel 3.
    internal int? LegacyDefeatLoopChannel
    {
        get
        {
            if (!Alive || MarkedToRemove || !Exploding) return null;
            if (UsesX2Defeat && x2BurstTimer == 0) return defeatMusic != null ? 2 : 3;
            if (UsesX3Defeat && x3BurstDelay == 0) return 3;
            return null;
        }
    }

    protected void BeginDefeatMusicFade(byte rate = 3)
    {
        defeatMusic ??= new();
        defeatMusic.Submit(0xF6, rate);
    }

    private bool OwnsDefeatMusic
    {
        get
        {
            if (defeatMusic == null || Engine.WaveStreamUtil == null ||
                Engine.GetSoundChannelByIndex(3)?.Stream.Source?.Names is not { } names)
                return false;
            if (SoundGame == OriginalGame.X1)
                return names.Contains("Sigma Boss Battle") || names.Contains("Native/X1/Music/24");
            return SoundGame == OriginalGame.X2 ?
                names.Contains("Native/X2/Music/1A") || names.Contains("Native/X2/Music/1B") ||
                names.Contains("Native/X2/Music/2D") || names.Contains("Native/X2/Music/2E") :
                SoundGame == OriginalGame.X3 && (names.Contains("Native/X3/Music/1A") || names.Contains("Native/X3/Music/22") ||
                    names.Contains("Native/X3/Music/2D") || names.Contains("Native/X3/Music/2E"));
        }
    }

    public float StageMusicGain => OwnsDefeatMusic ? defeatMusic.Gain : 1;

    public void AdvanceAudioFrame() => defeatMusic?.Advance();

    protected void StopDefeatMusic()
    {
        if (OwnsDefeatMusic)
            Engine.GetSoundChannelByIndex(3).Stop();
        defeatMusic = null;
    }

    private void EmitDefeatSmoke() => EmitMovingDefeatSmoke(Direction == Direction.LEFT);

    private void EmitDefeatBurst(byte status)
    {
        // X2 $15:F9D3/F9E3 and the X3 Maverick path draw the cue and both
        // coordinates before requesting $02/$05. A full pool still consumes
        // all three draws. $06:B56D includes a non-contiguous mask at index 2.
        ReadOnlySpan<int> offsets = [-7, -15, -23, -31, -31];
        ReadOnlySpan<int> masks = [15, 31, 47, 63, 63];
        byte cue = (byte)((Engine.RNG.NextValue() & 1) != 0 ? 0x23 : 0x26);
        PlayNativeSound(cue, "Boss explosion");
        int x = offsets[status] + (Engine.RNG.NextValue() & masks[status]);
        int y = offsets[status] + (Engine.RNG.NextValue() & masks[status]);
        EmitSilentDefeatBurst(Origin.RoundToFloor() + (x, y));
    }

    // Sigma Virus also requests $02/$05, but owns its sound and random draws.
    protected void EmitSilentDefeatBurst(Vector point)
    {
        var burst = Engine.CreateSmallPoolEffect<BossDefeatExplosion>(point);
        if (burst == null)
            return;
        burst.NativeSoundGame = SoundGame;
        burst.Spawn();
    }
}
