"""B186. Numeric player and cue observations in a private X3 Doppler II cold start."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private

MODES = ("normal", "paused")
FIRST, LAST = 1200, 2023
SITES = (0x009ABC, 0x00DF7A, 0x0084BC, 0x0084CA, 0x0084DE, 0x0084E1, 0x01802B,
         0x04D1CA, 0x04D1EF, 0x04D261, 0x04823F, 0x04A1BA, 0x04A1C9, 0x04A1DA,
         0x04A1E9, 0x04A151, 0x04A157, 0x04A15C, 0x04A211, 0x04A239, 0x04A23D,
         0x04A240, 0x04B8F4, 0x04B8FB, 0x3CB625, 0x3CB627, 0x3CB659, 0x3CB666,
         0x3CB6F1, 0x3CB729, 0x3CB763, 0x3CB774, 0x3CB787, 0x3CB799, 0x3CB7A0,
         0x3CB7B0, 0x3CB99D, 0x3CBE48)
HEADER = "n,pc,clock,d,a,x,y,action,step,image,timer,contact,hp,gate"
LUA = r"""
local STEP=@STEP@
local out=[[@OUT@/]]
local function trial()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping and not client.isturbo() and not client.isseeking())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="@ROM@" and cfg.PreferredCores["SNES"]=="BSNESv115+" and not movie.isloaded() and emu.framecount()==0)
 local function b(a)return memory.read_u8(a,"WRAM")end
 local low=assert(io.open(out.."low.bin","wb"))
 local log=assert(io.open(out.."calls.csv","w"))
 log:write("@HEADER@\n")
 local applied=false
 local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,11,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,2,"WRAM")
    memory.write_u8(0x1FD8,b(0x1FD8)|0x10,"WRAM")
    applied=true
   end
   if now>=@FIRST@ or a==0x9ABC then
    local r=emu.getregisters()
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,b(0x9DA),b(0x9DB),b(0x9EF),b(0x9EB),b(0xA36),b(0xD3F),b(0x1FB2)}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"Doppler II visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
  joypad.set({Start=n==636 or n==720,Right=n>=1230,Left=false,B=false,Y=false,A=n>=1994,Up=false,Down=false},1)
  if STEP then client.unpause() end
  emu.frameadvance()
  if STEP then client.pause() end
  assert(emu.framecount()==n and client.ispaused()==STEP and not movie.isloaded())
  settings()
  if n>=@FIRST@ then
   local bytes=memory.read_bytes_as_array(0,8192,"WRAM")
   local first=bytes[0]~=nil and 0 or 1
   for p=first,8191+first,256 do
    low:write(string.char(table.unpack(bytes,p,p+255)))
   end
   low:flush()
   log:flush()
  end
 end
 assert(applied)
 low:close()
 log:close()
 client.pause()
end
local ok,err=xpcall(trial,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


def script(folder, mode):
    root = private(folder)
    require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
    return (LUA.replace("@STEP@", str(mode == "paused").lower()).replace("@OUT@", root.as_posix())
            .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@FIRST@", str(FIRST))
            .replace("@LAST@", str(LAST)).replace("@HEADER@", HEADER)
            .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in SITES)))


def capture(folder, emulator, rom, firmware, mode, timeout):
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Use a fresh private folder and BizHawk 2.11")
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


def block(low, n):
    require(FIRST <= n <= LAST, "Observation outside the Volt entry window")
    return low[(n-FIRST)*8192:(n-FIRST+1)*8192]


def receipt(folder, mode):
    """Check a local run without storing any of its memory in the repository."""
    from linux_x3_contact_mirror import manifest
    identity = manifest()
    folder = private(folder)
    portable = folder/"emulator"
    check_inputs("X3", folder/"source.sfc", portable/"Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists() and
            (folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
            "Unexpected recording or changed observer")
    require(audit.digest(portable/"EmuHawk.exe") == identity["emuhawkSha256"] and
            audit.digest(portable/"dll"/"bsnes.wbx.zst") == identity["waterboxFileSha256"],
            "Unexpected BizHawk build or SNES core")
    warnings = audit.playback_checks(folder, mode, "X3")
    require(warnings["waterboxHashMismatch"] == 0, "Waterbox module mismatch")
    low = (folder/"low.bin").read_bytes()
    require(len(low) == 8192*(LAST-FIRST+1), "Incomplete Volt memory")
    with (folder/"calls.csv").open("r", encoding="utf-8", newline="") as port:
        records = csv.reader(port)
        require(next(records, None) == HEADER.split(","), "Different callback columns")
        rows = [tuple(map(int, row)) for row in records]
    require(rows and rows[0][:2] == (828,0x009ABC), "Missing controlled stage selection")
    require(all(len(row)==14 and row[1] in SITES for row in rows) and
            all(FIRST<=b[0]<=LAST and a[0]<=b[0] and a[2]<b[2] for a,b in zip(rows,rows[1:])),
            "Unexpected callback order")
    return low,rows,warnings


def paired(base):
    left,right = [receipt(private(base)/mode, mode) for mode in MODES]
    require(left[:2] == right[:2], "The two runs diverged")
    low,rows = left[:2]
    require(sha256(low).hexdigest() == "bff4b690942164ec512ffcb3fb0ac2229bbebd825b95f5b27031bcaeba778ae3",
            "Different low WRAM series")
    require(all(sha256((base/m/"calls.csv").read_bytes()).hexdigest() ==
                "dcd7c03c94aa53d5f8c2981e3601b1f4b667f14580f531ac3a191ee1126b7d2e" for m in MODES),
            "Different callback series")
    return low,rows,(left[2],right[2])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    for name in ("emulator","rom","cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=2400)
    parser.add_argument("--capture", action="store_true")
    args = parser.parse_args()
    base = private(args.base)
    if args.capture:
        if not all((args.emulator,args.rom,args.cx4)):
            parser.error("Capture requires --emulator, --rom and --cx4")
        require(not base.exists(), "Use a fresh private path")
        base.mkdir(mode=0o700,parents=True)
        for mode in MODES:
            capture(base/mode,args.emulator,args.rom,args.cx4,mode,args.timeout)
    low,rows,warnings = paired(base)
    print(f"Matched {len(rows):,} callbacks and {len(low):,} bytes per mode. Warnings {warnings}")


if __name__ == "__main__":
    main()
