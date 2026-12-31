"""Optional final check of decoded SNES frames and synchronized PCM blocks.

The first capture is the reference. Pass a raw-RGB hash CSV to avoid
transferring images, or an ordered directory of native-{index}.png files.
Timing and frame order must already match. No resizing, shifting or trimming.
"""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path
import re
import wave

WIDTH, HEIGHT = 256, 224
FORMAT = "xsharp-av-sha256-v1"
EMPTY_HASH = sha256(b"").hexdigest()
HASH = re.compile(r"[0-9a-fA-F]{64}")


def checked_hash(value):
    if not isinstance(value, str) or not HASH.fullmatch(value):
        raise ValueError("expected a SHA-256 hexadecimal digest")
    return value.lower()


def rgb_hash(rgb):
    if len(rgb) != WIDTH * HEIGHT * 3:
        raise ValueError("expected one native 256x224 RGB24 frame")
    return sha256(rgb).hexdigest()


def screen_hashes(path):
    if path.is_file():
        # Emitted directly at the presentation boundary. Additional
        # diagnostic columns (brightness, nonblack count, etc.) are fine.
        with path.open(encoding="utf-8-sig", newline="") as stream:
            rows = csv.DictReader(stream)
            if not rows.fieldnames or rows.fieldnames[:2] != ["frame", "sha256"]:
                raise ValueError("expected a frame,sha256 CSV")
            for number, row in enumerate(rows):
                if row["frame"] != str(number) or None in row:
                    raise ValueError(f"invalid or missing frame {number}")
                yield checked_hash(row["sha256"])
        return
    if not path.is_dir():
        raise FileNotFoundError(path)
    from PIL import Image
    # Hash pixels rather than PNG chunks, compression choices or timestamps.
    for number in range(sum(1 for _ in path.glob("native-*.png"))):
        with Image.open(path / f"native-{number}.png") as image:
            if image.size != (WIDTH, HEIGHT) or getattr(image, "n_frames", 1) != 1:
                raise ValueError(f"invalid image geometry at frame {number}")
            if "A" in image.getbands() or "transparency" in image.info:
                if image.convert("RGBA").getchannel("A").getextrema() != (255, 255):
                    raise ValueError(f"frame {number} is not fully composited")
            yield rgb_hash(image.convert("RGB").tobytes())


def pcm_hashes(path, timing):
    """One exclusive cumulative sample-frame offset per emulated frame."""
    with wave.open(str(path), "rb") as stream, timing.open(encoding="utf-8-sig", newline="") as file:
        channels = stream.getnchannels()
        if channels not in (1, 2) or stream.getsampwidth() != 2 or stream.getcomptype() != "NONE":
            raise ValueError("expected mono or stereo PCM16 WAV without compression")
        rows = csv.DictReader(file)
        if rows.fieldnames != ["frame", "end"]:
            raise ValueError("expected frame,end in the audio timing CSV")
        result = {"rate": stream.getframerate(), "channels": channels, "blocks": []}
        start = 0
        for number, row in enumerate(rows):
            if None in row or None in row.values():
                raise ValueError(f"incomplete sample boundary at frame {number}")
            end = int(row["end"])
            if row["frame"] != str(number) or not start <= end <= stream.getnframes() or None in row:
                raise ValueError(f"invalid sample interval at frame {number}")
            data = stream.readframes(end - start)
            if len(data) != (end - start) * channels * 2:
                raise ValueError(f"truncated audio at frame {number}")
            result["blocks"].append([end, sha256(data).hexdigest()])
            start = end
        if start != stream.getnframes() or not start:
            raise ValueError("missing or unassigned audio samples")
        return result


def recorded_blocks(path):
    """Import mixer digests without retaining the PCM itself."""
    with path.open(encoding="utf-8-sig", newline="") as stream:
        rows = csv.DictReader(stream)
        if rows.fieldnames != ["frame", "end", "sha256", "rate", "channels"]:
            raise ValueError("expected frame,end,sha256,rate,channels in the mixer CSV")
        result = None
        for number, row in enumerate(rows):
            if row["frame"] != str(number) or None in row or None in row.values():
                raise ValueError(f"invalid or missing audio block {number}")
            rate, channels = int(row["rate"]), int(row["channels"])
            if result is None:
                result = {"rate": rate, "channels": channels, "blocks": []}
            if (rate, channels) != (result["rate"], result["channels"]):
                raise ValueError(f"PCM format changed at frame {number}")
            result["blocks"].append([int(row["end"]), checked_hash(row["sha256"])])
        if result is None:
            raise ValueError("empty audio")
        return result


def build(movie, video=None, audio=None, timing=None, pcm_csv=None):
    if pcm_csv is not None and audio is not None:
        raise ValueError("choose either PCM hashes or a timed WAV")
    if (audio is None) != (timing is None):
        raise ValueError("audio and timing must be supplied together")
    result = {"format": FORMAT, "movie": checked_hash(movie)}
    if video is not None:
        result["rgb24"] = list(screen_hashes(video))
    if audio is not None:
        result["pcm16le"] = pcm_hashes(audio, timing)
    if pcm_csv is not None:
        result["pcm16le"] = recorded_blocks(pcm_csv)
    validate(result)
    return result


def validate(manifest):
    if not isinstance(manifest, dict) or manifest.get("format") != FORMAT:
        raise ValueError("unsupported presentation manifest")
    checked_hash(manifest["movie"])
    counts = []
    if "rgb24" in manifest:
        frames = manifest["rgb24"]
        if not isinstance(frames, list):
            raise ValueError("invalid video sequence")
        counts.append(len(frames))
        for value in frames:
            checked_hash(value)
    if "pcm16le" in manifest:
        audio = manifest["pcm16le"]
        if (not isinstance(audio, dict) or type(audio["rate"]) is not int or audio["rate"] <= 0
                or type(audio["channels"]) is not int or audio["channels"] not in (1, 2)
                or not isinstance(audio["blocks"], list)):
            raise ValueError("invalid audio format")
        counts.append(len(audio["blocks"]))
        previous = 0
        for end, value in audio["blocks"]:
            if type(end) is not int or end < previous:
                raise ValueError("invalid audio boundaries")
            digest = checked_hash(value)
            if (end == previous) != (digest == EMPTY_HASH):
                raise ValueError("sample count and empty block digest disagree")
            previous = end
        if not previous:
            raise ValueError("empty audio")
    if not counts or not counts[0] or len(set(counts)) != 1:
        raise ValueError("empty capture or mismatched audio/video frame counts")
    return counts[0]


def compare(reference, candidate):
    count = validate(reference)
    if validate(candidate) != count:
        raise ValueError("different frame counts")
    if checked_hash(reference["movie"]) != checked_hash(candidate["movie"]):
        raise ValueError("different movie identities")
    result = {"frames": count, "match": True}
    for track in ("rgb24", "pcm16le"):
        if (track in reference) != (track in candidate):
            raise ValueError(f"missing {track} track")
        if track not in reference:
            continue
        expected, observed = reference[track], candidate[track]
        first, mismatches, boundaries = None, 0, 0
        audio = track == "pcm16le"
        if audio:
            if any(expected[k] != observed[k] for k in ("channels", "rate")):
                raise ValueError("incompatible PCM sample rates or channel counts")
            expected, observed = expected["blocks"], observed["blocks"]
        for index, (a, b) in enumerate(zip(expected, observed)):
            if audio:
                boundaries += int(a[0] != b[0])
            if (audio and a[0] != b[0]) or checked_hash(a[1] if audio else a) != checked_hash(b[1] if audio else b):
                if first is None:
                    first = index
                mismatches += 1
        result[track] = {"different": mismatches, "first": first}
        if audio:
            result[track]["different_ends"] = boundaries
        if mismatches:
            result["match"] = False
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    create = commands.add_parser("hash")
    create.add_argument("--movie", type=Path, required=True, help="the exact input movie used on both sides")
    create.add_argument("--video", type=Path, help="directory of PNGs or a frame,sha256 RGB24 CSV")
    create.add_argument("--audio", type=Path, help="uncompressed PCM16 WAV")
    create.add_argument("--timing", type=Path, help="CSV frame,end in sample frames, end exclusive")
    create.add_argument("--pcm-hashes", type=Path, help="CSV frame,end,sha256,rate,channels from a mixer")
    create.add_argument("--output", type=Path, required=True)
    check = commands.add_parser("compare")
    check.add_argument("reference", type=Path)
    check.add_argument("candidate", type=Path)
    args = parser.parse_args()
    try:
        if args.command == "hash":
            data = build(sha256(args.movie.read_bytes()).hexdigest(), args.video, args.audio, args.timing, args.pcm_hashes)
            with args.output.open("x", encoding="utf-8") as output:
                json.dump(data, output, separators=(",", ":"))
                output.write("\n")
            return 0
        result = compare(json.loads(args.reference.read_bytes()), json.loads(args.candidate.read_bytes()))
        print(json.dumps(result, sort_keys=True))
        return 0 if result["match"] else 1
    except (OSError, KeyError, TypeError, ValueError, EOFError, csv.Error, wave.Error) as exc:
        parser.error(str(exc))


if __name__ == "__main__":
    raise SystemExit(main())
