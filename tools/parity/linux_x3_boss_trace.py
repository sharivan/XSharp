"""Clocked X3 boss probes, isolated from the foreground session."""
import argparse
import csv
from dataclasses import dataclass
import json
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private

MODES = ("normal", "paused")
OBJ_UPLOADS = r"""   local vr=assert(io.open(out.."obj.bin",n==@FIRST@ and "wb" or "ab"))
   local vb=memory.read_bytes_as_array(0xC000,16384,"VRAM")
   local firsttile=vb[0]~=nil and 0 or 1
   for p=firsttile,16383+firsttile,256 do vr:write(string.char(table.unpack(vb,p,p+255)))end
   vr:close()
"""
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
@SETUP@ local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
@VISIT@    local r=emu.getregisters()
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,@FIELDS@}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"@LABEL@ visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
@PAD@  if STEP then client.unpause() end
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
@EXTRA@   record(n)
   low:flush()
   log:flush()
  end
 end
@CHECK@ low:close()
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


@dataclass(frozen=True)
class BossTrace:
    name: str
    first: int
    last: int
    sites: tuple[int, ...]
    setup: str
    visit: str
    buttons: str
    check: str
    extra: str = ""
    header: str = HEADER
    fields: str = "b(r.D+1),b(r.D+2),b(r.D+0x17),b(r.D+0x11),b(r.D+0x12),w(r.D+5),w(r.D+8)"

    def script(self, folder, mode):
        root = private(folder)
        require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
        template = (LUA.replace("@SETUP@", self.setup).replace("@VISIT@", self.visit)
                    .replace("@PAD@", self.buttons).replace("@CHECK@", self.check)
                    .replace("@LABEL@", self.name).replace("@EXTRA@", self.extra))
        return (template.replace("@STEP@", str(mode == "paused").lower()).replace("@OUT@", root.as_posix())
                .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@FIRST@", str(self.first))
                .replace("@LAST@", str(self.last)).replace("@HEADER@", self.header)
                .replace("@FIELDS@", self.fields)
                .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in self.sites)))

    def capture(self, folder, emulator, rom, firmware, mode, timeout):
        folder = private(folder)
        check_inputs("X3", rom, firmware)
        require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
                "Use a fresh private folder and BizHawk 2.11")
        audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                      script_text=self.script(folder, mode), x11_shm=False)
        return audit.playback_checks(folder, mode, "X3")

    def compare(self, normal, paused):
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
        require([int(r["frame"]) for r in samples] == list(range(self.first, self.last + 1)), "Frame gap")
        require(all(len(row[k]) == 64 for row in samples for k in reader.fieldnames[1:]), "Missing digest")
        # The complete VRAM digests above also cover older recordings.
        # When an OBJ payload was requested compare both copies directly.
        if any((path / "obj.bin").exists() for path in (normal, paused)):
            size = (self.last - self.first + 1) * 16384
            for root in (normal, paused):
                path = root / "obj.bin"
                require(path.is_file() and path.stat().st_size == size, "Incomplete OBJ upload capture")
            require((normal / "obj.bin").read_bytes() == (paused / "obj.bin").read_bytes(),
                    "Mismatch in OBJ uploads")
        for name in {p.name for folder in (normal, paused) for p in folder.glob("vram-*.bin")}:
            require((normal / name).read_bytes() == (paused / name).read_bytes(), f"Mismatch in {name}")
        pixels = sha256()
        for n in range(self.first, self.last + 1):
            pair = []
            for root in (normal, paused):
                with Image.open(root / f"native-{n}.png") as pic:
                    require(pic.size == (256, 224), f"Unexpected size {pic.size}")
                    pair.append(pic.convert("RGBA").tobytes())
            require(pair[0] == pair[1], f"Pixel difference at {n}")
            pixels.update(pair[0])
        return dict(first=self.first, last=self.last, count=len(samples), core="BSNESv115+",
                    warnings=warnings, hashes=hashes, rgba=pixels.hexdigest())

    def main(self, description, check_room):
        parser = argparse.ArgumentParser(description=description)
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
            report = self.compare(root, other)
            report["room"] = check_room(root)
        else:
            require(all((args.emulator, args.rom, args.cx4)), "Provide --emulator, --rom and --cx4")
            report = self.capture(root, args.emulator, args.rom, args.cx4, args.mode, args.timeout)
        print(json.dumps(report, indent=2))
