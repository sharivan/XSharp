"""B98/B99. Two private controller continuations from the first X2 S-38 defeat."""

import argparse
import json
from pathlib import Path
import sys

from annotated_routines import load_game
from linux_movie_audit import require
import linux_x2_pararoid_order as room


END = 1230
# Through +1147 inclusive, same 1,716 observations as the original B164 control.
FIRST_ROOM = "71CCAC2B6398F7CB4CBF42BE2032012CB491396A36FFFF1F1BD28547F9223725"
VIEWS = ("normal", "objects")


def pads(jump):
    require(type(jump) is bool, "Select the walk or jump explicitly")
    return room.controller(False, None) + tuple(
        0x8100 if jump and n <= 1178 else 0x0100 for n in range(1148, END+1))


def first(jump):
    # The common walk prefix also covers the B98 last blast and item generation.
    return 1147 if jump else 938


def collect(base, jump):
    """Require identical simulation in both renderer passes and the B164 prefix."""
    inputs = pads(jump)
    begin = first(jump)
    normal, objects = (room.receipt(base/view, view, pads=inputs, first=begin) for view in VIEWS)
    low, domains, rows, warnings = normal
    require(objects[:3] == normal[:3], "Renderer mismatch in low WRAM, domains or frame counters")
    require(room.fingerprint(low[:(room.START+room.LAST+1)*room.BLOCK]) == FIRST_ROOM,
            "Changed first encounter before the route split")
    for n in range(1, END+1):
        require(room.block(low, n)[0x9CC] == (room.block(low, n-1)[0x9CC]+1) & 255,
                f"Changed logic visit +{n}")
    return low, domains, rows, {"normal": warnings, "objects": objects[3]}


def pair(root):
    """Check that only the new controller words can affect post-split results."""
    walk = collect(root/"b99walk", False)
    jump = collect(root/"b99jump", True)
    common = room.START+room.LAST+1
    require(all(walk[i][:common] == jump[i][:common] for i in (1, 2)),
            "Pre-contact domains or input states diverged before the split")
    return walk, jump


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--root", type=Path, required=True, help="Private parent of b99walk and b99jump")
    cli.add_argument("--capture", action="store_true")
    cli.add_argument("--timeout", type=int, default=2700)
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    args = cli.parse_args()
    root = room.private(args.root)
    if args.capture:
        require(sys.platform == "linux" and args.emulator and args.emulator.name == "EmuHawk.exe"
                and args.emulator.is_file() and args.movie and args.rom and args.cx4 and args.timeout > 0,
                "Supply local BizHawk 2.11, Slope Jumps, X2 and CX4 paths")
        require(load_game("X2") == args.rom.read_bytes(), "Check XSHARP_TEST_ROM_X2")
        paths = [root/"b99walk", root/"b99jump"]
        require(not any(p.exists() or p.is_symlink() for p in paths), "Choose unused private folders")
        for path, jump in zip(paths, (False, True), strict=True):
            path.mkdir(mode=0o700, parents=True)
            for view in VIEWS:
                room.capture(path/view, view, args.emulator, args.movie, args.rom, args.cx4,
                             args.timeout, pads=pads(jump), first=first(jump))
    walk, jump = pair(root)
    print(json.dumps(dict(continuation=END, walk=walk[3], jump=jump[3]), indent=2))


if __name__ == "__main__":
    main()
