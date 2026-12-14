"""Check the December 14 Sandbox recording against a muted LevelSmoke trace."""
import argparse
import hashlib
from pathlib import Path
import re


def check(movie, trace):
    expected = "f6f205dec9b986df71f74da5c63cfc0f28906a5e38f11768ab42ef109910d119"
    if hashlib.sha256(movie.read_bytes()).hexdigest() != expected:
        raise ValueError("Expected the X1 Intro Crusher recording from 2026-12-14")
    text = trace.read_text(encoding="utf-8-sig")
    if "Consumed 1797/1797 inputs" not in text:
        raise ValueError("Incomplete replay")
    for frame, slot, kind in [(612, 11, "Crusher"), (631, 105, "CrusherHead"),
                              (834, 12, "Crusher"), (877, 107, "CrusherHead"),
                              (1208, 12, "Crusher"), (1249, 105, "CrusherHead")]:
        if not any(
                line.startswith(f"{frame} #{slot} retired ({kind} ") for line in text.splitlines()):
            raise ValueError(f"Missing retirement of {kind} {slot} at frame {frame}")
    heights = {int(i): float(y) for i, y in re.findall(
        r"^(\d+) #105 CrusherHead hp=48 removed=False at \(1080, ([0-9.]+)\)", text, re.M)}
    for n in range(1, 41):
        if heights.get(1208 + n) != 296 + n * (n + 1) / 8:
            raise ValueError(f"Unexpected detached trajectory at frame {1208 + n}")
    print("Verified six retirements and 40 falling positions after the additional hit.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("movie", type=Path)
    parser.add_argument("trace", type=Path)
    args = parser.parse_args()
    check(args.movie, args.trace)
