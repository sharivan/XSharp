"""P04. A private, muted register and low WRAM witness for Sea Canthller."""
from hashlib import sha256
from pathlib import Path
import argparse
import csv
import json
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private

MOVIE = "936DC62DA8E1347C2027E780DF267169F19B6C1EEE2DC83CDF547EB203AC1795"
LAST = 660
SITES = (0x7E2000,0x7E20A0,0x00817A,0x00819D,0x00CEA4,0x00CEA8,0x00CF49,
         0x08962F,0x08A73E,0x08A76E,0x08DCDD,0x08DD02,0x07D93D,0x07D9E1,0x07DB79,
         0x7E2680,0x7E26A8,0x7E26B4,0x7E26C1,0x7E26CD,0x7E26D4,0x7E26D5,0x7E26DF,
         0x7E26E5,0x7E26EF,0x7E26F4,0x7E2700,0x7E2707,0x00D2AA,0x00D36D,0x00D42A)
HEADER = "frame,pc,tick,v,h,d,a,x,y,p,s,task,logic,post,request,first,count,last"
LUA = r"""
local out=[[@ROOT@/]]
local function trial()
 client.SetSoundOn(false)
 client.pause()
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 local cfg=client.getconfig()
 local function check()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping and not client.isturbo() and not client.isseeking())
  assert(movie.isloaded() and movie.startsfromsavestate() and movie.getreadonly() and movie.mode()=="PLAY" and movie.length()==6086)
 end
 check()
 assert(gameinfo.getromhash():upper()=="@GAME@" and client.getversion()=="2.11" and emu.framecount()==0)
 assert(movie.getheader()["Core"]=="BSNESv115+" and cfg.PreferredCores["SNES"]=="BSNESv115+")
 local function b(a)return memory.read_u8(a,"WRAM")end
 local low=assert(io.open(out.."low.bin","wb"))
 local log=assert(io.open(out.."calls.csv","w"))
 log:write("@HEADER@\n")
 local first,count,last=0,0,0
 local function observe(pc,poll)
  local id=event.on_bus_exec(function()
   local tick=emu.totalexecutedcycles()
   if poll then
    if count==0 then first=tick end
    count=count+1
    last=tick
   else
    local r=emu.getregisters()
    local values={emu.framecount()+1,pc,tick,r.V,r.H,r.D,r.A,r.X,r.Y,r.P,r.S or r.SP or -1,b(0x9CB),b(0x9CC),b(0x9CE),b(0xA7B),first,count,last}
    assert(#values==18)
    log:write(table.concat(values,","),"\n")
    first,count,last=0,0,0
   end
  end,pc,"X2 Sea visit","System Bus")
  assert(id and #id>1)
 end
 for _,pc in ipairs({@SITES@})do observe(pc,false)end
 for _,pc in ipairs({0x7E26B8,0x7E26C5,0x7E26D6,0x7E26F8})do observe(pc,true)end
 local function sample()
  local data=memory.read_bytes_as_array(0,8192,"WRAM")
  local a=data[0]~=nil and 0 or 1
  for i=a,a+8191,256 do low:write(string.char(table.unpack(data,i,i+255))) end
  low:flush()
  log:flush()
 end
 sample()
 client.unpause()
 for n=1,@LAST@ do
  emu.frameadvance()
  check()
  assert(emu.framecount()==n and not client.ispaused())
  sample()
 end
 client.pause()
 low:close()
 log:close()
end
local ok,err=xpcall(trial,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


def script(folder):
    folder = private(folder)
    require(not any(c in str(folder) for c in ("]]", "\r", "\n")), "Unexpected folder")
    return (LUA.replace("@ROOT@",folder.as_posix()).replace("@GAME@",audit.REVISIONS["X2"].upper())
            .replace("@HEADER@",HEADER).replace("@LAST@",str(LAST))
            .replace("@SITES@",",".join(f"0x{pc:06X}" for pc in SITES)))


def capture(folder, emulator, movie, rom, cx4, timeout=2400):
    folder = private(folder)
    require(sys.platform=="linux" and not folder.exists() and timeout>0, "Use a fresh private path on Linux")
    require(audit.digest(movie)==MOVIE and audit.inspect(movie,rom,cx4)==("X2",6086),
            "Wrong movie, ROM or CX4")
    audit.capture(folder,emulator,movie,rom,cx4,"X2","normal",timeout,
                  script_text=script(folder),x11_shm=False)
    return audit.playback_checks(folder,"normal","X2")


def block(low, n):
    require(0 <= n <= LAST, "Sea observation outside the capture")
    return low[n*8192:(n+1)*8192]


def receipt(folder):
    """Validate local provenance and numeric content. The input file is read only."""
    from linux_x2_emitter import REFERENCE

    folder = private(folder)
    identity = json.loads(REFERENCE.read_bytes())
    emu = folder/"emulator"
    movie = folder/"recording.bk2"
    require((folder/"read.lua").read_text(encoding="utf-8") == script(folder),
            "Unexpected Sea observer")
    require(audit.digest(movie) == identity["movieSha256"] == MOVIE and
            audit.inspect(movie, folder/"source.sfc", emu/"Firmware/SNES_cx4.rom") == ("X2", 6086),
            "Unexpected recording or hardware")
    require(audit.digest(emu/"EmuHawk.exe") == identity["emuHawkSha256"] and
            audit.digest(emu/"dll"/"bsnes.wbx.zst") == identity["coreFileSha256"],
            "Changed emulator or SNES core")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require(warnings["waterboxHashMismatch"] == 1, "Review cross-platform state warning")
    low = (folder/"low.bin").read_bytes()
    require(len(low) == (LAST+1)*8192 and
            sha256(low).hexdigest() == "2fd89c028308a13dfb31ab2186e93833def163945a0df843a7d0b4affd28b9fe",
            "Unexpected Sea memory series")
    require(audit.digest(folder/"calls.csv") ==
            "8D8F3E2F6EEECA4979029EC380A35E3042CDCF5EEE1AADEEEB275D3A9F5B1318",
            "Unexpected Sea callback series")
    with (folder/"calls.csv").open("r", encoding="utf-8", newline="") as port:
        records = csv.reader(port)
        require(next(records, None) == HEADER.split(","), "Changed callback fields")
        rows = [tuple(map(int, row)) for row in records]
    require(len(rows) == 20401 and rows[0][:2] == (1, 0x7E2000) and rows[-1][0] == LAST and
            all(len(row) == 18 and row[1] in SITES for row in rows) and
            all(a[0] <= b[0] and a[2] < b[2] for a, b in zip(rows, rows[1:])),
            "Missing or reordered observations")
    return low, rows, warnings


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    for name in ("emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=2400)
    parser.add_argument("--capture", action="store_true")
    args = parser.parse_args()
    if args.capture:
        if not all((args.emulator, args.movie, args.rom, args.cx4)):
            parser.error("Capture requires --emulator, --movie, --rom and --cx4")
        capture(args.base, args.emulator, args.movie, args.rom, args.cx4, args.timeout)
    low, rows, warnings = receipt(args.base)
    print(f"Verified {len(low)//8192:,} low WRAM samples and {len(rows):,} callbacks. Warnings {warnings}")


if __name__ == "__main__":
    main()
