"""B194 and B195. Private X3 Doppler IV ascent with controlled checkpoint selection."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private
from linux_x3_trapper_floor import DOMAINS, SAMPLE

MODES = ("normal", "paused")
FIRST = 1228
# The first number is the duration in displays. A dot releases every button.
INPUTS = (
    (635, "."), (1, "S"), (83, "."), (1, "S"), (509, "."), (61, "R"),
    (14, "R"), (18, "BR"), (197, "R"), (20, "YRA"), (15, "BYRA"), (34, "YR"), (3, "R"),
    (16, "BYR"), (25, "YR"), (12, "RA"), (15, "BYRA"), (13, "YR"), (19, "YRA"), (1, "R"),
    (21, "YRA"), (2, "YR"), (16, "YRA"), (4, "R"), (15, "YRA"), (2, "R"), (26, "YRA"),
    (2, "R"), (26, "YRA"), (2, "R"), (17, "YRA"), (15, "BRA"), (24, "R"), (25, "RA"),
    (2, "R"), (19, "RA"), (33, "UR"), (116, "U"), (337, "BA"), (216, "."), (9, "L"),
    (14, "BU"), (96, "U"), (46, "L"), (12, "BU"), (161, "U"), (28, "RA"), (2, "R"),
    (29, "RA"), (3, "R"), (26, "RA"), (6, "R"), (28, "RA"), (2, "R"), (10, "RA"),
    (32, "BRA"), (5, "R"), (25, "BR"), (5, "R"), (25, "BR"), (5, "R"), (25, "BR"), (5, "R"),
    (25, "BR"), (5, "R"), (25, "BR"), (5, "R"), (25, "BR"), (5, "R"), (25, "BR"), (5, "R"),
    (25, "BR"), (5, "R"), (25, "BR"), (5, "R"), (25, "BR"), (5, "R"), (1, "BRA"),
    (24, "BLA"), (29, "L"), (1, "BLA"), (25, "BRA"), (12, "R"), (1, "BRA"), (25, "BLA"),
    (25, "L"), (1, "BLA"), (19, "BRA"), (10, "R"), (1, "BR"), (18, "BL"), (475, "."),
)
LAST = sum(frames for frames, buttons in INPUTS)
SITES = (
    0x009ABC, 0x00DF75, 0x00E1B6, 0x00BAC8, 0x00B9AA,
    0x03C11D, 0x04D24B, 0x04DC97, 0x03B39D, 0x03B3F8, 0x03B4F4,
    0x03B405, 0x02FCB1, 0x03BAEE, 0x03B41D, 0x03B3D8, 0x03B44B, 0x03B46B,
    0x02C400, 0x03B49C, 0x03B4C2, 0x03B4C7, 0x03B4CA, 0x04D180, 0x03B4D8,
    0x01DCC7, 0x01DD16, 0x01DD66, 0x01DDB7, 0x01DE37, 0x01DE76,
    0x00DCC0, 0x0593D1, 0x059487,
)
HEADER = "n,pc,clock,d,a,x,y,p,action,step,camera_x,camera_y,lock,owner,actor0,actor1,fixed,holds,mark"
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
 local function u(a)return memory.read_u16_le(a,"WRAM")end
 local low=assert(io.open(out.."low.bin","wb"))
 local log=assert(io.open(out.."calls.csv","w"))
 log:write("@HEADER@\n")
 local applied=false
 local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,13,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,0,"WRAM")
    applied=true
   end
   if now>=@FIRST@ or a==0x9ABC then
    local r=emu.getregisters()
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,r.P,
                  b(0x9DA),b(0x9DB),u(0x1E5D),u(0x1E60),b(0x1F25),u(0x1F1F),b(0xD22),b(0xD62),
                  b(0xCCA),b(0x1F4F),b(0x1FE0)}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"Doppler IV visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 local pads={}
 for _,run in ipairs({@PAD@}) do
  for count=1,run[1] do pads[#pads+1]=run[2] end
 end
 assert(#pads==@LAST@)
 local function supply(n)
  local names={"B","Y","Select","Start","Up","Down","Left","Right","A","X","L","R"}
  local held={}
  for k,name in ipairs(names) do held[name]=(pads[n]&(65536>>k))~=0 end
  joypad.set(held,1)
 end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
  supply(n)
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


def program(inputs):
    """Translate the reviewed button runs to SNES masks for one cold start."""
    keys = dict(B=32768, Y=16384, S=4096, U=2048, D=1024, L=512, R=256, A=128)
    runs = []
    for count, buttons in inputs:
        require(type(count) is int and count > 0 and isinstance(buttons, str) and buttons,
                "Expected a button run")
        chosen = "" if buttons == "." else buttons
        require(len(set(chosen)) == len(chosen) and set(chosen) <= keys.keys()
                and not {"L", "R"} <= set(chosen) and not {"U", "D"} <= set(chosen),
                "Invalid directions or buttons")
        mask = sum(keys[key] for key in chosen)
        runs.append(f"{{{count},{mask}}}")
    return ",".join(runs)


def script(folder, mode, *, full=True):
    root = private(folder)
    require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
    source = LUA
    if full:
        # Preserve the initial state and every update, including the cold boot.
        source = (source.replace(" local applied=false", SAMPLE + """
 local function display(n)
  sample(n)
  client.screenshot(out.."native-"..n..".png")
 end
 display(0)
 local applied=false""")
                  .replace("  if n>=@FIRST@ then", "  display(n)\n  if n>=@FIRST@ then")
                  .replace(" low:close()", " samples:close()\n low:close()"))
    return (source.replace("@PAD@", program(INPUTS))
            .replace("@STEP@", str(mode == "paused").lower()).replace("@OUT@", root.as_posix())
            .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@FIRST@", str(FIRST))
            .replace("@LAST@", str(LAST)).replace("@HEADER@", HEADER)
            .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in SITES)))


def capture(folder, emulator, rom, firmware, mode, timeout):
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Use a fresh private folder and BizHawk 2.11")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


def block(low, n):
    require(type(n) is int and FIRST <= n <= LAST and len(low) >= (n - FIRST + 1) * 8192,
            "Display outside the ascent")
    return memoryview(low)[(n - FIRST) * 8192:(n - FIRST + 1) * 8192]


def receipt(folder, mode):
    """Qualify the build, initial state, observer, callbacks and per-display samples."""
    from linux_x3_contact_mirror import manifest
    identity = manifest()
    folder = private(folder)
    portable = folder / "emulator"
    check_inputs("X3", folder / "source.sfc", portable / "Firmware/SNES_cx4.rom")
    require(not (folder / "recording.bk2").exists(), "Unexpected recording")
    observer = (folder / "read.lua").read_text(encoding="utf-8")
    full = observer == script(folder, mode)
    if not full:
        require(observer == script(folder, mode, full=False)
                and not (folder / "domains.csv").exists() and not any(folder.glob("native-*.png")),
                "Changed observer or incomplete visual capture")
    require(audit.digest(portable / "EmuHawk.exe") == identity["emuhawkSha256"] and
            audit.digest(portable / "dll" / "bsnes.wbx.zst") == identity["waterboxFileSha256"],
            "Unexpected BizHawk build or SNES core")
    warnings = audit.playback_checks(folder, mode, "X3")
    require(warnings["waterboxHashMismatch"] == 0, "Waterbox module mismatch")
    low = (folder / "low.bin").read_bytes()
    require(len(low) == 8192 * (LAST - FIRST + 1), "Incomplete low WRAM")
    with (folder / "calls.csv").open("r", encoding="utf-8", newline="") as port:
        records = csv.reader(port)
        require(next(records, None) == HEADER.split(","), "Different callback schema")
        rows = [tuple(map(int, row)) for row in records]
    require(rows and rows[0][:2] == (828, 0x009ABC), "Missing controlled stage selection")
    require(all(len(row) == len(HEADER.split(",")) and row[1] in SITES for row in rows)
            and all(FIRST <= b[0] <= LAST and a[0] <= b[0] and a[2] < b[2]
                    for a, b in zip(rows, rows[1:])), "Unexpected callback order")
    return low, rows, warnings, full


def domain_history(path, last):
    """Validate every sample, including the state before the first advance."""
    with path.open("r", encoding="ascii", newline="") as port:
        records = csv.reader(port, strict=True)
        require(next(records, None) == ["frame", *DOMAINS], "Unexpected memory domains")
        rows = list(records)
    require(len(rows) == last + 1, "Incomplete domain history")
    for n, row in enumerate(rows):
        require(len(row) == len(DOMAINS) + 1 and row[0] == str(n)
                and all(audit.SHA256.fullmatch(v) for v in row[1:]), f"Bad domain row {n}")
    return rows


def compare_displays(paths):
    """Require equal domain histories and complete decoded framebuffers in both runs."""
    from PIL import Image
    histories = [domain_history(folder / "domains.csv", LAST) for folder in paths]
    for n, (left, right) in enumerate(zip(*histories, strict=True)):
        for name, a, b in zip(DOMAINS, left[1:], right[1:], strict=True):
            require(a == b, f"{name} differs on display {n}")
    pixels = sha256()
    for n in range(LAST + 1):
        rgba = []
        for folder in paths:
            with Image.open(folder / f"native-{n}.png") as image:
                require(image.size == (256, 224), f"Unexpected resolution on display {n}")
                rgba.append(image.convert("RGBA").tobytes())
        require(rgba[0] == rgba[1], f"Different image on display {n}")
        pixels.update(rgba[0])
    return audit.digest(paths[0] / "domains.csv"), pixels.hexdigest()


def paired(base, *, require_full=False):
    paths = [private(private(base) / mode) for mode in MODES]
    left, right = [receipt(folder, mode) for folder, mode in zip(paths, MODES, strict=True)]
    require(left[3] == right[3], "Mixed capture formats")
    require(left[3] or not require_full, "Prior control-only captures lack video and full memory")
    require(left[:2] == right[:2], "Cold starts differ")
    low, rows = left[:2]
    expected = {"low.bin": "9422B8A1B0F91CDF3EB872E6759BAF8ACD53D320BFC364256238085E4BF3E29C", "calls.csv": "BEBB4EC98F925DA221E26CC3310F731C0D16D9DF79FE7F33132E2E0D6E1FF39D"}
    for mode in MODES:
        for name, digest in expected.items():
            require(audit.digest(private(base) / mode / name) == digest, "Unexpected " + name)
    if left[3]:
        domains, rgba = compare_displays(paths)
        require(domains == "5750BA97A5D1ACCD6113C7EF22B9F64D5D95D3C5BA07B2B4DB9127B5A88C426D",
                "Different domain history from the reviewed run")
        require(rgba == "4e701d5f22f07cac21c54174c2a11c77a47de465ec1eb3713e565e7568da3848",
                "Different displays from the reviewed run")
    return low, rows, (left[2], right[2])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    parser.add_argument("--timeout", type=int, default=3600)
    parser.add_argument("--capture", action="store_true")
    args = parser.parse_args()
    base = private(args.base)
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("--capture requires the emulator, X3 ROM and CX4 paths")
        for mode in MODES:
            capture(base / mode, args.emulator, args.rom, args.cx4, mode, args.timeout)
    low, rows, checks = paired(base, require_full=True)
    print(len(low) // 8192, "low-WRAM blocks,", len(rows), "visits,",
          LAST + 1, "images and domain hashes per run", checks)


if __name__ == "__main__":
    main()
