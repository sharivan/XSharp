"""B432/B433. Follow the controlled Kaiser release with no climb input on X3 USA."""
import argparse
from pathlib import Path

import linux_x3_kaiser_live as live
import linux_x3_kaiser_release as release

FIRST = 7400
END = 9520
MOVES = (*live.ascent.INPUTS, (END - live.ascent.LAST, "."))
ENTRY = release.TRIALS["lift"]


def script(folder, mode):
    """Keep the two existing lethal-contact fixtures and extend only the observation."""
    source = ENTRY.observer(folder, mode)
    for old, new in (
        (live.ascent.program(release.MOVES), live.ascent.program(MOVES)),
        (f"=={ENTRY.last})", f"=={END})"),
        (f"for n=1,{ENTRY.last} do", f"for n=1,{END} do"),
        (" local function display(n)", ' local rise=assert(io.open(out.."rise.bin","wb"))\n local function display(n)'),
        ("  if n>=4088 then\n   for _,r", f"""  if n>={FIRST} then
   keep(rise,"WRAM",0,8192)
   if n%32==0 or n>=7950 and n<=8300 then states[n]=true end
  end
  if n>=4088 then
   for _,r"""),
        (" input:close()", " rise:close()\n input:close()"),
    ):
        live.require(source.count(old) == 1, f"Changed capture template near {old[:24]!r}")
        source = source.replace(old, new)
    return source


TRIAL = live.Trial(END, ENTRY.sites, ENTRY.snapshots, script, ENTRY.delay, ENTRY.release)


def read_pair(base):
    folder, raw, visits, pixels, warnings = live.pairs(base, TRIAL)
    data = (folder/"rise.bin").read_bytes()
    live.require(len(data) == (END - FIRST + 1) * 8192 and data == (base/"paused"/"rise.bin").read_bytes(),
                 "Truncated or differing ascent WRAM")
    return folder, raw, data, pixels, warnings


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--capture", action="store_true")
    for key in ("emulator", "rom", "cx4"):
        parser.add_argument("--" + key, type=Path)
    parser.add_argument("--timeout", type=int, default=7200)
    args = parser.parse_args()
    base = live.private(args.base)
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("--capture requires BizHawk 2.11, X3 USA and the CX4 firmware")
        for mode in live.MODES:
            live.capture(base/mode, args.emulator, args.rom, args.cx4, mode, args.timeout, TRIAL)
    folder, raw, data, pixels, warnings = read_pair(base)
    print(END+1, "paired displays,", len(data)//8192, "late WRAM observations", warnings)
    print("Complete RGBA", pixels)
    for name in (*live.PRODUCTS, "rise.bin"):
        print(name, live.audit.digest(folder/name))


if __name__ == "__main__":
    main()
