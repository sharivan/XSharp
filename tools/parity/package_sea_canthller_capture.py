"""Build the Sea Canthller body regression from a passive BizHawk capture."""

import argparse
import csv
from collections import defaultdict
from pathlib import Path


def records(root, name):
    with (root / name).open(encoding="utf-8", newline="") as source:
        return list(csv.DictReader(source))


def signed16(value):
    value = int(value)
    return value - 0x10000 if value >= 0x8000 else value


def package(root, destination):
    actor = {row["frame"]: row for row in records(root, "actors.csv") if row["id"] == "41"}
    writes = defaultdict(list)
    for row in records(root, "maps.csv"):
        writes[row["frame"]].append(row)
    draws = defaultdict(list)
    sounds = {}
    for row in records(root, "dispatch.csv"):
        if row["pc"] in {"07DB49", "07DA0A"}:
            draws[row["frame"]].append(int(row["a"]) & 255)
        if row["pc"] in {"07D890", "07D986", "07DAEA"}:
            sounds[row["frame"]] = int(row["a"]) & 255

    result = []
    for inputs in records(root, "body-input.csv"):
        frame = inputs["frame"]
        original = actor[frame]
        draw = draws[frame]
        cue = sounds.get(frame, 0)
        map_writes = writes[frame] if cue == 0x5D else []
        if len(draw) > 2 or len(map_writes) > 1:
            raise ValueError(f"Unexpected body inputs or gate writes at frame {frame}")
        write = map_writes[0] if map_writes else {}
        result.append([
            frame, inputs["tick"], inputs["playerX"], inputs["attack"], inputs["cooldown"],
            *(draw + [-1] * (2 - len(draw))), original["x"], original["y"],
            signed16(original["vx"]), -signed16(original["vy"]), original["w35"],
            signed16(original["w39"]), original["w37"], cue,
            write.get("x", -1), write.get("y", -1), write.get("map", -1),
        ])
    if not result:
        raise ValueError("The capture did not contain any body updates")
    with destination.open("w", encoding="utf-8", newline="") as target:
        writer = csv.writer(target, lineterminator="\n")
        writer.writerow(("frame", "tick", "playerX", "partAttack", "cooldown", "rng0", "rng1",
                         "xRaw", "yRaw", "vxRaw", "vyRaw", "cursor", "heading", "magnitude",
                         "sound", "mapX", "mapY", "map"))
        writer.writerows(result)
    return len(result)


def package_projectiles(roots, destination):
    fields = ("frame", "id", "kind", "x", "y", "vx", "vy", "frameId", "script", "remaining",
              "flags", "life", "heading", "steeringTimer", "playerX", "playerY", "state")
    count = 0
    with destination.open("w", encoding="utf-8", newline="") as target:
        writer = csv.writer(target, lineterminator="\n")
        writer.writerow(("track", "initialize", *fields))
        track = 0
        for root in roots:
            slots = {}
            ticks = {}
            for shot in records(root, "projectiles.csv"):
                slot = shot["slot"]
                if shot["phase"] != "2":
                    slots.pop(slot, None)
                    continue
                initialize = slot not in slots
                if initialize:
                    track += 1
                    slots[slot] = track
                elif ticks[slot] == shot["tick"]:
                    continue
                ticks[slot] = shot["tick"]
                row = [int(shot[field]) for field in fields]
                row[5] = signed16(row[5])
                row[6] = -signed16(row[6])
                writer.writerow((slots[slot], int(initialize), *row))
                count += 1
    if not count:
        raise ValueError("The captures did not contain initialized projectiles")
    return count


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("capture", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--projectiles", type=Path, nargs="*", metavar="ADDITIONAL_CAPTURE",
                        help="Package projectile motion instead of the body.")
    parser.add_argument("--searchlight", type=Path, nargs="*", metavar="ADDITIONAL_CAPTURE",
                        help="Package searchlight transitions and effects instead of the body.")
    args = parser.parse_args()
    if args.searchlight is not None:
        fields = ("frame", "tick", "step", "angleWord", "bounces", "x", "y", "playerX", "playerY",
                  "camX", "camY", "health", "hurt", "command", "disabled", "teardown")
        with args.output.open("w", encoding="utf-8", newline="") as target:
            writer = csv.writer(target, lineterminator="\n")
            writer.writerow(("capture", *fields, "sound", "hit", "nextCommand", "draws"))
            for case, root in enumerate([args.capture, *args.searchlight]):
                events = defaultdict(set)
                for event in records(root, "searchlight.csv"):
                    events[event["frame"]].add(event["pc"])
                for sample in records(root, "searchlight-inputs.csv"):
                    sites = events[sample["frame"]]
                    sound = 0x73 if "03925D" in sites else 0x2D if "0392F2" in sites else 0
                    command = 0x40 if "039267" in sites else 0 if "03934B" in sites else -1
                    writer.writerow((case, *(sample[field] for field in fields), sound, int("03933B" in sites),
                                     command, int("039331" in sites)))
    elif args.projectiles is not None:
        print(f"Packaged {package_projectiles([args.capture, *args.projectiles], args.output)} projectile updates.")
    else:
        print(f"Packaged {package(args.capture, args.output)} original body updates.")


if __name__ == "__main__":
    main()
