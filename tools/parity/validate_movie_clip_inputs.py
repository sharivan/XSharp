"""Exercise clip bounds/initial-state rejection before the native host initializes devices.

Reads the original capture in place; writes only separate process logs and checks
that rejected invocations never create the proposed host output directory.
"""
import argparse
import csv
import json
from pathlib import Path
import subprocess


def validate(host, capture, movie, rom, output):
    host, capture, movie, rom, output = (Path(p).resolve() for p in (host, capture, movie, rom, output))
    metadata = json.loads((capture / "metadata.json").read_text(encoding="utf-8-sig"))
    with (capture / "frames.csv").open(newline="") as stream:
        rows = list(csv.DictReader(stream))
    end = metadata["input_frames"]
    cases = [
        ("negative-start", ["--start-frame", "-1"], "Start frame must precede"),
        ("empty-clip", ["--start-frame", "1", "--frames", "1"], "Start frame must precede"),
        ("past-end", ["--frames", str(end + 1)], "Frame limit must be inside"),
        ("rewind-before-clip", ["--start-frame", "1", "--verify-state-at", "0"], "inside the compared interval"),
        ("short-rewind", ["--frames", "1", "--verify-state-at", "0"], "20 following input frames"),
        ("invalid-cadence", ["--reference-cadence", "2"], "Reference cadence must be"),
        ("duplicate-start", ["--start-frame", "0", "--start-frame", "0"], "Duplicate option"),
    ]
    for row in rows:
        frame = int(row["frame"])
        if frame + 1 < end and row["mode"] == "4" and row["mode_substate"] == "4" and row["state"] != "0":
            cases.append(("non-standing-start", ["--start-frame", str(frame)], "idle standing player"))
            break
    if rows[0]["mode_substate"] != "4":
        cases.append(("stage-entry-start", [], "Start frame must be normal gameplay"))
    output.mkdir(parents=True, exist_ok=False)
    for name, options, expected in cases:
        destination = output / (name + "-host-output")
        result = subprocess.run([str(host), str(movie), str(rom), str(capture / "frames.csv"), str(destination), *options],
                                capture_output=True, text=True, timeout=30)
        (output / (name + ".log")).write_text(result.stdout + result.stderr, encoding="utf-8")
        if result.returncode != 1 or expected not in result.stderr or destination.exists():
            raise RuntimeError("Unexpected clip validation result: " + name)
        print("PASS " + name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for argument in ("host", "capture", "movie", "rom", "output"):
        parser.add_argument("--" + argument, type=Path, required=True)
    args = parser.parse_args()
    validate(args.host, args.capture, args.movie, args.rom, args.output)
