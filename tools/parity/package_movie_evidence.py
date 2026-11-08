"""Export a relocatable original/XSharp investigation without ROMs, native save states or configuration.

The archive preserves raw measurements, not just conclusions. Source revisions and
remaining limitations belong in the supplied research note and comparison report.
"""

import argparse
import hashlib
import json
from pathlib import Path
import zipfile


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def sibling(root, name):
    if not isinstance(name, str) or not name or Path(name).name != name or name in (".", "..") or "\\" in name:
        raise ValueError("Evidence must use sibling filenames.")
    path = root / name
    if path.is_symlink() or path.resolve().parent != root.resolve() or not path.is_file():
        raise ValueError("Missing or redirected evidence file: " + name)
    return path


def package(capture, comparison, output, note=None, extra_captures=()):
    capture, comparison, output = (Path(p).resolve() for p in (capture, comparison, output))
    metadata = json.loads(sibling(capture, "metadata.json").read_text(encoding="utf-8-sig"))
    report = json.loads(sibling(comparison, "report.json").read_text(encoding="utf-8-sig"))
    if (report["movieSha256"] != metadata["movie_sha256"] or report["romSha1"] != metadata["rom_sha1"] or
            report["referenceSha256"] != metadata["trace_sha256"]):
        raise ValueError("Comparison and original capture have different provenance.")
    files = {"original/metadata.json": capture / "metadata.json", "xsharp/report.json": comparison / "report.json"}

    def measured(name, expected):
        path = sibling(capture, name)
        if sha256(path) != expected:
            raise ValueError("Original measurement hash mismatch: " + name)
        files["original/" + name] = path

    measured("frames.csv", metadata["trace_sha256"])
    for key in ("scene_memory", "rng_calls", "player_control", "camera_control", "camera_writes"):
        if key in metadata:
            measured(metadata[key]["file"], metadata[key]["sha256"])
    if "floor_trace" in metadata:
        measured("floor-writes.csv", metadata["floor_trace"]["writes_sha256"])
    # Explicit allowlists prevent native Core states, movies containing them,
    # ROMs, firmware, emulator configuration and arbitrary adjacent files leaking in.
    for name in ("capture.lua",):
        if (capture / name).is_file():
            files["original/" + name] = sibling(capture, name)
    for index, extra in enumerate(extra_captures):
        extra = Path(extra).resolve()
        data = json.loads(sibling(extra, "metadata.json").read_text(encoding="utf-8-sig"))
        if any(data[key] != metadata[key] for key in ("movie_sha256", "rom_sha1", "trace_sha256")):
            raise ValueError("Additional capture has different movie/ROM/frame-trace provenance.")
        prefix = f"original-extra/{index}/"
        files[prefix + "metadata.json"] = extra / "metadata.json"
        artifacts = [("frames.csv", data["trace_sha256"])]
        for key in ("scene_memory", "rng_calls", "player_control", "camera_control", "camera_writes"):
            if key in data:
                artifacts.append((data[key]["file"], data[key]["sha256"]))
        if "floor_trace" in data:
            artifacts.append(("floor-writes.csv", data["floor_trace"]["writes_sha256"]))
        for name, expected in artifacts:
            path = sibling(extra, name)
            if sha256(path) != expected:
                raise ValueError("Additional measurement hash mismatch: " + name)
            files[prefix + name] = path
        if (extra / "capture.lua").is_file():
            files[prefix + "capture.lua"] = sibling(extra, "capture.lua")
    for name in ("comparison.csv", "scene-comparison.csv", "graphics-comparison.csv",
                 "camera-bounds-comparison.csv", "motion-audit.json",
                 "original-entities.jsonl.gz", "xsharp-entities.jsonl.gz", "xsharp-rng-calls.csv",
                 "player-animation-control.csv", "state-replay-difference.json"):
        if (comparison / name).is_file():
            files["xsharp/" + name] = sibling(comparison, name)
    if note is not None:
        note = Path(note).resolve()
        files["research/notes.md"] = note
    here = Path(__file__).resolve().parent
    for name in ("capture_bizhawk_movie.py", "package_movie_evidence.py", "normalize_x2_decode_cpu_trace.py",
                 "sync_x2_research.py", "validate_movie_clip_inputs.py", "extract_x2_camera_bounds_fixture.py", "audit_movie_motion.py"):
        files["tools/" + name] = here / name
    host = here.parent / "XSharp.MovieParity"
    for path in sorted(host.glob("*.cs")):
        files["tools/XSharp.MovieParity/" + path.name] = path
    repository = here.parents[1]
    for name in ("docs/x2-runtime-research.md", "MegaEDXCore/Research/mmx2-usa-runtime.json",
                 "MegaEDXCore/MegaEDX/Mmx2RuntimeResearch.cs", "XSharpShared/Engine/Parity/X2SceneMemory.cs"):
        files["source/" + name] = repository / name
    for name in ("README.md", "docs/physics.md", "docs/physics-stag-calibration.md", "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
                 "XSharp/Engine/Collision/SpriteCollider.cs", "XSharpShared/Engine/PlayerPhysicsProfile.cs",
                 "XSharpShared/Engine/MegaManX2PhysicsProfile.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
                 "XSharp.Tests/PlayerPhysicsTests.cs", "XSharp.Tests/Mmx2RuntimeResearchTests.cs",
                 "docs/physics-walking-stop.md", "docs/physics-camera-bound-transitions.md", "docs/physics-demo-motion-verification.md", "docs/physics-camera-partial-requests.md",
                 "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/ICameraConstraintRequestObserver.cs",
                 "XSharp.Gameplay.X2/Module.cs", "XSharp.Gameplay.X2/CameraBoundsController.cs",
                 "XSharp.Gameplay.X2/X2CameraBoundsControl.cs", "XSharp.Tests/X2CameraBoundsTests.cs",
                 "XSharp.Tests/CameraConstraintObserverTests.cs", "XSharp.Tests/X2SceneMemoryTests.cs",
                 "XSharp.Tests/Fixtures/X2/stag-camera-bounds.json.gz", "XSharp.Tests/Fixtures/X2/stag-camera-bounds-source.json",
                 "XSharp.Tests/Fixtures/X2/stag-platform-contact.json", "XSharp.Tests/Fixtures/X2/stag-right-floor-probe.json",
                 "XSharp.Tests/Fixtures/X2/stag-upper-wall-kick.json"):
        if (repository / name).is_file():
            files["source/" + name] = repository / name
    manifest = {
        "schema": "xsharp-movie-investigation-v1",
        "movie": metadata["movie"], "movie_sha256": metadata["movie_sha256"], "rom_sha1": metadata["rom_sha1"],
        "scope": "Recorded measurements and comparison diagnostics; not a full-scene parity certificate. No ROM, firmware, native state, input movie or emulator configuration is included. Capture scripts may retain original absolute paths as historical evidence; use the bundled capture CLI for a fresh run.",
        "files": [{"path": name, "bytes": path.stat().st_size, "sha256": sha256(path)} for name, path in sorted(files.items())],
    }
    if output.exists():
        raise FileExistsError(output)
    output.parent.mkdir(parents=True, exist_ok=True)
    # Exclusive creation prevents silently replacing an earlier investigation.
    with zipfile.ZipFile(output, "x", compression=zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for name, path in sorted(files.items()):
            archive.write(path, name)
        archive.writestr("manifest.json", json.dumps(manifest, indent=2) + "\n")
    verify(output)
    return manifest


def verify(path):
    """Validate every archived byte and reject unlisted entries without extracting files."""
    with zipfile.ZipFile(path) as archive:
        manifest = json.loads(archive.read("manifest.json"))
        if manifest["schema"] != "xsharp-movie-investigation-v1":
            raise ValueError("Unsupported evidence schema.")
        expected = [entry["path"] for entry in manifest["files"]] + ["manifest.json"]
        if len(set(expected)) != len(expected) or sorted(expected) != sorted(archive.namelist()):
            raise ValueError("Duplicate, missing or unlisted archive entries.")
        for entry in manifest["files"]:
            digest = hashlib.sha256()
            size = 0
            with archive.open(entry["path"]) as stream:
                for block in iter(lambda: stream.read(1024 * 1024), b""):
                    digest.update(block)
                    size += len(block)
            if size != entry["bytes"] or digest.hexdigest().upper() != entry["sha256"]:
                raise ValueError("Archived evidence hash mismatch: " + entry["path"])
    return manifest


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    subcommands = parser.add_subparsers(dest="command", required=True)
    export = subcommands.add_parser("export")
    for argument in ("capture", "comparison", "output"):
        export.add_argument("--" + argument, type=Path, required=True)
    export.add_argument("--note", type=Path)
    export.add_argument("--extra-capture", type=Path, action="append", default=[], help="Additional independently captured windows of the same unmodified movie/frame trace.")
    check = subcommands.add_parser("verify")
    check.add_argument("archive", type=Path)
    args = parser.parse_args()
    result = verify(args.archive) if args.command == "verify" else package(args.capture, args.comparison, args.output, args.note, args.extra_capture)
    print(f"Verified {len(result['files'])} evidence files for {result['movie']}.")
