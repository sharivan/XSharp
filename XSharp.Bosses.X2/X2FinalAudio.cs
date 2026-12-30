using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Bosses.X2;

/// <summary>The two entries to the upper encounter ($29:BC9C, $29:C10B)
/// and the lower encounter ($2A:E06C) load overlay $63 through $00:849D.
/// The song commands at $00:8457 do not replace these effect programs.</summary>
internal static class X2FinalAudio
{
    private const string Overlay = "Overlay-63";
    private const int MusicChannel = 3;

    internal static void Precache(BaseEngine engine)
    {
        engine.PrecacheNativeSoundContext(OriginalGame.X2);
        engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
    }

    internal static void Play(BaseEngine engine, byte cue, string action, string source)
    {
        engine.PlayNativeSound(OriginalGame.X2, cue, action, source, cue >= 0x70 ? Overlay : "Common");
    }

    // $29:C537 starts the same sustained program as the capsule.
    // Here the next music request ($29:C31C) replaces it completely.
    // Give it the music channel so the old duel and the recovery can
    // never play together, even if the following song is unavailable.
    internal static void StartRecovery(BaseEngine engine)
    {
        engine.StopOST();
        engine.PlayNativeSound(OriginalGame.X2, 0x5B, "Zero", typeof(X2FinalZero).FullName,
            loop: true, channelIndex: MusicChannel);
    }

    internal static void StopRecovery(BaseEngine engine) =>
        engine.StopNativeSound(MusicChannel, OriginalGame.X2, 0x5B);
}
