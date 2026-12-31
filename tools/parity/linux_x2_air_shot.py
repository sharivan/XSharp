"""X2 full armor. Stop the private Basic Movements movie after entry and supply new inputs.

Only equipment is written. Run normal and paused in separate private directories.
The comparisons cover a short input test and do not qualify the original movie.
"""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import csv
from struct import pack

from extract_player_armor_pose_map import native_pixels

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private
from player_armor_pose_probe import player_armor_pose_probe

MOVIE = "5DB6993E2E0C3361C770323C405470F2514C47804973482123616CD677120C50"
LENGTH = 6842
LAST = 822
MODES = {"normal": "normal", "paused": "paused-a"}


def script(folder, mode):
    template = audit.render(folder, "X2", MODES[mode])
    require(template.count("local LAST = 60") == 1, "Review capture loop")
    template = template.replace("local LAST = 60", f"local LAST = {LAST}")
    template = template.replace(
        'assert(movie.isloaded() and (movie.mode()=="PLAY" or (i==LAST and movie.length()==i)),"Movie stopped early")',
        'assert(movie.isloaded()==(i<=1),"Unexpected movie state")')
    prefix = template[:template.index("sample(0)\n")]
    check = player_armor_pose_probe("X2")
    check = check[check.index(" local poses="):check.index(" local function reset(equipment)")]
    suffix = template[template.index('client.pause()\nput("verified"'):]
    return prefix + r'''
sample(0)
local ROOT=out:sub(1,-2)
local function step(name, pad)
 if pad~=nil then joypad.set(pad,1) end
 if STEP then client.unpause() end
 emu.frameadvance()
 if STEP then client.pause() end
 sample(emu.framecount())
end
if not STEP then client.unpause() end
step("entry")
assert(emu.framecount()==1 and movie.getreadonly() and b(0x1FAD)==2)
movie.stop()
assert(not movie.isloaded())
memory.write_u8(0x1FD0,15,"WRAM")
if not STEP then client.unpause() end
''' + check + r'''
for i=2,LAST do
 local first = i<511
 local tick = i - (first and 211 or 521)
 local air = first
 local charge = (air and 210 or 202)
 local fire = tick-charge
 local keys={Y=(tick>=0 and fire<0) or fire==(first and 23 or 24),
             B=air and tick>=202 and fire<80,Right=false,Left=false,A=false}
 captureStep(first and "air-full" or "ground-full",keys)
 assert(emu.framecount()==i and b(0x1FAD)==2 and b(0x1FD0)==15)
end
poses:close()
updates:close()
''' + suffix


def history(root):
    """Match the signed 8.8 displacements and five arm bytes in X2AirShotArmorTests."""
    with (root / "player-armor-pose-updates.csv").open() as f:
        rows = list(csv.DictReader(f))
    require([int(r["frame"]) for r in rows] == list(range(2, LAST + 1)), "Missing player update")
    origin = rows[210 - 2]
    result = []
    for first, last in ((420, 460), (721, 777)):
        digest = sha256()
        for row in rows[first-2:last-1]:
            image = int(row["image"]) & 127 if int(row["state"]) in (74, 76, 78, 80) else 0
            digest.update(pack("<ii5B", int(row["x"]) - int(origin["x"]), int(row["y"]) - int(origin["y"]),
                               image, *(int(row[k]) for k in ("counter", "phase", "first", "second"))))
        result.append(digest.hexdigest().upper())
    return result


def check_objects(normal, paused, rom):
    with (normal / "player-armor-poses.csv").open() as f:
        poses = sorted(csv.DictReader(f), key=lambda r: int(r["image"]))
    require([int(r["image"]) for r in poses] == list(range(82, 99)), "Expected all seventeen poses")
    lower, buffers = sha256(), sha256()
    all_poses, matching_poses, air_layers = sha256(), sha256(), sha256()
    highlights = []
    for row in poses:
        image, tick = int(row["image"]), int(row["cpu_frame"])
        require((int(row["sheet"]), int(row["armor"]), int(row["attributes"])) == (24, 15, 98),
                f"Wrong assembly or equipment at {tick}")
        for domain in ("OAM", "CGRAM", "VRAM"):
            name = f"{row['name']}-{domain}.bin"
            data = (normal / name).read_bytes()
            require(data == (paused / name).read_bytes(), f"Different {name}")
            buffers.update(data)
            if domain == "CGRAM":
                # OBJ row 1 at $120. Includes the transparent color.
                colors = data[288:320]
                if colors == rom[0x2C2A0:0x2C2C0]:
                    highlights.append(tick)
                else:
                    require(colors == rom[0x2B100:0x2B120], f"Unexpected palette at {tick}")

        expected, _, _ = native_pixels(rom, row, normal, include_player_parts=True)
        composite = {}
        for sheet in (0x18, 0x5D, 0x5F, 0x5E):
            layer, _, _ = native_pixels(rom, dict(row, sheet=sheet), normal)
            if image >= 95:
                # Include every covered sample on each of the four sheets.
                raw = bytes(layer.get((x, y), 0) for y in range(-32, 32) for x in range(-32, 32))
                require(raw.count(0) + len(layer) == len(raw), f"Clipped layer {sheet:02X} at {tick}")
                air_layers.update(raw)
            composite.update(layer)
        require(composite == expected, f"Layer order at {tick}")
        plane = bytes(expected.get((x, y), 0) for y in range(-32, 32) for x in range(-32, 32))
        require(plane.count(0) + len(expected) == len(plane), f"Clipped armor at {tick}")
        all_poses.update(plane)
        if image not in (95, 96, 98):
            matching_poses.update(plane)
        if image < 95:
            continue
        pieces = [(0x5F, -32)]
        if image in (95, 96):
            pieces.append((0x18, 4 if image == 95 else 22))
        for sheet, top in pieces:
            layer, _, _ = native_pixels(rom, dict(row, sheet=sheet), normal)
            lower.update(bytes(layer.get((x, y), 0) for y in range(top, 32) for x in range(-32, 32)))
    return dict(highlights=sorted(highlights), lower=lower.hexdigest().upper(), ppu=buffers.hexdigest(),
                air_layers=air_layers.hexdigest().upper(),
                all_poses=all_poses.hexdigest().upper(), matching_poses=matching_poses.hexdigest().upper())


def compare(normal, paused):
    normal, paused = private(normal), private(paused)
    require(normal != paused, "Expected two recordings")
    runs = [audit.read_run(folder, mode, "X2", LENGTH, visits=LAST + 1)
            for folder, mode in ((normal, "normal"), (paused, "paused-a"))]
    audit.compare(*runs, "paused-a")
    require(runs[0]["movie"] == MOVIE and runs[0]["rom"] == audit.REVISIONS["X2"], "Wrong movie or cartridge")
    for name in ("player-armor-poses.csv", "player-armor-pose-updates.csv"):
        require((normal / name).read_bytes() == (paused / name).read_bytes(), f"Different {name}")
    result = check_objects(normal, paused, (normal / "source.sfc").read_bytes())
    result.update(count=LAST+1, history=history(normal), core="BSNESv115+",
                  pixels=sha256("".join(runs[0]["pixels"]).encode()).hexdigest(),
                  domains=audit.digest(normal / "domains.csv"), warnings=[r["warnings"] for r in runs])
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=(*MODES, "compare"))
    parser.add_argument("folder", type=Path)
    parser.add_argument("--paused", type=Path)
    parser.add_argument("--movie", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--timeout", type=int, default=1800)
    args = parser.parse_args()
    folder = private(args.folder)
    if args.mode == "compare":
        require(args.paused is not None, "Provide the independent recording with --paused")
        print(json.dumps(compare(folder, args.paused), indent=2))
        return
    require(not folder.exists() and args.timeout > 0, "Expected a fresh private directory and positive timeout")
    require(all((args.movie, args.rom, args.cx4, args.emulator)), "Provide --movie, --rom, --cx4 and --emulator")
    require(audit.inspect(args.movie, args.rom, args.cx4) == ("X2", LENGTH) and audit.digest(args.movie) == MOVIE,
            "Use the private X2 Basic Movements source")
    audit.capture(folder, args.emulator, args.movie, args.rom, args.cx4, "X2", MODES[args.mode], args.timeout,
                  script_text=script(folder, args.mode), x11_shm=False)
    print(json.dumps(audit.playback_checks(folder, MODES[args.mode], "X2")))


if __name__ == "__main__":
    main()
