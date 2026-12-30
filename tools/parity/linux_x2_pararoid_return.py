"""B164 and B165. A continuous second-room visit with the X2 USA Slope Jumps prefix.

All inputs after the prefix are synthetic. Keep captures outside both repositories.
"""
import argparse
from collections import Counter
import json
from pathlib import Path

import linux_x2_pararoid_order as room
from linux_movie_audit import require
from linux_x2_water import private, u16


FIRST, RISE, LAST = 4100, 4355, 5075
PARENT, BODY = 0xDD8, 0xD18
MAIN = (0xD58, 0xD98, 0xE18, 0xE58, 0xE98, 0xED8, 0xF18)
GROUP = (PARENT, *MAIN)
ROLES = dict(zip((room.PARENT, room.CHASSIS, *room.MAIN), (PARENT, BODY, *MAIN), strict=True))
RANK = {ROLES[slot]: n for n, slot in enumerate(room.HOST)}
VIEWS = ("normal", "objects")
DATA = room.DATA.with_name("b164-pararoid-return.json")
HASHES = {
    "low.bin": "8EADB476B46ACBF1C539B1DA96947105A5FAF0C9F8DAD9BA1389DCADA9716494",
    "domains.csv": "045D83D9AD5BFB4A0066FAB8F794F42E06893BC37FF41E050B823B5B2B5D568E",
    "frames.csv": "81D938E8F6640573762A308625E4AE5C67846CD1259272AF33BC0D7CC23F4A13",
    "logic.csv": "EA79BC41F50009BD83DF24505B39C2904D57B65537839BE76D3B6A120090C412",
    "ports.csv": "996F5C04AE404BD48A0284570F06CF4F59D245D09E02CE75C46FF6326014009A",
}


def controller():
    """Extend the first encounter with held direction, jump, dash and shot buttons."""
    right, left, down, dash, jump, shot = 0x100, 0x200, 0x400, 0x80, 0x8000, 0x4000
    dr, jr, jl = right | dash, right | dash | jump, left | dash | jump
    approach = (
        (right, 748), (left | down, 65), (down, 233), (right, 121),
        (dr, 4), (jr, 39), (dr, 12), (right, 13), (jr, 47), (right, 18),
        (jr, 50), (dr, 25), (right, 102), (dr, 27), (right, 44), (down, 132),
        (left, 404), (jl, 46), (left, 23), (jl, 42), (left, 141), (down, 102), (right, 450),
    )
    keys = room.controller(False, None) + tuple(key for key, n in approach for _ in range(n))
    keys += (0, right | shot)*20 + (right,)*180 + (0,)*820
    require(len(keys) == LAST, "Check the second-room continuation")
    return keys


def samples(base):
    """Bind both render paths to the same recording, observer version and machine history."""
    pads = controller()
    runs = [room.receipt(base/view, view, pads=pads, first=FIRST) for view in VIEWS]
    require(runs[0][:3] == runs[1][:3], "Simulation depends on the render option")
    for name, digest in HASHES.items():
        require(room.fingerprint((base/"normal"/name).read_bytes()) == digest, "Changed " + name)
    return runs[0][0], runs[0][1], [r[3] for r in runs]


def check_slots(low):
    def actor(step, slot):
        return room.block(low, step)[slot:slot+64]

    # Previously occupied enemy slots. The parasite now runs after its own chassis.
    for slot, kind, freed in ((0xD18, 11, 4149), (0xD58, 11, 4149),
                              (0xD98, 2, 4151), (0xE18, 11, 4149)):
        old = actor(freed-1, slot)
        require(old[0] and old[10] == kind and not actor(freed, slot)[0], "Missing slot reuse")
    require(not actor(4112, PARENT)[0] and actor(4113, PARENT)[10:12] == bytes((0x12, 1)),
            "Different marker admission")
    require(not actor(4162, BODY)[0] and actor(4163, BODY)[10:12] == bytes((0x14, 2)) and
            u16(actor(4163, BODY), 0x33) == PARENT, "Different chassis owner")
    for slot, tag in zip((*MAIN, 0xF58, 0xF98), (0x15, 0x215, 0x615, 0x414, 0x415,
                                               0x815, 0xA15, 0x614, 0xC15), strict=True):
        part = actor(4164, slot)
        require(not actor(4163, slot)[0] and part[0] and u16(part, 10) == tag and u16(part, 0x33) == BODY,
                f"Changed child or owner at {slot:04X}")


def roles(step, actors):
    """Do not identify a prior occupant by the recycled direct page alone."""
    if step < 4164:
        return ()
    require(not any(a.owner in (BODY, 0xF98) or a.owner == 0xF58 and step < 4185 for a in actors),
            f"Unexpected body or transient actor in command +{step}")
    members = tuple(a for a in actors if a.owner in GROUP)
    slots = [a.owner for a in members]
    require(slots == [s for s in (*MAIN, PARENT) if s in slots] and
            all(a.queue == (6 if a.owner == PARENT else 4) for a in members),
            f"Changed part order or queue +{step}")
    require(bool(slots) == (step >= RISE), f"Changed vertical admission +{step}")
    return members


def frames(base, low, domains, *, raster=True):
    """Yield commands with their following display. The last command has no following image."""
    folder = base/"normal"
    image = (folder/"source.sfc").read_bytes()
    logic, ports = (room.records(folder, name+".csv", LAST, first=FIRST) for name in ("logic", "ports"))
    for s in range(FIRST, LAST+1):
        w, previous = room.block(low, s), room.block(low, s-1)
        require(w[0x9CC] == (previous[0x9CC]+1) & 255, f"Changed logic tick +{s}")
        require([(p["address"]-0x60000, p["value"]) for p in ports[s]] == list(room.WRITES)
                and all(p["clock"] == previous[0x9CC] for p in ports[s]), f"Unexpected PPU state +{s}")
        actors, reserve = room.command(folder, s, w, logic[s])
        members = roles(s, actors)
        if s == LAST:
            break
        oam, cgram, vram = room.decode(folder, s+1, domains[s+1+room.START])
        packed, entries = room.projection(image, w, actors, reserve, oam)
        poses = {f"{a.owner:X}": [a.group, a.pose, a.attr, a.x, a.y,
                                 sum(p.owner == a.owner for p in packed)] for a in members}
        row = dict(step=s, commands=len(actors), accepted=len(packed), poses=poses)
        if raster and s >= RISE:
            objects, cols, rejected = room.fetch_rows(entries)
            points, cut = room.coverage(entries, vram, rejected)
            plane = room.Plane(w, vram, cgram)
            row.update(room.measure(s, entries, packed, plane, points, rejected, cut,
                                    room.views(base, s, VIEWS), crowd=GROUP, rank=RANK))
            row.update(maxObj=objects, maxTiles=cols, clippedRows=len(rejected), clippedPixels=len(cut))
        yield row


def report(rows):
    require([r["step"] for r in rows] == list(range(FIRST, LAST)), "Missing display pair")
    rising = rows[RISE-FIRST:]
    actors = room.by_actor(rising, GROUP)
    for key, info in actors.items():
        first = next(r for r in rising if key in r["poses"])
        info["first"] = first["poses"][key]
        peak = max(r["poses"][key][-1] for r in rising if key in r["poses"])
        info["maxCells"] = [peak, next(r["step"] for r in rising
                                      if key in r["poses"] and r["poses"][key][-1] == peak)]
        shown = next(r for r in rising if r["masks"].get(key, [0]*3)[2])
        info["firstVisible"] = shown["masks"][key]
    counts, changes = Counter(), Counter()
    for r in rising:
        counts.update(r["counts"])
        changes.update(r["changes"])
    first = next((r for r in rising if r["changes"]), None)
    return dict(views=list(VIEWS), producers=[FIRST, LAST], paired=len(rows),
                commands=sum(r["commands"] for r in rows), accepted=sum(r["accepted"] for r in rows),
                raster=[RISE, LAST-1], actors=actors, pairs=room.overlap(rising), counts=dict(counts),
                maxObjects=max(r["maxObj"] for r in rising), maxTiles=max(r["maxTiles"] for r in rising),
                overflow=room.boundaries(rising, lambda r: r["clippedRows"]),
                clippedRows=sum(r["clippedRows"] for r in rising),
                clippedPoints=sum(r["clippedPixels"] for r in rising),
                hypothetical=dict(complete=room.boundaries(rising, lambda r: r["complete"]),
                                  changed=room.boundaries(rising, lambda r: r["changes"]),
                                  first=[first["step"], first["changes"]] if first else [],
                                  counts=dict(changes)))


def verify(base):
    low, domains, warnings = samples(base)
    check_slots(low)
    return report(list(frames(base, low, domains))), warnings


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    for key in ("movie", "emulator", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    args = parser.parse_args()
    base = private(args.base)
    if args.capture:
        if not all((args.movie, args.emulator, args.rom, args.cx4)):
            parser.error("Capture requires --movie, --emulator, --rom and --cx4")
        for view in VIEWS:
            room.capture(base/view, view, args.emulator, args.movie, args.rom, args.cx4,
                         5400, pads=controller(), first=FIRST)
    evidence, warnings = verify(base)
    if args.write:
        DATA.write_text(json.dumps(evidence, sort_keys=True, indent=2)+"\n", encoding="utf-8")
    require(evidence == json.loads(DATA.read_bytes()), "Different second encounter")
    print(f"Verified {evidence['paired']} command/display pairs and {LAST-RISE} detailed displays. {warnings}")


if __name__ == "__main__":
    main()
