"""Check exported animation data directly against the headerless, revision-checked image."""

import json
from pathlib import Path
import struct


def validate_palette_programs(entries, game, stage, image):
    # Work in file offsets. The original program directory is in bank 05/85.
    # See docs/levels/native-level-animation.md for the corresponding CPU addresses.
    checked = set()

    def word(offset):
        return struct.unpack_from("<H", image, offset)[0]

    def compare(path, field, actual, expected):
        if actual != expected:
            raise ValueError(f"{game}/{stage:02} {path} {field}: expected {expected}, got {actual}")

    def check_frames(path, selector):
        data = json.loads(entries[path])
        frames = data["Frames"]
        sunset = path == "animations/gator-sunset.json"
        if sunset:
            compare(path, "stage", (game, stage), ("X2", 8))
            first, count = 80, 32
        else:
            directory = 0x28022 if game == "X1" else 0x28000
            header = 0x20000 + word(directory + selector * 2)
            if game == "X1":
                first, count, start = image[header], 16, header + 1
            else:
                first, count, start = image[header] // 2, image[header + 1], header + 2

        compare(path, "FirstColor", data["FirstColor"], first)
        if not 1 <= len(frames) <= 2048:
            raise ValueError(f"{game}/{stage:02} {path} invalid frame count")
        for i, frame in enumerate(frames):
            if sunset:
                offset = word(0x371A0 + i * 2)
                if offset >= 0x8000:
                    raise ValueError(f"{game}/{stage:02} {path} extra frame {i}")
                duration, colors = 1201, 0x2B100 + offset
            else:
                record = start + 3 * i
                duration = image[record]
                if not duration:
                    raise ValueError(f"{game}/{stage:02} {path} extra frame {i}")
                colors = (0x58000 if game == "X3" else 0x20000) + word(record + 1)
            compare(path, f"frame {i} duration", frame["Duration"], duration)
            compare(path, f"frame {i} colors", frame["Colors"], list(struct.unpack_from(f"<{count}H", image, colors)))

        if sunset:
            compare(path, "terminator", word(0x371A0 + len(frames) * 2) >= 0x8000, True)
            compare(path, "LoopFrame", data["LoopFrame"], -1)
        else:
            end = start + 3 * len(frames)
            compare(path, "terminator", image[end], 0)
            # The displacement is relative to the low byte of the signed offset.
            displacement, = struct.unpack_from("<h", image, end + 1)
            compare(path, "loop destination", start + 3 * data["LoopFrame"], end + 1 + displacement)

    for row in json.loads(entries["entities/entities.json"]):
        if row["ClassName"] != "env_palette_animation":
            continue
        props = row["Properties"]
        for field in ("Program", "AlternateProgram"):
            path = props.get(field)
            if not path:
                continue
            selector = None if path == "animations/gator-sunset.json" else int(Path(path).stem.split("-")[-1], 16)
            if path not in checked:
                check_frames(path, selector)
                checked.add(path)
            # Inventory swaps use the primary program's region. The stage 07
            # overlay and the sunset are separate controllers with custom gates.
            if field != "Program" or selector is None:
                continue
            if game == "X1":
                left, right = word(0x36324 + selector * 2), word(0x36360 + selector * 2)
                top, bottom = 0, 32767
            elif game == "X2" and stage == 7 and selector == 0x21:
                left, right, top, bottom = 2560, 5312, 0, 32767
            else:
                table = 0x36E5B if game == "X2" else 0x35BE1
                left, right, top, bottom = struct.unpack_from("<4H", image, table + selector * 8)
            box = props["ActivationBounds"]
            bounds = tuple(float(box["origin"][axis]) + float(box[edge][axis])
                           for axis in "xy" for edge in ("mins", "maxs"))
            compare(path, "ActivationBounds", bounds, (left, min(right, 32767), top, min(bottom, 32767)))

    for path in entries:
        if (path.startswith("animations/palette-") or path == "animations/gator-sunset.json") and path not in checked:
            raise ValueError(f"{game}/{stage:02} unreferenced palette program {path}")
