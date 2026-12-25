"""Audit complete MovieParity position/velocity CSVs against their original capture.

Equality includes the engine's extra fractional bits. Initial frame zero is
checked but excluded from input-result percentages. No emulator/devices needed.
"""
import argparse
import csv
import hashlib
import json
from pathlib import Path


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def verify_x1_resources(prefix, sample, scene, base):
    """Check the three active X1 map selectors without assuming a rendered pixel match."""
    for offset, name in enumerate(('objectTile', 'backgroundTile', 'palette')):
        expected_id = scene[base + 0x1F08 + offset]
        require(sample.get(name) == expected_id,
                prefix + f'{name} should be {expected_id}, got {sample.get(name)}.')


def audit(capture, comparison, *, allow_clip=False):
    capture, comparison = Path(capture), Path(comparison)
    metadata_path, report_path = capture / "metadata.json", comparison / "report.json"
    metadata = json.loads(metadata_path.read_text(encoding="utf-8-sig"))
    report = json.loads(report_path.read_text(encoding="utf-8-sig"))
    reference_path, comparison_path = capture / "frames.csv", comparison / "comparison.csv"
    require(sha256(reference_path) == metadata["trace_sha256"] == report["referenceSha256"], "Original frame hash mismatch.")
    require(report["movieSha256"] == metadata["movie_sha256"] and report["romSha1"] == metadata["rom_sha1"], "Different movie or ROM provenance.")
    n = metadata.get("input_frames", metadata.get("frames"))
    first_frame = report["firstComparedFrame"]
    require(metadata.get("first_captured_frame", 0) == 0 and 0 <= first_frame < n and report["lastComparedFrame"] == n,
            "Expected a complete original capture and a range ending at the last movie frame.")
    require(first_frame == 0 or allow_clip, "A suffix comparison requires explicit clip opt-in; it is not complete-movie parity.")
    if first_frame:
        require(report.get("comparedInputFrames") == n-first_frame, "Incorrect clip input count.")
        require(not report.get("completeMovie", False), "A clip report cannot claim complete-movie parity.")
    with reference_path.open(encoding="utf-8-sig", newline="") as stream:
        original = list(csv.DictReader(stream))
    with comparison_path.open(encoding="utf-8-sig", newline="") as stream:
        rows = list(csv.DictReader(stream))
    require(len(original) == n + 1 and len(rows) == n-first_frame+1, "Missing or extra movie states.")
    require(all(int(row['frame']) == frame for frame, row in enumerate(original)), "Nonconsecutive original movie states.")
    original = original[first_frame:]
    exact_position, exact_velocity = [], []
    for frame, (source, row) in enumerate(zip(original, rows), start=first_frame):
        require(None not in row and None not in row.values(), f"Invalid comparison column count at frame {frame}.")
        require(int(source["frame"]) == int(row["frame"]) == frame, "Nonconsecutive movie states.")
        for component, delta in (("x", "dx"), ("y", "dy"), ("vx", "dvx"), ("vy", "dvy")):
            expected = int(source[component])
            require(int(row["original_" + component]) == expected, "Comparison changed an original value.")
            require(int(row["xsharp_" + component]) - expected == int(row[delta]), "Inconsistent difference column.")
        for name in ("x_residue", "y_residue", "vx_residue", "vy_residue"):
            require(0 <= int(row[name]) <= 255, "Invalid low fractional byte.")
        exact_position.append(all(int(row[name]) == 0 for name in ("dx", "dy", "x_residue", "y_residue")))
        exact_velocity.append(all(int(row[name]) == 0 for name in ("dvx", "dvy", "vx_residue", "vy_residue")))
    exact_joint = [p and v for p, v in zip(exact_position, exact_velocity)]
    if first_frame:
        require(exact_joint[0], "A clip requires exact initial motion alignment.")
    first = lambda values: next((frame for frame, value in enumerate(values, start=first_frame) if not value), None)
    require(first(exact_position) == report["firstPositionDifference"], "Report disagrees with exact position audit.")
    require(first(exact_velocity) == report["firstVelocityDifference"], "Report disagrees with exact velocity audit.")
    require(first(exact_joint) == report["firstDifference"] and sum(exact_joint) == report["exactFrames"], "Report disagrees with joint audit.")
    result = dict(schema="xsharp-player-motion-audit-v1", movie=metadata["movie"],
        movie_sha256=metadata["movie_sha256"], rom_sha1=metadata["rom_sha1"], engine_build=report["engineBuild"],
        input_results=n-first_frame, original_input_results=n, first_compared_frame=first_frame,
        complete_movie=first_frame==0, compared_states=n-first_frame+1, reference_cadence_assistance=report["timingAssistance"]["enabled"],
        method="Exact X/Y and VX/VY equality, including all four extra engine fractional-byte residues. Native units are 1/256 pixel; VY is normalized positive upward. The aligned initial state is checked but excluded from percentages; original frame numbers are preserved. A bounded suffix does not certify the excluded prefix. Velocity coincidences after a positional divergence do not repair the trajectory.",
        original_frames_sha256=sha256(reference_path), original_metadata_sha256=sha256(metadata_path),
        comparison_csv_sha256=sha256(comparison_path), comparison_report_sha256=sha256(report_path), metrics={})
    for name, values in (("position", exact_position), ("velocity", exact_velocity), ("joint", exact_joint)):
        count = sum(values[1:])
        result["metrics"][name] = dict(exact_input_results=count, percentage=100*count/(n-first_frame),
            first_difference=first(values), every_state_equal=all(values))
    frame = first(exact_joint)
    result["first_difference_observation"] = None if frame is None else rows[frame-first_frame]
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--capture", type=Path, required=True)
    parser.add_argument("--comparison", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--allow-clip", action="store_true", help="Explicitly audit a bounded suffix, preserving source frame numbers; not whole-movie parity")
    args = parser.parse_args()
    result = audit(args.capture, args.comparison, allow_clip=args.allow_clip)
    with args.output.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(result, stream, indent=2)
        stream.write("\n")
    print(json.dumps(dict(movie=result["movie"],metrics=result["metrics"])))
