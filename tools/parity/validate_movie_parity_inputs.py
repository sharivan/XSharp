"""Exercise RNG-reference rejection paths before the native movie host creates devices or output.

Uses private frame-CSV/metadata copies in a new output directory. The source capture,
movie and ROM remain read-only. Run against a valid X2 scene capture with --trace-rng.
"""

import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess


def validate(host, capture, movie, rom, output):
    host, capture, movie, rom, output = [path.resolve() for path in (host, capture, movie, rom, output)]
    metadata = json.loads((capture / "metadata.json").read_text(encoding="utf-8-sig"))
    if "rng_calls" not in metadata:
        raise ValueError("Reference requires --trace-rng metadata.")
    # These cases need only the frame CSV. Avoid copying the large actor-memory trace.
    metadata.pop("scene_memory", None)
    output.mkdir(parents=True, exist_ok=False)
    past_end = metadata["input_frames"] + 1
    cases = [
        ("hash", "1,24449,0,312,39166\n", "hash mismatch"),
        ("schema", "frame,x\n1,2\n", "Unsupported RNG call CSV"),
        ("frame-zero", "0,24449,0,312,39166\n", "Invalid RNG call row"),
        ("reverse-frames", "2,24449,0,312,39166\n1,24449,0,312,39166\n", "Invalid RNG call row"),
        ("frame-past-end", f"{past_end},24449,0,312,39166\n", "Invalid RNG call row"),
        ("seed-overflow", "1,65536,0,312,39166\n", "Invalid RNG call row"),
        ("entry", "1,24449,0,312,39166\n", "Unsupported RNG call trace"),
        ("sibling", "1,24449,0,312,39166\n", "sibling filename"),
    ]
    for name, body, expected in cases:
        case = output / name
        case.mkdir()
        shutil.copyfile(capture / "frames.csv", case / "frames.csv")
        data = body if name == "schema" else "frame,seed_before,D,stack,return_pc\n" + body
        raw = data.encode("utf-8")
        (case / "rng-calls.csv").write_bytes(raw)
        modified = json.loads(json.dumps(metadata))
        modified["rng_calls"].update(file="rng-calls.csv", sha256=hashlib.sha256(raw).hexdigest().upper())
        if name == "hash": modified["rng_calls"]["sha256"] = "0" * 64
        if name == "entry": modified["rng_calls"]["entry_address"] = "08CB43"
        if name == "sibling": modified["rng_calls"]["file"] = "../rng-calls.csv"
        (case / "metadata.json").write_text(json.dumps(modified), encoding="utf-8")
        result = subprocess.run([str(host), str(movie), str(rom), str(case / "frames.csv"),
                                 str(case / "host-output"), "--frames", "1"],
                                capture_output=True, text=True, timeout=30)
        (case / "process.log").write_text(result.stdout + result.stderr, encoding="utf-8")
        if result.returncode != 1 or expected not in result.stderr or (case / "host-output").exists():
            raise RuntimeError(f"{name} did not reject the reference before initialization; see {case / 'process.log'}")
        print(f"PASS {name}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for argument in ("host", "capture", "movie", "rom", "output"):
        parser.add_argument("--" + argument, type=Path, required=True)
    options = parser.parse_args()
    validate(options.host, options.capture, options.movie, options.rom, options.output)
