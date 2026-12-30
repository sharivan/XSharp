"""B193. X3 USA stage 12, checkpoint two, two overlapping alarms.

Keep memory, screens, the emulator and all private inputs out of Git.
"""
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

FIRST, LAST = 1545, 1637
LOG_FROM = 1520
MODES = ("normal", "paused")
LUA = r"""
local out = [=[@DIR@/]=]
local pause = @PAUSE@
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
 assert(gameinfo.getromhash():upper()=="@ROM@" and cfg.PreferredCores["SNES"]=="BSNESv115+" and emu.framecount()==0)
 local function b(a)return memory.read_u8(a,"WRAM")end
 local function u(a)return memory.read_u16_le(a,"WRAM")end
 local present={OAM=544,VRAM=65536,CGRAM=512}
 for name,size in pairs(present)do assert(memory.getmemorydomainsize(name)==size) end
 local applied=false
 local function pick()
  local id=event.on_bus_exec(function()
   if applied then return end
   assert(emu.framecount()+1==828)
   memory.write_u8(0x1FAE,12,"WRAM")
   memory.write_u8(0x1FAF,1,"WRAM")
   memory.write_u8(0x1FB5,2,"WRAM")
   memory.write_u8(0x1FDA,255,"WRAM")
   applied=true
  end,0x009ABC,"Select stage 12 checkpoint 2","System Bus")
  assert(id and #id>1)
 end
 @EXTRA@
 local state=assert(io.open(out.."low.bin","wb"))
 if not pause then client.unpause()end
 for i=1,@LAST@ do
  if i==828 then pick()end
  if i==@FROM@ then register()end
  joypad.set({Start=i==636 or i==720,Right=(i>=1230 and i<1258) or i>=1395,
   Left=i>=1294 and i<1353,B=false,Y=false,A=false,Up=false,Down=false},1)
  if pause then client.unpause()end
  emu.frameadvance()
  if pause then client.pause()end
  assert(emu.framecount()==i and client.ispaused()==pause)
  settings()
  if i>=@FROM@ then
   details(i)
   local data=memory.read_bytes_as_array(0,8192,"WRAM")
   local j=data[0]~=nil and 0 or 1
   for p=j,8191+j,256 do state:write(string.char(table.unpack(data,p,p+255)))end
   if i>=@FIRST@ then client.screenshot(out.."native-"..i..".png")end
  end
 end
 assert(applied)
 state:close()
 low:close()
 events:close()
 client.pause()
end
local ok,err=xpcall(run,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


DOMAINS = ("WRAM", "VRAM", "CGRAM", "OAM", "APURAM")
SAMPLE = r"""
 assert(client.getversion()=="2.11" and emu.getsystemid()=="SNES")
 local actual={}
 for _,name in pairs(memory.getmemorydomainlist()) do actual[name]=memory.getmemorydomainsize(name) end
 local dom={"WRAM","VRAM","CGRAM","OAM","APURAM"}
 local size={131072,65536,512,544,65536}
 for j,name in ipairs(dom)do assert(actual[name]==size[j])end
 assert((actual.CARTRAM or 0)==0)
 local samples=assert(io.open(out.."domains.csv","w"))
 samples:write("frame,",table.concat(dom,","),"\n")
 local function sample(i)
  samples:write(i)
  for j,name in ipairs(dom)do samples:write(",",memory.hash_region(0,size[j],name)) end
  samples:write("\n")
 end
"""


def script(folder, mode, *, full=True):
    root = private(folder)
    require(mode in MODES and not any(s in str(root) for s in ("]=]", "\n", "\r")), "Invalid destination")
    extra = EXTRA.replace("for _,site in", "local function register()\nfor _,site in")
    extra = extra.replace("local function keep", "end\nlocal function keep")
    require(extra.count("local function register()") == 1, "Check the order observer")
    source = LUA
    if full:
        source = (source.replace(" @EXTRA@", SAMPLE+" @EXTRA@")
                  .replace("   details(i)", "   sample(i)\n   details(i)")
                  .replace("if i>=@FIRST@ then client.screenshot", "if i>=@FROM@ then client.screenshot")
                  .replace(" state:close()", " samples:close()\n state:close()"))
    return (source.replace("@EXTRA@", extra).replace("@EXEC@", ",".join(map(hex, EXEC)))
            .replace("@REGS@", ",".join(map(hex, REGS))).replace("@RANGES@", f"i>={FIRST}")
            .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@PAUSE@", str(mode=="paused").lower())
            .replace("@FROM@", str(LOG_FROM)).replace("@FIRST@", str(FIRST)).replace("@LAST@", str(LAST))
            .replace("@DIR@", root.as_posix()))


def capture(base, emulator, rom, firmware, mode, timeout=600):
    folder = private(private(base)/mode)
    check_inputs("X3", rom, firmware)
    require(sys.platform == "linux" and emulator.name == "EmuHawk.exe" and not folder.exists() and timeout>0,
            "Use Linux BizHawk 2.11 and a new private folder")
    folder.parent.mkdir(mode=0o700, exist_ok=True, parents=True)
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


def receipt(folder, mode):
    """Verify cold start inputs, emulator identity, observer and local outputs."""
    from linux_x3_contact_mirror import manifest
    root = private(folder)
    portable = root/"emulator"
    check_inputs("X3", root/"source.sfc", portable/"Firmware/SNES_cx4.rom")
    identity = manifest()
    require(not (root/"recording.bk2").exists(), "Unexpected recording")
    observer = (root/"read.lua").read_text(encoding="utf-8")
    full = observer == script(root, mode)
    if not full:
        require(observer == script(root, mode, full=False) and not (root/"domains.csv").exists(),
                "Changed observer or mixed capture formats")
    require(audit.digest(portable/"EmuHawk.exe") == identity["emuhawkSha256"] and
            audit.digest(portable/"dll"/"bsnes.wbx.zst") == identity["waterboxFileSha256"],
            "Unexpected BizHawk build or SNES core")
    warnings = audit.playback_checks(root, mode, "X3")
    require(warnings["waterboxHashMismatch"] == 0, "Waterbox hash mismatch")
    low = (root/"low.bin").read_bytes()
    with (root/"low.csv").open("r", encoding="utf-8", newline="") as port:
        rows = list(csv.reader(port))
    require(len(low) == 8192*len(rows) and len(rows) == LAST-LOG_FROM+1, "Incomplete low WRAM observations")
    for i, (number, digest) in enumerate(rows):
        require(int(number) == LOG_FROM+i and sha256(low[i*8192:(i+1)*8192]).hexdigest() == digest.lower(),
                "WRAM sample out of order")
    return low, (root/"events.csv").read_bytes(), warnings, full


def domains(root):
    """Bind the three exported buffers to the full memory observations at that advance."""
    with (root/"domains.csv").open("r", encoding="ascii", newline="") as port:
        table = csv.reader(port, strict=True)
        require(next(table, None) == ["frame", *DOMAINS], "Different memory domains")
        rows = list(table)
    require(len(rows) == LAST-LOG_FROM+1, "Missing memory observations")
    for i, row in enumerate(rows, LOG_FROM):
        require(len(row) == 6 and row[0] == str(i) and all(audit.SHA256.fullmatch(x) for x in row[1:]),
                f"Invalid memory sample {i}")
        if i >= FIRST:
            for key, value in zip(DOMAINS[1:4], row[2:5], strict=True):
                require(audit.digest(root/f"{i}-{key}.bin").lower() == value.lower(),
                        f"Buffer does not belong to {key} at {i}")
    return rows


def compare_domains(paths):
    a, b = [domains(path) for path in paths]
    require(a == b, "Memory differed between continuous and paused execution")
    require(audit.digest(paths[0]/"domains.csv").lower() ==
            "823c72b1cb936d87d5284674db0534ec4186af16b41817aab1e4560dc0f277f6",
            "Changed memory history")


def paired(base):
    paths = [private(private(base)/m) for m in MODES]
    left, right = [receipt(d, m) for d, m in zip(paths, MODES, strict=True)]
    require(left[3] == right[3], "Mixed original and extended captures")
    if left[3]:
        compare_domains(paths)
    require(left[:2] == right[:2], "Different control state or callbacks")
    low, events = left[:2]
    require(sha256(low).hexdigest() == "fd042449d8b253e06218bd38498229ddd5e96c58aeb9dfe215fbe3a54bc42aec"
            and sha256(events).hexdigest() == "5d32dcd3be127de46b00c8d66e1ea0e65c4a6178efa003c082b49f728bf1ab18",
            "Changed execution")
    from PIL import Image
    domain, picture, full_picture = sha256(), sha256(), sha256()
    for t in range(FIRST, LAST+1):
        for key, size in (("OAM", 544), ("VRAM", 65536), ("CGRAM", 512)):
            a, b = [(path/f"{t}-{key}.bin").read_bytes() for path in paths]
            require(len(a) == size and a == b, f"Changed {key} at {t}")
            domain.update(a)
    for t in range(LOG_FROM if left[3] else FIRST, LAST+1):
        values = []
        for path in paths:
            with Image.open(path/f"native-{t}.png") as im:
                require(im.size == (256, 224), f"Changed viewport at {t}")
                values.append(im.convert("RGBA").tobytes())
        require(values[0] == values[1], f"Different image at {t}")
        full_picture.update(values[0])
        if t >= FIRST:
            picture.update(values[0])
    if left[3]:
        require(full_picture.hexdigest() == "b5aeab9369655707b502e29a857c2f6eecd89ca6b7344c3ef41361b77178da0b",
                "Different display history")
    require(domain.hexdigest() == "19f72d814553e8b2317f2684a1fd2816342189120ecbe4cf88e95ab6ad2d1c38"
            and picture.hexdigest() == "17613c27fe11c7b6f76c2d43a6dc921d0241a1542c13b4d13fa2b7a86d8a080e",
            "Different screen data")
    return paths[0], low, (left[2], right[2])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--capture", action="store_true")
    for flag in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+flag, type=Path)
    args = parser.parse_args()
    if args.capture:
        if not (args.emulator and args.rom and args.cx4):
            parser.error("Capture requires --emulator, --rom and --cx4")
        for mode in MODES:
            capture(args.base, args.emulator, args.rom, args.cx4, mode)
    root, low, warnings = paired(args.base)
    full = (root/"domains.csv").exists()
    scope = "five domains throughout" if full else "earlier partial domain capture"
    images = LAST-(LOG_FROM if full else FIRST)+1
    print(f"Both runs agree on {len(low)//8192} low WRAM blocks and {images} images, {scope}. {warnings}")


if __name__ == "__main__":
    main()
