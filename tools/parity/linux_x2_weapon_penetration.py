"""Trace the X2 USA resistance lookup and its weapon writeback during a BK2.

Run with --movie, --rom, --cx4, --emulator and a new private --output.
Only the JSON on stdout is for publication. The raw files contain game data.
This is a CPU observer, not a whole-scene playback comparison against XSharp.
"""
import argparse
import csv
import json
from pathlib import Path

from annotated_routines import read
from linux_movie_audit import (CORES, _metadata, capture, digest, inspect, render,
                               require, through_last_input)

HOOKS = r"""
local hits=assert(io.open(out.."hits.csv","w"))
local actors=assert(io.open(out.."actors.bin","wb"))
for _,pc in ipairs({0x08DAD4,0x08DB38}) do
 event.on_bus_exec(function()
  local d=emu.getregister("D")&65535
  local x=emu.getregister("X")&65535
  local y=emu.getregister("Y")&65535
  assert(x<0x2000 and d<0x2000)
  hits:write(table.concat({emu.framecount(),string.format("%04X",pc&65535),
    string.format("%04X",d),b(d+10),b(d+11),b(d+39),b(d+40),
    string.format("%04X",x),b(x+10),b(x+1),b(x+2),b(x+48),
    u(x+5),u(x+8),u(d+5),u(d+8),y},","),"\n")
 end,pc,"hit"..pc,"System Bus")
end
"""
SLOTS = """
for j=0x9d8,0x12d8,128 do
 local t=memory.read_bytes_as_array(j,128,"WRAM")
 local o=t[0]~=nil and 0 or 1
 actors:write(string.char(table.unpack(t,o,o+127)))
 end
"""


def observer(root, mode, count):
    code = through_last_input(render(root, "X2", mode, inputs=count))
    for old, new in [('local function sample(i)', HOOKS+'local function sample(i)'),
                     ('client.screenshot(out.."native-"..i..".png")', SLOTS),
                     ('log:close()', 'hits:close() actors:close() log:close()')]:
        require(code.count(old) == 1, "Unexpected observer template")
        code = code.replace(old, new)
    return code


def contacts(root, image):
    pending = None
    with (root/"hits.csv").open() as stream:
        for row in csv.reader(stream):
            if row[1] == "DAD4":
                require(pending is None, "Unpaired resistance lookup")
                pending = row
            elif row[1] == "DB38":
                require(pending and all(pending[i] == row[i] for i in (0, 2, 3, 4, 6, 7, 8)),
                        "Mismatched weapon or receiver")
                group, selector = int(row[6]), int(row[8])
                base = 0x06F3A4
                index = int.from_bytes(read(image, base+2*group, 2), "little") + selector
                require(index == int(pending[16]), "Unexpected table index")
                # Read the image offline. Bus reads inside the hook can return open bus.
                value = read(image, base+index, 1)[0]
                yield dict(frame=int(row[0]), target=int(row[3]), part=int(row[4]), row=group,
                           weapon=selector, slot=int(row[7], 16), response=value,
                           hp=[int(r[5]) & 127 for r in (pending, row)],
                           before=list(map(int, pending[9:12])), after=list(map(int, row[9:12])))
                pending = None
    require(pending is None, "Missing writeback")


def receipt(root, mode, count):
    meta = _metadata(root, mode, "X2", count, count+1)
    require((root/"actors.bin").stat().st_size == (count+1)*0x980, "Missing slot sample")
    return dict(core=CORES["X2"], inputs=count, movie=meta["movie"],
                domains=digest(root/"domains.csv"), frames=digest(root/"frames.csv"),
                slots=digest(root/"actors.bin"),
                contacts=list(contacts(root, (root/"source.sfc").read_bytes())))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("movie", "rom", "cx4", "emulator", "output"):
        parser.add_argument("--"+name, type=Path, required=True)
    opt = parser.parse_args()
    game, count = inspect(opt.movie, opt.rom, opt.cx4)
    require(game == "X2", "Expected an X2 USA recording")
    root = opt.output.resolve()
    root.mkdir(mode=0o700)
    runs = []
    for mode in ("normal", "paused-a"):
        path = root/mode
        capture(path, opt.emulator, opt.movie, opt.rom, opt.cx4, game, mode, 420,
                script_text=observer(path, mode, count), x11_shm=False)
        runs.append(receipt(path, mode, count))
    require(runs[0] == runs[1], "Playback diverged")
    print(json.dumps(runs[0], indent=2))


if __name__ == "__main__":
    main()
