"""B355–359. Private, uninterrupted X3 USA aircraft playback from power-on."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private
from linux_x3_object_order import EXTRA, EXEC, REGS
from linux_x3_trapper_floor import SAMPLE


FIRST, LAST, HELD_LAST = 1200, 3700, 2940
LUA = r"""
local out=[=[@OUT@/]=]
local function run()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled)
  assert(cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping)
  assert(not client.isturbo() and not client.isseeking() and not movie.isloaded())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="@ROM@" and cfg.PreferredCores["SNES"]=="BSNESv115+")
 assert(emu.framecount()==0)
 local function b(a)return memory.read_u8(a,"WRAM")end
 local function u(a)return memory.read_u16_le(a,"WRAM")end
 @SAMPLE@
 @OBSERVER@
 local data=assert(io.open(out.."states.csv","w"))
 data:write("frame,stage,cp,tick,x,y,action,attr,pose,other,held,face,partner,partnerAttr,pose2,id1,id2,scrollX,scrollY,vram\n")
 local written={}
 local function store(key,domain,address,count)
  if written[key] then return end
  local dest=assert(io.open(out..key..".bin","wb"))
  local bytes=memory.read_bytes_as_array(address,count,domain)
  local first=bytes[0]~=nil and 0 or 1
  for j=first,count+first-1,256 do
   dest:write(string.char(table.unpack(bytes,j,math.min(count+first-1,j+255))))
  end
  dest:close()
  written[key]=true
 end
 local function display(n)
  sample(n)
  client.screenshot(out.."native-"..n..".png")
  if n>=@FIRST@ then
   local bank=memory.hash_region(0xC000,16384,"VRAM")
   data:write(table.concat({n,b(0x1fae),b(0x1fb5),b(0x9cc),u(0x9dd),u(0x9e0),
    u(0x9da),b(0x9e9),u(0x9ee),u(0x9f0),b(0x1f3f),b(0x1f45),
    u(0xcca),b(0xcd9),u(0xcde),u(0x10e2),u(0x1122),u(0x1e5d),u(0x1e60),bank},","),"\n")
   store("obj-"..bank,"VRAM",0xc000,16384)
   store(n.."-OAM","OAM",0,544)
   store(n.."-CGRAM","CGRAM",0,512)
   if n%32==0 then events:flush() data:flush() samples:flush() end
  end
 end
 display(0)
 client.unpause()
 for n=1,@LAST@ do
  if n==@FIRST@ then register()end
  joypad.set({Start=n==636 or n==720,Select=false,Right=false,Left=false,Up=false,Down=false,
              A=false,B=false,X=false,Y=false,L=false,R=false},1)
  emu.frameadvance()
  assert(emu.framecount()==n and not client.ispaused())
  settings()
  display(n)
 end
 client.pause()
 events:close()
 data:close()
 samples:close()
end
local ok,err=xpcall(run,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


def script(folder, advance=False):
    root = private(folder)
    require(not any(c in str(root) for c in ("]=]", "\n", "\r")), "Invalid folder")
    begin, end = EXTRA.index("for _,site in"), EXTRA.index("local function keep")
    observer = EXTRA[:begin] + "local function register()\n" + EXTRA[begin:end] + "end\n"
    lua, regs, last = LUA, REGS, LAST
    if advance:
        regs = REGS + (0x2111, 0x2112)
        last = HELD_LAST
        lua = lua.replace("A=false", "A=n>=2418 and n<=2730").replace(
            '   if n%32==0 then', """   if n>=2095 and n<=2225 then store(n.."-VRAM","VRAM",0,65536) end
   if n>=2095 then store(n.."-LOW","WRAM",0,8192) end
   if n%32==0 then""")
    return (lua.replace("@OBSERVER@", observer).replace("@SAMPLE@", SAMPLE)
            .replace("@EXEC@", ",".join(map(hex, EXEC))).replace("@REGS@", ",".join(map(hex, regs)))
            .replace("@FIRST@", str(FIRST)).replace("@LAST@", str(last)).replace("@OUT@", root.as_posix())
            .replace("@ROM@", audit.REVISIONS["X3"].upper()))


def capture(folder, emulator, rom, cx4, timeout, advance=False):
    require(sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0, "Use BizHawk Linux")
    root = private(folder)
    require(not root.exists(), "Choose a new private folder")
    check_inputs("X3", rom, cx4)
    root.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    audit.capture(root, emulator, None, rom, cx4, "X3", "normal", timeout,
                  script_text=script(root, advance), x11_shm=False)
    return audit.playback_checks(root, "normal", "X3")


def receipt(folder, advance=False):
    """Bind the captured rows and raw inputs to this observer and the pinned release."""
    from PIL import Image
    from linux_x3_contact_mirror import manifest

    folder = private(folder)
    portable = folder / "emulator"
    check_inputs("X3", folder/"source.sfc", portable/"Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists() and
            (folder/"read.lua").read_text(encoding="utf-8") == script(folder, advance),
            "Different recording or observer")
    ref = manifest()
    require(audit.digest(portable/"EmuHawk.exe") == ref["emuhawkSha256"] and
            audit.digest(portable/"dll/bsnes.wbx.zst") == ref["waterboxFileSha256"], "Different build")
    warnings = audit.playback_checks(folder, "normal", "X3")

    def table(file):
        with (folder/file).open(encoding="utf-8", newline="") as source:
            return list(csv.DictReader(source))

    last = HELD_LAST if advance else LAST
    samples = table("domains.csv")
    states = table("states.csv")
    require([r["frame"] for r in states] == list(map(str, range(FIRST, last+1))),
            "Missing states")
    domains = ("WRAM", "VRAM", "CGRAM", "OAM", "APURAM")
    objects = set()
    pictures, low = sha256(), sha256()
    for t, row in zip(range(last+1), samples, strict=True):
        require(tuple(row) == ("frame", *domains) and int(row["frame"]) == t and
                all(audit.SHA256.fullmatch(row[d]) for d in domains), f"Invalid domain row {t}")
        with Image.open(folder/f"native-{t}.png") as picture:
            require(picture.size == (256, 224), f"Different dimensions {t}")
            pictures.update(picture.convert("RGB").tobytes())
        if t == 2417:
            common = pictures.hexdigest()
        if t < FIRST:
            continue
        state = states[t-FIRST]
        key = state["vram"]
        require(audit.SHA256.fullmatch(key), f"Invalid OBJ bank hash {t}")
        if key not in objects:
            path = folder/f"obj-{key}.bin"
            require(path.stat().st_size == 16384 and audit.digest(path) == key, f"Different OBJ bank {t}")
            objects.add(key)
        for domain in ("CGRAM", "OAM"):
            path = folder/f"{t}-{domain}.bin"
            require(path.stat().st_size == audit.SIZES[domain] and audit.digest(path) == row[domain],
                    f"Different {domain} at {t}")
        if advance and t >= 2095:
            data = (folder/f"{t}-LOW.bin").read_bytes()
            require(len(data) == 8192, f"Missing low WRAM {t}")
            low.update(data)
            if t <= 2225:
                vram = (folder/f"{t}-VRAM.bin").read_bytes()
                require(len(vram) == 65536 and sha256(vram).hexdigest().upper() == row["VRAM"]
                        and sha256(vram[0xC000:]).hexdigest().upper() == key, f"Different VRAM {t}")
    return dict(frames=last+1, states=states, domains=samples, distinct=len(objects),
                rgb=pictures.hexdigest(), common=common, low=low.hexdigest() if advance else None, warnings=warnings,
                hashes=tuple(audit.digest(folder/file).lower()
                             for file in ("domains.csv", "states.csv", "events.csv")))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("folder", "emulator", "rom", "cx4"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--timeout", type=int, default=3600)
    parser.add_argument("--advance", action="store_true")
    print(capture(**vars(parser.parse_args())))
