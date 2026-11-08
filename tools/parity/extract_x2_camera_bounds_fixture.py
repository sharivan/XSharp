"""Project a hash-verified X2 low-WRAM capture into a device-free camera-bound fixture.

The recorded camera/player coordinates are component-test inputs. They must not
be fed back into hosted movie playback as state corrections.
"""
import argparse
import gzip
import hashlib
import json
from pathlib import Path

ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
COLUMNS = [
    ("camera_x", 0x1E5D), ("camera_y", 0x1E60),
    ("player_x", 0x09DD), ("player_y", 0x09E0),
    ("previous_player_x", 0x09FA), ("previous_player_y", 0x09FC),
    ("min_x", 0x1E66), ("max_x", 0x1E68), ("min_y", 0x1E6A), ("max_y", 0x1E6C),
    ("requested_min_x", 0x1E6E), ("requested_max_x", 0x1E70),
    ("requested_min_y", 0x1E78), ("requested_max_y", 0x1E7E),
    ("transition_step", 0x1E62), ("follow_speed", 0x1E64),
    ("left_target", 0x1E84), ("right_target", 0x1E86),
    ("top_target", 0x1E80), ("bottom_target", 0x1E82),
]


def sha256(data):
    return hashlib.sha256(data).hexdigest().upper()


def extract(capture, output, source):
    capture, output, source = (Path(p).resolve() for p in (capture, output, source))
    if output == source or output.exists() or source.exists():
        raise FileExistsError("Choose two distinct new fixture/source paths.")
    metadata = json.loads((capture / "metadata.json").read_text(encoding="utf-8-sig"))
    scene = metadata["scene_memory"]
    if (metadata["rom_sha1"] != ROM_SHA1 or scene["layout"] != "x2-usa-low-wram-v1" or
            scene["bytes_per_frame"] != 8192 or scene["first_frame"] != 0 or
            scene["first_address"] != 0 or scene["domain"] != "WRAM"):
        raise ValueError("Unsupported ROM revision or scene-memory layout.")
    name = scene["file"]
    if Path(name).name != name or "\\" in name:
        raise ValueError("Scene memory must be a sibling filename.")
    data = (capture / name).read_bytes()
    if (len(data) != scene["frame_count"] * 8192 or sha256(data) != scene["sha256"] or
            sha256((capture / "frames.csv").read_bytes()) != metadata["trace_sha256"]):
        raise ValueError("Source measurement length/hash mismatch.")
    rows = []
    for frame in range(scene["frame_count"]):
        memory = data[frame * 8192:(frame + 1) * 8192]
        rows.append([frame, memory[0x09CC]] +
                    [int.from_bytes(memory[address:address + 2], "little") for _, address in COLUMNS])
    fixture = dict(movie=metadata["movie"], movie_sha256=metadata["movie_sha256"], rom_sha1=metadata["rom_sha1"],
        trace_sha256=metadata["trace_sha256"], scene_memory_sha256=scene["sha256"],
        scope="Isolated boundary-control inputs and expected limits. Original camera/player positions are inputs to this component test only; they must not drive the hosted replay.",
        initial_camera_hex=data[0x1E58:0x1E98].hex(),
        columns=["frame", "logic_counter"] + [name for name, _ in COLUMNS], rows=rows)
    compressed = gzip.compress((json.dumps(fixture, separators=(",", ":")) + "\n").encode("utf-8"), mtime=0)
    provenance = dict(schema="x2-camera-bounds-fixture-v1", file=output.name, sha256=sha256(compressed),
        movie=metadata["movie"], movie_sha256=metadata["movie_sha256"], rom_sha1=ROM_SHA1,
        trace_sha256=metadata["trace_sha256"], scene_memory_sha256=scene["sha256"], states=len(rows),
        generator="tools/parity/extract_x2_camera_bounds_fixture.py",
        word_addresses={name: f"7E:{address:04X}" for name, address in COLUMNS},
        logic_counter_address="7E:09CC", initial_camera_interval="7E:1E58..1E97",
        scope=fixture["scope"])
    output.parent.mkdir(parents=True, exist_ok=True)
    source.parent.mkdir(parents=True, exist_ok=True)
    with output.open("xb") as stream:
        stream.write(compressed)
    with source.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(provenance, stream, indent=2)
        stream.write("\n")
    print(f"Extracted {len(rows)} camera-bound states; SHA256={provenance['sha256']}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("capture", "output", "source"):
        parser.add_argument("--" + name, type=Path, required=True)
    args = parser.parse_args()
    extract(args.capture, args.output, args.source)
