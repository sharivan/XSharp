"""B161. Compare factory and charge request routing with no wave source or device."""
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
NEW = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/AssemblyBelt.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/NativeSounds.cs",
    "XSharp/Engine/BusterChargeAudio.cs",
    "XSharp/Engine/PlayerBuster.cs",
    "XSharp/Engine/Console/EngineConsole.cs",
    "XSharp/Engine/Sound/NativeSoundPlayback.cs",
    "XSharp/Engine/Sound/SoundChannel.cs",
    "XSharpShared/Engine/Sound/BusterChargeSoundEnvelope.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
using var fixture = (IDisposable)Activator.CreateInstance(suite);
var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
var set = suite.GetMethod("Set", instance);
set.Invoke(fixture, ["soundChannels", channels.Cast<SoundChannel>().ToList()]);
using var belt = new PrecachedSound("belt", "Native/X2/Sfx/Song-19/test");
using var charge = new PrecachedSound("charge", "Native/X2/Sfx/Common/test");
set.Invoke(fixture, ["precachedSounds", new List<PrecachedSound> { belt, charge }]);
set.Invoke(fixture, ["precachedSoundsByName", new Dictionary<string, int> { ["belt"]=0, ["charge"]=1 }]);
var playback = new NativeSoundPlayback(engine);
var contexts = (Dictionary<string, Dictionary<int, string>>)typeof(NativeSoundPlayback)
    .GetField("contexts", instance).GetValue(playback);
contexts.Add("X2/Song-19", new() { [0x72] = "belt" });
contexts.Add("X2/Common", new() { [2] = "charge" });
NativeSoundRequest request = null;
engine.NativeSoundRequested += r => request = r;
engine.PlayNativeSound(OriginalGame.X2, 0x72, "Factory belt", "AssemblyBelt", "Song-19");
if (request is not { Command: 0x72, Deduplicate: false, CueGain: 1, ChannelIndex: null, Loop: false })
    throw new InvalidOperationException("Check the default belt request");
void Issue(NativeSoundRequest r)
{
    var before = channels.Select(c => c.PlaybackRevision).ToArray();
    if (!playback.Play(r)) throw new InvalidOperationException("Expected a resolved request");
    var i = Enumerable.Range(0, 8).Single(j => channels[j].PlaybackRevision != before[j]);
    var ch = channels[i];
    Console.WriteLine(FormattableString.Invariant($"play {r.Frame} {i} {ch.Volume} {ch.PlaybackGain} {ch.CueGain}"));
}
// No stream is consumed. Hold the synthetic output busy to test channel reuse.
for (int t = 0; t <= 24; t += 8) Issue(request with { Frame = t });
channels[7].Pending = false;
Issue(request with { Frame = 32 });
foreach (var c in channels) c.Pending = false;
Issue(request with { Frame = 40 });
Issue(new NativeSoundRequest(OriginalGame.X2, 2, "Buster charge", "Common", "Player", 40)
    { ChannelIndex = 2, CueGain = .5f });
var envelope = new BusterChargeSoundEnvelope();
for (int t = 0; t <= 106; t++)
{
    envelope.Advance(true);
    Console.WriteLine(FormattableString.Invariant($"full {t} {envelope.Gain(.5f, 1, .25f, 105):R}"));
}

public class EmptyStream : DispatchProxy
{
    protected override object Invoke(MethodInfo method, object[] args)
    {
        if (method.Name == "get_Playing") return false;
        if (method.Name is "UpdateSource" or "Play" or "Dispose" or "Stop") return null;
        throw new NotSupportedException(method.Name);
    }
}
public sealed class SilentChannel : SoundChannel
{
    public SilentChannel() : base(.25f) { Volume = .25f; }
    public bool Pending;
    public override bool OutputPending => Pending;
    public override float Volume { get; set; }
    protected override ISoundStream CreateSoundStream() => DispatchProxy.Create<ISoundStream, EmptyStream>();
    protected override void Init(ISoundStream stream) { }
    protected override void Play() => Pending = true;
    public override void StopPlayer() { }
}
"""


def run(build):
    return run_control(build, PROGRAM, documents(build, SOURCES, revision=REVISION), x2_enemies=True)


class Routing(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_FIELD_SOURCE"), "Requires both pinned source trees")
    def test_native_gain_settings_and_host_expression(self):
        backend = "XSharp.Audio.NAudio/NAudioSoundChannel.cs"
        for path in (*SOURCES, backend):
            if path != "XSharp/Engine/BaseEngine.cs":
                self.assertEqual(source_bytes(path, revision=REVISION), source_bytes(path, revision=NEW), path)
        for revision in (REVISION, NEW):
            def code(path):
                return source_bytes(path, revision=revision).decode("utf-8-sig")
            assembly = code(SOURCES[1])
            self.assertIn('if ((dispatcher.Target.CurrentLogicCounter & 7) == 0)', assembly)
            self.assertIn('0x72, "Factory belt", nameof(AssemblyBelt), "Song-19"', assembly)
            for channel in ("Enemies", "Unused1", "Unused2", "Effects"):
                self.assertIn(f'CreateSoundChannel("{channel}", 0.25f)', code(SOURCES[2]))
            console = code(SOURCES[6])
            for name, value in (("volume", "0.5"), ("full_mode", "1"), ("full_volume", "0.25"),
                                ("fade_time", "1.75")):
                self.assertIn(f'Var("snd_buster_charge_{name}", "{value}"', console)
            self.assertIn('Math.Round(Console.Variables["snd_buster_charge_fade_time"].Float * 60)',
                          code(SOURCES[4]))
            self.assertIn('ChannelIndex = 2, CueGain = (float)Console.Variables["snd_buster_charge_volume"].Float',
                          code(SOURCES[5]))
            self.assertIn("System.Math.Clamp(baseVolume * playbackGain * masterVolume * transitionGain, 0, 1) * cueGain",
                          code(backend))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Requires the ca446c28 .NET 9 test build")
    def test_pending_and_drained_outputs_and_full_charge(self):
        rows = run(Path(os.environ["XSHARP_TEST_CA_BUILD"]))
        self.assertEqual(rows[:6], [f"play {i*8} {channel} 0.25 2.75 1"
                                   for i, channel in enumerate((4, 6, 7, 4, 7, 4))])
        self.assertEqual(rows[6], "play 40 2 0.25 2.75 0.5")
        self.assertEqual(len(rows[7:]), 107)
        for i, line in enumerate(rows[7:]):
            label, tick, value = line.split()
            self.assertEqual((label, int(tick)), ("full", i))
            self.assertAlmostEqual(float(value), .5*(1-.75*min(1, i/105)), places=6)
        self.assertEqual(rows[-2:], ["full 105 0.125", "full 106 0.125"])


if __name__ == "__main__":
    unittest.main()
