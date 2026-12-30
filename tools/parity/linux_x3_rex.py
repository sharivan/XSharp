"""Observe X3 USA Doppler I $51 on an isolated BSNESv115+ core."""
import argparse
import csv
import json
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private

MODES = ("normal", "paused")
FIRST, LAST = 1180, 2460
SITES = (
    0x009ABC, 0x00A1FF, 0x00E5CB, 0x00E5EA, 0x00E5FF, 0x01E0F1, 0x01E137,
    0x01E167, 0x01E182, 0x01E18F, 0x01E22C, 0x39C030, 0x04D0E8, 0x04936E,
    0x3CCA25, 0x3CCB29, 0x3CCB47, 0x3CCB74, 0x01D390, 0x01D3B2, 0x03B077,
    0x03B0DC, 0x03B133, 0x03B176, 0x03B193, 0x03B1A5, 0x3CB4CD,
)
HEADER = "n,pc,clock,d,a,x,y,action,step,image,attr,sheet,xp,yp"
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
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 local frame=assert(io.open(out.."samples.csv","w"))
 frame:write("frame,WRAM,VRAM,CGRAM,OAM,APURAM\n")
 local function record(n)
  local parts={n}
  for _,name in ipairs({"WRAM","VRAM","CGRAM","OAM","APURAM"})do
   parts[#parts+1]=memory.hash_region(0,memory.getmemorydomainsize(name),name)
  end
  frame:write(table.concat(parts,","),"\n")
  frame:flush()
  client.screenshot(out.."native-"..n..".png")

 end
 local applied=false
 local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,10,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,0,"WRAM")
    applied=true
   end
   if applied then
    local function set(addr,v)memory.write_u16_le(addr,v,"WRAM")end
    if a==0xA1FF then
     memory.write_u8(0x1F18,3,"WRAM")
     memory.write_u8(0x1F1A,1,"WRAM")
    elseif a==0xE5CB then
     for _,addr in ipairs({0x1E5D,0x1E7A,0xB5,0x1E66,0x1E68,0x1E6E,0x1E70})do set(addr,2304)end
     for _,addr in ipairs({0x1E60,0x1E7C,0xB7,0x1E6A,0x1E78,0x1E6C,0x1E7E})do set(addr,512)end
     for _,addr in ipairs({0x1E9D,0x1EBA,0xB9})do set(addr,1280)end
     for _,addr in ipairs({0x1EA0,0x1EBC,0xBB})do set(addr,1536)end
     set(0x1EA2,384)
     set(0x1EA4,768)
    elseif a==0xE5EA then
     set(0x09DD,2512)
     set(0x09E0,480)
    elseif a==0xE5FF and now<1230 then
     set(0x1E6A,512)
     set(0x1E78,512)
    end
   end
   if now>=@FIRST@ or a==0xA1FF or a==0xE5CB or a==0xE5EA or a==0x9ABC then
    local r=emu.getregisters()
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,b(r.D+1),b(r.D+2),b(r.D+0x17),b(r.D+0x11),b(r.D+0x12),w(r.D+5),w(r.D+8)}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"Rex visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
  joypad.set({Start=n==636 or n==720,Right=n>=1230 and w(0x1E5D)<2560,Left=false,
    B=n>=1530 and n%6<2,Y=n>=2200 and n%24<3,A=false,Up=false,Down=false},1)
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
   for _,domain in ipairs({"CGRAM","OAM"}) do
    local bytes=memory.read_bytes_as_array(0,memory.getmemorydomainsize(domain),domain)
    local start=bytes[0]~=nil and 0 or 1
    low:write(string.char(table.unpack(bytes,start,start+memory.getmemorydomainsize(domain)-1)))
   end
   record(n)
   low:flush()
   log:flush()
  end
 end
 assert(applied)
 low:close()
 frame:close()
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


def compare(normal, paused):
    from PIL import Image

    require(normal.resolve() != paused.resolve(), "Expected independent recordings")
    warnings = {}
    for root, mode in zip((normal, paused), MODES):
        warnings[mode] = audit.playback_checks(root, mode, "X3")
    hashes = {}
    for name in ("samples.csv", "low.bin", "calls.csv"):
        data = (normal / name).read_bytes()
        require(data and data == (paused / name).read_bytes(), f"Mismatch in {name}")
        hashes[name] = sha256(data).hexdigest()
    with (normal / "samples.csv").open() as f:
        reader = csv.DictReader(f)
        require(reader.fieldnames == ["frame", "WRAM", "VRAM", "CGRAM", "OAM", "APURAM"], "Missing domain")
        samples = list(reader)
    require([int(r["frame"]) for r in samples] == list(range(FIRST, LAST + 1)), "Frame gap")
    require(all(len(row[k]) == 64 for row in samples for k in reader.fieldnames[1:]), "Missing digest")
    pixels = sha256()
    for n in range(FIRST, LAST + 1):
        pair = []
        for root in (normal, paused):
            with Image.open(root / f"native-{n}.png") as pic:
                require(pic.size == (256, 224), f"Unexpected size {pic.size}")
                pair.append(pic.convert("RGBA").tobytes())
        require(pair[0] == pair[1], f"Pixel difference at {n}")
        pixels.update(pair[0])
    return dict(first=FIRST, last=LAST, count=len(samples), core="BSNESv115+",
                warnings=warnings, hashes=hashes, rgba=pixels.hexdigest())


def check_room(root):
    """Check the item, player and two enemy records on their own visits."""
    data = (root / "low.bin").read_bytes()
    size = 8192 + 512 + 544
    require(len(data) == size * (LAST - FIRST + 1), "Missing memory record")

    def sample(n):
        return memoryview(data)[(n - FIRST) * size:(n - FIRST + 1) * size]

    for n, mode, action, request, x, sub, speed, left in (
            (1246, 2, 4, 0, 2532, 40, 376, 2304),
            (1247, 4, 4, 0x98, 2533, 160, 376, 2304),
            (1248, 6, 24, 0x9C, 2533, 160, 116, 2304),
            (1249, 6, 28, 0, 2534, 20, 116, 2306),
            (1250, 6, 28, 0, 2534, 136, 116, 2309),
            (1365, 6, 28, 0, 2586, 164, 116, 2560),
            (1366, 8, 28, 0x9E, 2587, 24, 116, 2560),
            (1367, 8, 30, 0, 2587, 24, 0, 2560),
            (1447, 8, 30, 0, 2587, 24, 0, 2560),
            (1448, 0, 30, 0x9E, 2587, 24, 376, 2560)):
        row = sample(n)

        def word(addr):
            return int.from_bytes(row[addr:addr + 2], "little")

        actual = (row[0x1519], row[0x9DA], row[0xA7B], word(0x9DD), row[0x9DC], word(0x9F2), word(0x1E5D))
        require(actual == (mode, action, request, x, sub, speed, left), f"Crossing at {n}: {actual}")

    n = 1366
    for image, duration in ((8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
                            (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)):
        for _ in range(duration):
            require(sample(n)[0x1519] == 8 and sample(n)[0x152F] & 127 == image, f"Closing image at {n}")
            n += 1
    require(n == 1448 and sample(n)[0xD1A] == 2 and sample(n)[0xD2B] == 8, "Late actor handoff")
    for n, step, image in ((1770, 2, 60), (1786, 4, 61), (1794, 6, 0), (2226, 8, 0),
                           (2227, 10, 3), (2293, 12, 8)):
        row = sample(n)
        require(row[0xCCA] == step and row[0xCDF] & 127 == image, f"Partner state at {n}")
    for n in range(2314, 2377):
        row = sample(n)
        flash = n == 2315 or (2315 < n < 2375 and n % 4 < 2)
        require(row[0xD4F] == (max(0, 2375 - n) if n >= 2315 else 0), f"Damage timer at {n}")
        require((row[0xD29] & 14, row[0x1829] & 14) == ((0, 2) if flash else (8, 10)),
                f"Pilot selector at {n}")
    return {"admission": 1247, "closing": 1366, "start": 1448, "first_message": 1794, "damage": 2315}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=(*MODES, "compare"))
    parser.add_argument("folder", type=Path)
    parser.add_argument("--paused", type=Path, help="Paused capture for compare mode")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--timeout", type=int, default=2400)
    args = parser.parse_args()
    root = private(args.folder)
    if args.mode == "compare":
        require(args.paused is not None, "Provide the second folder with --paused")
        other = private(args.paused)
        report = compare(root, other)
        report["room"] = check_room(root)
    else:
        require(all((args.emulator, args.rom, args.cx4)), "Provide --emulator, --rom and --cx4")
        report = capture(root, args.emulator, args.rom, args.cx4, args.mode, args.timeout)
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
