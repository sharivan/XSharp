"""Compare installed musical boundaries with current static ROM sequence analysis.

No emulator, audio output, source rewriting or perceptual-loop inference.
Run the AudioExtractor --verify-assets check separately for actual decoding.
"""
import argparse
import hashlib
import json
import math
from pathlib import Path
import subprocess
import tempfile


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def native_frame_at(sequence, tick):
    # Source capture removes the initial silence before sequence tick 0.
    # Round only after integrating every tempo segment, as the driver updates
    # on a 512-frame grid at the native 32,040 Hz rate.
    frames = 0.0
    previous = tempo = 0
    for change in [*sequence["tempos"], {"tick": tick, "value": 0}]:
        end = min(change["tick"], tick)
        if end > previous:
            if tempo <= 0:
                raise ValueError("Music has no initial tempo")
            frames += (end - previous) * 131072.0 / tempo
        if end == tick:
            break
        previous, tempo = end, change["value"]
    return math.ceil(frames / 512 - 1e-9) * 512


def audit_game(root, analysis):
    game = analysis["game"].upper()
    path = root / game / "Music/manifest.json"
    manifest = json.loads(path.read_text(encoding="utf-8-sig"))
    if manifest["romSha1"] != analysis["romSha1"]:
        raise ValueError("ROM revision differs from installed captures: " + game)
    native = {e["id"]: e["sequence"] for e in analysis["entries"]}
    installed = {e["id"] for e in manifest["entries"]}
    if len(native) != len(analysis["entries"]) or len(installed) != len(manifest["entries"]):
        raise ValueError("Duplicate music preset ID: " + game)
    if set(native) != installed:
        raise ValueError("Music preset coverage differs: " + game)
    loops = finite = silent = 0
    payloads = {}
    rows = []
    for entry in manifest["entries"]:
        sequence = native[entry["id"]]
        stored = entry.get("sequence")
        if stored is None:
            # Silent/not-a-bank commands can intentionally omit a sequence.
            if not sequence["silent"] or entry["file"] is not None:
                raise ValueError("Missing sequence: " + str(entry["id"]))
        else:
            for field in ("sequence", "silent", "introTicks", "periodTicks", "endTicks", "firstNoteTick", "status"):
                if stored[field] != sequence[field]:
                    raise ValueError(f"{game} {entry['id']:02X} native {field} differs")
            if stored["voices"] != sequence["voices"]:
                raise ValueError(f"{game} {entry['id']:02X} native voice timing differs")
            # Equal-value simultaneous tempo writes once retained a different
            # source voice; compare actual tick/value timing, not that annotation.
            timing = lambda s: [(t["tick"], t["value"]) for t in s["tempos"]]
            if timing(stored) != timing(sequence):
                raise ValueError(f"{game} {entry['id']:02X} native tempo differs")
        if entry["file"] is None:
            if not sequence["silent"]:
                raise ValueError(f"{game} {entry['id']:02X} Missing audio for non-silent preset")
            silent += 1
            continue
        if entry["end"] == "duration-limit":
            raise ValueError("Duration-limited music: " + str(entry["id"]))
        loop = entry["loop"]
        if loop:
            if not 0 <= loop["startFrame"] < loop["endFrameExclusive"] == entry["audioFrames"]:
                raise ValueError("Extra tail or invalid loop: " + str(entry["id"]))
            if loop["introTicks"] != sequence["introTicks"] or loop["periodTicks"] != sequence["periodTicks"]:
                raise ValueError("Manifest loop differs from source sequence")
            start = sequence["introTicks"]
            end = start + sequence["periodTicks"]
            native_start = native_frame_at(sequence, start)
            native_end = native_frame_at(sequence, end)
            if entry.get("sourceAudioFrames", native_end) != native_end:
                raise ValueError(f"{game} {entry['id']:02X} retained source frame count differs from one native cycle")
            # AudioExport rounds the loop mark to the nearest output sample.
            # The exclusive end is the full decoded length, including a final
            # fractional resampler interval. Apply both after driver quantization.
            rate = entry["sampleRate"]
            if (end != sequence["endTicks"] or
                    loop["startFrame"] != round(native_start * rate / 32040) or
                    loop["endFrameExclusive"] != (native_end * rate + 32039) // 32040):
                raise ValueError(f"{game} {entry['id']:02X} PCM boundaries differ from one native cycle")
            loops += 1
        else:
            if sequence["periodTicks"]:
                raise ValueError("Missing native loop")
            finite += 1
        audio = path.parent / entry["file"]
        payloads[audio.resolve()] = audio.stat().st_size
        rows.append(dict(id=entry["id"], file=entry["file"], seconds=entry["audioFrames"] / entry["sampleRate"],
                         introTicks=sequence["introTicks"], periodTicks=sequence["periodTicks"],
                         voicePeriods=[v["periodTicks"] for v in sequence["voices"]],
                         extraFramesAfterLoop=0 if loop else None))
    return dict(game=game, romSha1=analysis["romSha1"], manifestSha256=digest(path), presets=len(native),
                loopedPresets=loops, finitePresets=finite, silentPresets=silent, uniqueFiles=len(payloads),
                bytes=sum(payloads.values()), nativeTimingMatches=True, singleCycleBoundariesChecked=loops,
                storedFramesAfterLoop=0,
                longest=sorted(rows, key=lambda r: r["seconds"], reverse=True)[:5])


def main():
    repo = Path(__file__).resolve().parents[2]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--native-root", type=Path, default=repo / "XSharp/Assets/Sounds/Native")
    parser.add_argument("--extractor", type=Path, default=repo / "AudioExtractor/bin/Release/net9.0/XSharp.Tools.Audio.dll")
    for game, name in (("x1", "ShittyDash"), ("x2", "BestGame"), ("x3", "ZeroIsJegue")):
        parser.add_argument("--rom-" + game, type=Path, default=repo / f"XSharp/Assets/ROMs/{name}.mmx")
    parser.add_argument("--report", type=Path, required=True)
    args = parser.parse_args()
    games = []
    with tempfile.TemporaryDirectory(prefix="xsharp-music-source-audit-") as temporary:
        for game in ("x1", "x2", "x3"):
            report = Path(temporary) / (game + ".json")
            subprocess.run(["dotnet", str(args.extractor), "--rom", str(getattr(args, "rom_" + game)),
                            "--analyze-music", "--report", str(report)], check=True, stdout=subprocess.DEVNULL)
            games.append(audit_game(args.native_root, json.loads(report.read_text(encoding="utf-8-sig"))))
    result = dict(schema=1, extractorSha256=digest(args.extractor), games=games,
                  scope="Current static native sequence control flow versus installed manifest timing; actual PCM decoding is a separate check",
                  shortestAudibleLoopProven=False,
                  limitation="Joint voice control-flow cycles can exceed one melody. This audit does not prove a shorter perceptual loop or exact DSP-state recurrence.")
    args.report.parent.mkdir(parents=True, exist_ok=True)
    args.report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
