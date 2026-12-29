"""Controlled continuation after X2 Slope Jumps. A logical visit runs through the HUD HP acknowledgement."""

import argparse
import json
from pathlib import Path
import sys

import linux_x2_pararoid_order as room
import native_object_programs as programs
from annotated_routines import load_game
from linux_movie_audit import require
from native_probe import C, M, X
from native_x2_moth_hold import BINDINGS
from native_x2_moth_scraps import BODY, PLAYER, observe, point, pose, source
from test_x2_bank04_pararoid import JUNK, chassis
from test_x2_pararoid_tube import AFTER, CELLS

GUARD, CENTER, ARM = 0x0D98, 0x0E58, 0x0ED8
END = 1240


def checkpoint(image, data, at):
    """Use the generated actor links, observed low WRAM and the last four chassis positions."""
    require(541 <= at <= 915, "Use an active chassis in the observed turn")
    p = chassis(image, False)
    p.d = 0
    p.p |= M | X
    p.run(0x00CE41, limit=1500)
    p.put(0x7F5E, 0)
    for addr, value in zip(CELLS, AFTER, strict=True):
        p.put(addr, value, 2)
    for addr, value in enumerate(room.block(data, at)):
        p.put(addr, value)
    for i, mask in enumerate(BINDINGS):
        p.put(0x7EFFC0+i, mask)
    # $04:CD15 reads the shared ID $12 resource. The body changes resource later.
    stages, _ = programs.directory(image, programs.PROFILES["X2"].root)
    require(p.byte(0x1F18) == 4, "Expected the first room load set")
    start = programs.snes(stages[1]["selectors"][p.byte(0x1F18)])
    pos = start+6
    require(pos == 0x2AB569 and p.byte(pos) == 0x12, "Changed room slot resource")
    tile = p.word(pos+1) >> 4
    p.put(0x7F8212, tile & 255)
    p.put(0x7F8312, (tile >> 8) | (p.byte(pos+5) >> 3) | 32)
    # $04:84EF..8507 rotates the four entries. Only relative ages are observable here.
    cursor = p.byte(0x7FCD90)
    for age in range(4):
        addr = 0x7FCD91 + ((cursor-age*4) & 15)
        row = room.block(data, at-age)
        for displacement, coordinate in ((0, 5), (2, 8)):
            p.put(addr+displacement, room.u16(row, JUNK+coordinate), 2)
    p.put(0x7FCDB7, p.byte(BODY+39))
    require((p.byte(BODY+10), p.byte(JUNK+10), p.word(JUNK+51)) == (18, 20, BODY),
            "The actor pair changed")
    return p


def keys(n, jump=True):
    if n <= 1110:
        return room.held(n, turn=True)
    if n <= 1192:
        return 0x0200
    return 0x8000 if jump and 1231 <= n <= END else 0


def measure(p, checks):
    """Observe each player test before the subtraction on both axes. The second axis can be skipped."""
    original = p.trace.watch
    owner = horizontal = vertical = None

    def before(pc):
        nonlocal owner, horizontal, vertical
        original(pc)
        if pc == 0x08D76E:
            require((p.m, p.ix, p.x) == (8, 16, PLAYER), "Different comparison target")
            owner, horizontal, vertical = p.d, None, None
        elif owner is not None and pc in (0x08D902, 0x08D949):
            require((p.m, p.ix, p.d) == (16, 16, 0), "Changed axis arithmetic")
            if pc == 0x08D902:
                horizontal = p.word(4), p.a
            else:
                vertical = p.word(6), p.a
        elif pc == 0x08D772:
            require(owner == p.d, "Lost contact owner across the descriptor test")
            checks.append((owner, horizontal, vertical, bool(p.p & C)))
            owner = None

    p.trace.watch = before


def advance(p, pad, checks=None):
    p.put(0xA8, pad, 2)
    for a in (0xA4, 0xA5, 0xA6, 0xA7, 0x09D3, *range(0xE8, 0xEE), 0x1F38):
        p.put(a, 0)
    events = observe(p)
    if checks is not None:
        measure(p, checks)
    p.run(0x0098EE, stop={0x009902}, limit=90000)
    require(p.pc == 0x009902 and 0x0098FB in p.trace, "Incomplete encounter pass")
    trace, p.trace = p.trace, []
    p.run(0x00D564, stop={0x00D569})
    require(p.pc == 0x00D569, "Incomplete HP acknowledgement")
    return source(events), trace


def differences(p, row):
    return [addr for addr in (0x09CC, *range(0x09D6, 0x1D18)) if p.byte(addr) != row[addr]]


def actors(p, d):
    return pose(p, d), point(p, d), p.word(d+32), p.byte(d+38)


def shot_keys():
    """Exactly the 1,240 controller words after the original 568 recorded inputs."""
    return tuple(keys(n) for n in range(1, END+1))


def paired(shot):
    """Bind the continuation to these inputs in two renderer configurations."""
    pads = shot_keys()
    low, domains, states, normal = room.receipt(shot/"normal", "normal", pads=pads)
    other, fields, rows, objects = room.receipt(shot/"objects", "objects", pads=pads)
    require((other, fields, rows) == (low, domains, states), "Different simulation in objects-only run")
    for n in range(1, END+1):
        current = room.block(low, n)[0x09CC]
        require(current == (room.block(low, n-1)[0x09CC]+1) & 255, f"Changed logic tick +{n}")
    return low, domains, states, {"normal": normal, "objects": objects}


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--shot", type=Path, required=True, help="Two private renderer runs")
    cli.add_argument("--capture", action="store_true", help="Run fresh captures before comparing")
    cli.add_argument("--timeout", type=int, default=1800)
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    args = cli.parse_args()
    base = room.private(args.shot)
    if args.capture:
        require(sys.platform == "linux" and args.emulator and args.emulator.name == "EmuHawk.exe"
                and args.emulator.is_file() and args.movie and args.rom and args.cx4 and args.timeout > 0,
                "Supply a local BizHawk 2.11 installation, X2 movie, ROM and firmware")
        require(not base.exists(), "Select a new private directory")
        require(load_game("X2") == args.rom.read_bytes(), "Check XSHARP_TEST_ROM_X2")
        base.mkdir(mode=0o700, parents=True)
        for view in ("normal", "objects"):
            room.capture(base/view, view, args.emulator, args.movie, args.rom, args.cx4,
                         args.timeout, pads=shot_keys())
    _, _, _, warnings = paired(base)
    print(json.dumps(dict(continuation=END, warnings=warnings), indent=2))


if __name__ == "__main__":
    main()
