"""R48 and B52. Extra private X3 captures with the wall input clock corrected."""
import argparse
from functools import partial
from pathlib import Path

import linux_x3_kaiser_live as live

END = 7750
MOVES = (*live.ascent.INPUTS, (END-live.ascent.LAST, "."))
WORKER = (*live.SITES, 0x0096F6, 0x01F322, 0x3FE2D3, 0x3FE21B)
EXTRA = r"""
    if a==0x04CF38 and r.D==0xD58 and b(0xD62)==0x5F then
     for j=149,163 do states[now+j]=true end
     for j=304,433 do states[now+j]=true end
    end
"""
SNAPSHOTS = frozenset((live.FIRST, 4744, *range(4950, 5008), 6349, *range(6398, 6405),
                       *range(6465, 6470), *range(6549, 6554), *range(6573, 6580), *range(6588, 6594)))


def script(folder, mode, *, sites, delay, edge):
    """Leave the WRAM controls and all earlier inputs identical to the unadjusted run."""
    source = live.script(folder, mode)
    for old, new in (
        ("    if a==0x059A6E", EXTRA+"    if a==0x059A6E"),
        (live.ascent.program(live.INPUTS), live.ascent.program(MOVES)),
        (f"=={live.LAST})", f"=={END})"),
        (f"for n=1,{live.LAST} do", f"for n=1,{END} do"),
        ("     if t<185 then", f"     t=math.max(1,t-{delay})\n     if t<{edge} then"),
        (",".join(map(hex, live.SITES)), ",".join(map(hex, sites))),
        ("local states={[4088]=true}", "local states={"+",".join(f"[{n}]=true" for n in sorted(SNAPSHOTS))+"}"),
    ):
        live.require(source.count(old) == 1, "Changed starting script")
        source = source.replace(old, new)
    return source


def trial(early):
    """Both hold Y through 6582. The second jumps 20 player visits earlier."""
    live.require(type(early) is bool, "Expected a Boolean route choice")
    delay, edge = (29, 205) if early else (49, 185)
    sites = (*WORKER, 0x04CF0E, 0x04CF19) if early else WORKER
    observer = partial(script, sites=sites, delay=delay, edge=edge)
    return live.Trial(END, sites, SNAPSHOTS, observer, delay, edge)


TRIALS = {"timed": trial(False), "lift": trial(True)}


def read_pair(base, name):
    live.require(name in TRIALS, "Unknown control")
    return live.pairs(live.private(base)/name, TRIALS[name])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--route", required=True, choices=TRIALS)
    parser.add_argument("--capture", action="store_true")
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=7200)
    args = parser.parse_args()
    base = live.private(args.base)
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("--capture requires BizHawk 2.11, X3 USA and the CX4 firmware")
        destination = live.private(base/args.route)
        for mode in live.MODES:
            live.capture(destination/mode, args.emulator, args.rom, args.cx4, mode, args.timeout, TRIALS[args.route])
    folder, raw, visits, pixels, warnings = read_pair(base, args.route)
    print(END+1, "images and domain hashes per run,", len(raw)//live.SIZE, "room records,",
          len(visits), "callbacks,", sum(1 for _ in live.events(folder, END)), "device rows", warnings)
    print("Complete RGBA", pixels)
    for name in live.PRODUCTS:
        print(name, live.audit.digest(folder/name))


if __name__ == "__main__":
    main()
