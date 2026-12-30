"""ENG-20261229-07. Observe the two Catfish encounters on the original X3 core."""

import argparse
import csv
from hashlib import sha256
from pathlib import Path

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_x2_water import private
from native_x3_catfish_scenes import FROST, SCENES

RANGES = ((260, 303), (360, 400), (710, 740), (761, 796), (833, 847))
LAST = RANGES[-1][1]
STATES = tuple(i for start, end in RANGES for i in range(start, end+1))
EXEC = (0x7E2000, 0x7E2043, 0x038DAE, 0x038F70, 0x038DEC, 0x038DF0)
REGS = (0x2100, 0x2101, 0x2102, 0x2103, 0x2105, 0x2107, 0x2108, 0x2109, 0x210B, 0x210C,
        0x212C, 0x212D, 0x212E, 0x212F, 0x2130, 0x2131, 0x420C)
EXTRA = r"""
local events=assert(io.open(out.."events.csv","w"))
events:write("frame,at,tick,v,h,pc,logic,value,x,caller,id,px,py,attr,group,pose,bias,camx,camy,held\n")
local function observe(at,value)
 local r=emu.getregisters()
 local x=0
 if at==0x038F70 then
  x=r.X
  assert(x>=0 and x<=0x1FE0,"Unexpected slot")
 end
 local caller=0
 if at==0x038F70 then caller=u((r.S or r.SP)+1)+1 end
 events:write(table.concat({emu.framecount()+1,at,emu.totalexecutedcycles(),r.V,r.H,r.PC,b(0x9CC),
  value,x,caller,u(x+10),u(x+5),u(x+8),b(x+17),b(x+22),b(x+23),b(x+24),u(0x1E5D),u(0x1E60),b(0xE4)},","),"\n")
end
for _,site in ipairs({@EXEC@}) do
 local id=event.on_bus_exec(function() observe(site,0) end,site,"Order "..site,"System Bus")
 assert(id and #id>1)
end
for _,base in ipairs({0,0x030000,0x060000,0x070000,0x080000}) do
 for _,reg in ipairs({@REGS@}) do
  local site=base+reg
  local id=event.on_bus_write(function(at,value) observe(at,value%256) end,site,"PPU "..site,"System Bus")
  assert(id and #id>1)
 end
end
local function keep(i,dom)
 local n=present[dom]
 local dest=assert(io.open(out..i.."-"..dom..".bin","wb"))
 local bytes=memory.read_bytes_as_array(0,n,dom)
 local first=bytes[0]~=nil and 0 or 1
 for p=first,n+first-1,256 do
  dest:write(string.char(table.unpack(bytes,p,math.min(p+255,n+first-1))))
 end
 dest:close()
end
local low=assert(io.open(out.."low.csv","w"))
local function details(i)
 low:write(i,",",memory.hash_region(0,8192,"WRAM"),"\n")
 if @RANGES@ then
  keep(i,"OAM")
  keep(i,"VRAM")
  keep(i,"CGRAM")
 end
end
"""


def observer(folder):
    source = audit.render(folder, "X3", "normal")
    hook = "local function sample(i)"
    require(all(source.count(key) == 1 for key in
                (hook, " client.screenshot", "\nlog:close()", "local LAST = 60")), "Review the Lua template")
    ranges = " or ".join(f"({a}<=i and i<={b})" for a, b in RANGES)
    extra = (EXTRA.replace("@EXEC@", ",".join(map(hex, EXEC))).replace("@REGS@", ",".join(map(hex, REGS)))
             .replace("@RANGES@", ranges))
    return (source.replace("local LAST = 60", f"local LAST = {LAST}").replace(hook, extra+hook)
            .replace(" client.screenshot", " details(i)\n client.screenshot")
            .replace("\nlog:close()", "\nevents:close()\nlow:close()\nlog:close()"))


def capture(folder, emulator, movie, rom, cx4, timeout=2400):
    count, _, archive = SCENES[FROST]
    require(digest(movie).lower() == archive and audit.inspect(movie, rom, cx4) == ("X3", count-1),
            "Expected the original Frost Shield movie and hardware")
    folder = private(folder)
    audit.capture(folder, emulator, movie, rom, cx4, "X3", "normal", timeout, x11_shm=False,
                  script_text=observer(folder))


def measurements(folder, scene):
    """Require the pinned input and every checkpoint in the private replay."""
    folder = private(folder)
    count, _, archive = SCENES[FROST]
    require((folder/"read.lua").read_text(encoding="utf-8") == observer(folder), "Different observer")
    run = audit.read_run(folder, "normal", "X3", count-1, visits=LAST+1)
    require(run["movie"].lower() == archive and run["rom"] == audit.REVISIONS["X3"], "Different replay")
    with (folder/"low.csv").open(encoding="utf-8", newline="") as source:
        rows = list(csv.reader(source))
    for i, row in zip(range(LAST+1), rows, strict=True):
        require(row == [str(i), sha256(scene.sample(i)).hexdigest().upper()], f"Different low WRAM {i}")
    for t in STATES:
        hashes = dict(zip(run["fields"], run["rows"][t], strict=True))
        for name in ("OAM", "VRAM", "CGRAM"):
            data = (folder/f"{t}-{name}.bin").read_bytes()
            require(len(data) == audit.SIZES[name] and sha256(data).hexdigest().upper() ==
                    hashes[f"{name}:{len(data)}"], f"Different {name} at {t}")
    return run


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ("folder", "emulator", "movie", "rom", "cx4"):
        parser.add_argument(arg, type=Path)
    capture(**vars(parser.parse_args()))
