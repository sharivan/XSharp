"""Record the linked bubble launch and reset in an unmodified, muted X2 USA playback."""
from hashlib import sha256
from pathlib import Path
import argparse
import csv
import json
import sys

import linux_x2_sea_timing as start

audit, require, private = start.audit, start.require, start.private
FIRST, LAST = start.LAST, 805
SITES = (0x7E2000, 0x00CEA4, 0x00D2AA, 0x07D80E, 0x07D890, 0x0392F2, 0x03925D,
         0x039267, 0x03933B, 0x03934B, 0x039394, 0x0393E5,
         0x0393F8, 0x0393FC, 0x03941B, 0x03941C, 0x039439, 0x03943D, 0x039442,
         0x039468, 0x039424, 0x03942B, 0x03942F, 0x03918C)
CHILD = 0x0D98
HEADER = "frame,pc,tick,v,h,d,a,x,y,p,s,logic,post,order,armed,flags,timer,hp,live"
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
 local function observe(pc)
  local id=event.on_bus_exec(function()
   local r=emu.getregisters()
   if pc==0x03918C and r.D~=0x0D98 then return end
   local values={emu.framecount()+1,pc,emu.totalexecutedcycles(),r.V,r.H,r.D,r.A,r.X,r.Y,r.P,r.S or r.SP or -1,b(0x9CC),b(0x9CE),b(0xD53),b(0xD9B),b(0xDA7),b(0xDAB),b(0xDBF),b(0x1F59)}
   assert(#values==19)
   log:write(table.concat(values,","),"\n")
  end,pc,"X2 Sea launcher","System Bus")
  assert(id and #id>1)
 end
 local function sample()
  local data=memory.read_bytes_as_array(0,8192,"WRAM")
  local a=data[0]~=nil and 0 or 1
  for i=a,a+8191,256 do low:write(string.char(table.unpack(data,i,i+255))) end
  low:flush()
  log:flush()
 end
 client.unpause()
 for n=1,@LAST@ do
  emu.frameadvance()
  check()
  assert(emu.framecount()==n and not client.ispaused())
  if n==@FIRST@ then
   for _,pc in ipairs({@SITES@})do observe(pc)end
  end
  if n>=@FIRST@ then sample() end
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
    return (LUA.replace("@ROOT@", folder.as_posix()).replace("@GAME@", audit.REVISIONS["X2"].upper())
            .replace("@HEADER@", HEADER).replace("@FIRST@", str(FIRST)).replace("@LAST@", str(LAST))
            .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in SITES)))


def capture(folder, emulator, prefix, timeout=2400):
    folder = private(folder)
    require(sys.platform == "linux" and not folder.exists() and timeout > 0, "Use a fresh private Linux folder")
    start.receipt(prefix)
    audit.capture(folder, emulator, prefix/"recording.bk2", prefix/"source.sfc",
                  prefix/"emulator/Firmware/SNES_cx4.rom", "X2", "normal", timeout,
                  script_text=script(folder), x11_shm=False)
    return audit.playback_checks(folder, "normal", "X2")


def block(low, n):
    require(FIRST <= n <= LAST, "Outside the bubble capture")
    pos = 8192*(n-FIRST)
    return low[pos:pos+8192]


def receipt(folder, prefix):
    """Check provenance and the common 660 boundary before returning numeric observations."""
    from linux_x2_emitter import REFERENCE

    first, _, _ = start.receipt(prefix)
    folder = private(folder)
    identity = json.loads(REFERENCE.read_bytes())
    emu = folder/"emulator"
    movie = folder/"recording.bk2"
    require((folder/"read.lua").read_text(encoding="utf-8") == script(folder), "Different bubble observer")
    require(audit.digest(movie) == identity["movieSha256"] == start.MOVIE and
            audit.inspect(movie, folder/"source.sfc", emu/"Firmware/SNES_cx4.rom") == ("X2", 6086),
            "Unexpected bubble inputs")
    require(audit.digest(emu/"EmuHawk.exe") == identity["emuHawkSha256"] and
            audit.digest(emu/"dll"/"bsnes.wbx.zst") == identity["coreFileSha256"], "Different core")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require(warnings["waterboxHashMismatch"] == 1, "Review cross-platform state warning")
    low = (folder/"low.bin").read_bytes()
    require(len(low) == (LAST+1-FIRST)*8192 and block(low, FIRST) == start.block(first, FIRST),
            "Different continuation boundary")
    require(sha256(low).hexdigest() == "32ac93f877a8dc4d037f2f6ea9e5ffce887e0821bfcc9021499c6035ec78034a", "Different bubble memory")
    require(audit.digest(folder/"calls.csv") == "83CAEB72E0F6CD92D2FB8F328E65FB10AE3CEBA5CCADCD97A56E8346D8E3CB6D", "Different launcher callbacks")
    with (folder/"calls.csv").open("r", encoding="utf-8", newline="") as port:
        reader = csv.reader(port)
        require(next(reader, None) == HEADER.split(","), "Different launcher fields")
        calls = [tuple(map(int, r)) for r in reader]
    require(calls and calls[0][0] == FIRST+1 and calls[-1][0] == LAST and
            all(len(row) == 19 and row[1] in SITES for row in calls) and
            all(a[0] <= b[0] and a[2] < b[2] for a, b in zip(calls, calls[1:])),
            "Missing or reordered launcher visits")
    return low, calls, warnings


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--prefix", type=Path, required=True)
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--timeout", type=int, default=2400)
    args = parser.parse_args()
    if args.capture:
        if args.emulator is None:
            parser.error("Capture requires --emulator")
        capture(args.base, args.emulator, args.prefix, args.timeout)
    low, rows, warnings = receipt(args.base, args.prefix)
    print(f"Verified {len(low)//8192:,} low WRAM samples and {len(rows):,} callbacks. Warnings {warnings}")


if __name__ == "__main__":
    main()
