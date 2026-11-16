"""Compare representative X1 legacy/native effect levels without changing any media."""
import argparse
import array
import json
import math
import statistics
import subprocess
from pathlib import Path

repo = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--ffmpeg", required=True)
parser.add_argument("--output", type=Path, default=repo / "docs/native-audio-mix-validation.json")
args = parser.parse_args()
root = repo / "XSharp/Assets/Sounds"
manifest = root / "Native/X1/Sfx/Common/manifest.json"
entries = {e["id"]: e for e in json.loads(manifest.read_text())["entries"]}
pairs = [("damage", 0x11, "30 - MMX - Small Hit.wav"),
         ("explosion", 0x23, "56 - MMX - Enemy Die (1).wav"),
         ("missile", 0x1E, "25 - MMX - X Homing Torpedo.wav"),
         ("electric", 0x44, "55 - MMX - Electric Bolt.wav"),
         ("laser", 0x33, "40 - MMX - Armadillo Laser.wav"),
         ("snow projectile", 0x34, "42 - MMX - Beam Pulse.wav")]
def levels(path):
    pcm = subprocess.run([args.ffmpeg, "-v", "error", "-i", str(path), "-f", "f32le", "-acodec", "pcm_f32le", "-"],
                         check=True, capture_output=True).stdout
    samples = array.array("f"); samples.frombytes(pcm)
    active = [s for s in samples if abs(s) > 0.001]
    return dict(peakDb=20 * math.log10(max(map(abs, samples))),
                activeRmsDb=20 * math.log10(math.sqrt(sum(s*s for s in active) / len(active))))
rows = []
for action, command, old in pairs:
    legacy = levels(root / "X1" / old)
    native = levels(manifest.parent / entries[command]["file"])
    rows.append(dict(action=action, command=command, legacyFile="X1/"+old, nativeFile=entries[command]["file"],
                     legacy=legacy, native=native, activeRmsDifferenceDb=legacy["activeRmsDb"]-native["activeRmsDb"]))
median = statistics.median(r["activeRmsDifferenceDb"] for r in rows)
report = dict(method="FFmpeg float PCM; active samples abs(x)>0.001; category mix comparison, not integrated loudness or waveform parity",
              pairs=rows, medianActiveRmsDifferenceDb=median, medianGain=10**(median/20),
              chosenNativeEffectGain=2.75, chosenGainDb=20*math.log10(2.75), channelVolume=0.25,
              effectiveNativeOutputVolume=0.25*2.75, assetsModified=False)
args.output.write_text(json.dumps(report, indent=2)+"\n", encoding="utf-8")
print(f"Median legacy/native difference: {median:.2f} dB; chosen output gain: 2.75 ({20*math.log10(2.75):.2f} dB).")
