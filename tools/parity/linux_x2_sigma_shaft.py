"""B275. Pair the normal and step-by-step X2 final shaft from a controlled preload.

The Lua observer sets stage 5, variant 4 and the parts once. The second
setup point supplies the upper camera bounds and the initial horizontal
position before the preload. All subsequent commands use the controller.
"""
import argparse
import csv
from hashlib import sha256
from pathlib import Path
from shutil import disk_usage
from struct import pack

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_probe_series import check_inputs, private
import linux_x2_intro_pause as prior


FIRST = 3749
DISPLAYS = 1016
HELD = 796
WAITS = 31
DOMAINS = ("WRAM", "VRAM", "CGRAM", "OAM", "APURAM")
BLOCKS = {"low": 8192, "VRAM": 65536, "CGRAM": 512, "OAM": 544}
RGB_INDEX = "2fad8ceca25f79aa9256fc3273f3fcfc3b76d6890443e4e545312c5ef5440785"

# Action, X/Y (Q8), velocities, resume timer, lock and camera.
MOTION = ((0x09DA, 8), (0x09F2, 4), (0x0A27, 1), (0x0A46, 1), (0x1E5D, 2), (0x1E60, 2))
MOTION_SHA256 = "d9929ad3b8f35ee5950a03c51662537d676966326d78db5c78d5306eecc991d4"
TRAJECTORY_SHA256 = "40cbca6c7d8ff33c71a2261e6de4f9605c479d179acf3f371c0755d6ef69f45d"

# Keep the shared cold-start checks for the core, throttle, audio and source.
BODY = r"""
 local log=assert(io.open(out.."path.csv","w"))
 local setup,changed,tick,drop=false,false,-1,-1
 local function set(a,v) memory.write_u16_le(a,v,"WRAM") end
 local function put(a,v) memory.write_u8(a,v,"WRAM") end
 local function row(a)
  log:write(table.concat({emu.framecount(),string.format("%06X",a),tick,drop,b(0xD2),b(0x1FAD),b(0x1FAE),b(0x1FB4),b(0x1FD6),b(0x9CC),w(0x9DD),w(0x9E0),w(0x1E5D),w(0x1E60),w(0x1E7A),w(0x1E7C),w(0xB5),w(0xB7),w(0x9DA),b(0xA46),b(0x9FF),w(0xD22),w(0xD1A),b(0x60),b(0x1F50),b(0x1F51),b(0x1F37),b(0x40),b(0x1F18),b(0x1F1A),b(0x9DC),b(0x9DF),w(0x9F2),w(0x9F4)},","),"\n")
  if tick%25==0 then log:flush() end
 end
 local function observe(a)
  local id=event.on_bus_exec(function()
   if a==0x9761 and not setup then
    assert(b(0x1FAD)==0)
    put(0x1FAD,5)
    put(0x1FAE,4)
    for j=0,2 do put(0x1FD6+j,0x81+j) end
    setup=true
   end
   if not setup then return end
   if a==0x9E85 and not changed then
    row(a)
    for _,addr in ipairs({0x09DD,0x09FA}) do set(addr,3648) end
    for _,addr in ipairs({0x1E5D,0x1E7A,0xB5,0x1E66,0x1E68,0x1E6E,0x1E70}) do set(addr,3584) end
    for _,addr in ipairs({0x1E6A,0x1E6C,0x1E78,0x1E7E}) do set(addr,272) end
    for _,addr in ipairs({0x1E9D,0x1EBA,0xB9}) do set(addr,1792) end
    for _,addr in ipairs({0x1EA0,0x1EBC,0xBB}) do set(addr,264) end
    changed=true
   end
   if a==0x98F6 then
    tick=tick+1
    if drop>=0 then drop=drop+1 end
   end
   if a==0x29C3D8 then drop=0 end
   if a~=0x98F6 then row(a) end
  end,a,"Shaft dispatch","System Bus")
  assert(id and #id>1)
 end
 for _,a in ipairs({0x9761,0x9769,0x979A,0x97E3,0x9D67,0x9D6E,0x9E85,0x9E88,0x97E6,0x97EB,0x9819,0x98F6,0x9905,0x29C325,0x29C36E,0x29C3D8,0xEA07,0xC183}) do observe(a) end
 local streams={}
 for _,name in ipairs({"VRAM","CGRAM","OAM","low"}) do streams[name]=assert(io.open(out..name..".bin","wb")) end
 local function store(target,domain,n)
  local a=memory.read_bytes_as_array(0,n,domain)
  local first=a[0]~=nil and 0 or 1
  for p=first,n+first-1,256 do
   streams[target]:write(string.char(table.unpack(a,p,math.min(p+255,n+first-1))))
  end
 end
 local ports=assert(io.open(out.."ports.csv","w"))
 for _,base in ipairs({0,0x60000}) do
  for _,reg in ipairs({0x2100,0x2101,0x2105,0x2107,0x2108,0x2109,0x210B,0x210C,0x210D,0x210E,0x210F,0x2110,0x2111,0x2112,0x2123,0x2124,0x2125,
                        0x212C,0x212D,0x212E,0x212F,0x2130,0x2131,0x2132,0x420C}) do
   local bus=base+reg
   local id=event.on_bus_write(function(at,v)
    if setup then
     local r=emu.getregisters()
     ports:write(table.concat({emu.framecount(),tick,drop,at,v%256,r.PC,b(0x9CC),r.V,r.H},","),"\n")
    end
   end,bus,"Shaft PPU "..bus,"System Bus")
   assert(id and #id>1)
  end
 end
 local views=assert(io.open(out.."views.csv","w"))
 local function display()
  views:write(table.concat({emu.framecount(),tick,drop,emu.islagged() and 1 or 0,w(0x9DD)*256+b(0x9DC),w(0x9E0)*256+b(0x9DF),w(0x1E5D),w(0x1E60),b(0x9CC),
    memory.hash_region(0,131072,"WRAM"),memory.hash_region(0,65536,"VRAM"),memory.hash_region(0,512,"CGRAM"),memory.hash_region(0,544,"OAM"),memory.hash_region(0,65536,"APURAM")},","),"\n")
  views:flush()
  store("low","WRAM",8192)
  store("VRAM","VRAM",65536)
  store("CGRAM","CGRAM",512)
  store("OAM","OAM",544)
  client.screenshot(out.."native-"..emu.framecount()..".png")
 end
 local step=STEP_FLAG
 if not step then client.unpause() end
 for n=1,6500 do
  local prior=emu.framecount()
  local start=n%90==2 and n<1000 and not setup
  if setup and b(0x60)~=0 and tick>=0 then start=true end
  local right=tick>=50 and tick<92 or (drop>=0 and drop<52)
  joypad.set({Start=start,Right=right,Left=false,B=false,Y=false,A=false,Up=false,Down=false},1)
  if step then client.unpause() end
  emu.frameadvance()
  if step then client.pause() end
  settings()
  assert(client.ispaused()==step and emu.framecount()==prior+1)
  if drop>=0 then display() end
  if tick>280 and (b(0x1F37)==1 or w(0x9DD)<3300 or b(0x9FF)==0) then break end
  if drop>=984 or tick>=3400 then break end
 end
 client.pause()
 ports:close()
 views:close()
 for _,stream in pairs(streams) do stream:close() end
 log:close()
"""


def render(folder, paused):
    require(not any(c in str(folder) for c in "[]\n\r"), "Choose a path safe for Lua")
    start, finish = " local log=", "end\nlocal ok,e=xpcall(main,debug.traceback)"
    require(prior.LUA.count(start) == 1 and prior.LUA.count(finish) == 1, "Review the cold start")
    body = BODY.replace("STEP_FLAG", "true" if paused else "false")
    script = prior.LUA[:prior.LUA.index(start)] + body + prior.LUA[prior.LUA.index(finish):]
    return script.replace("@ROOT@", str(folder))


def capture(folder, paused, emulator, rom, firmware):
    check_inputs("X2", rom, firmware)
    require(disk_usage(folder.parent).free > 300 * 1024 ** 2, "Allow space for another private run")
    # Both cold starts run at 100%. In the second, Lua pauses before
    # reading the buffer and memory of each individual frame.
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", 650,
                  script_text=render(folder, paused), x11_shm=False)


def visit(index):
    require(type(index) is int and 0 <= index < DISPLAYS, "Outside the display interval")
    return index - min(WAITS, max(0, index - HELD))


def validate(rows):
    require(len(rows) == DISPLAYS, "Incomplete descent")
    for i, row in enumerate(rows):
        require(len(row) == 9 + len(DOMAINS), f"Missing fields in display {i}")
        frame, tick, drop, lag, x, y, cx, cy, clock = map(int, row[:9])
        d = visit(i)
        require((frame, tick, drop, lag, clock) == (FIRST + i, 2240 + d, d, 0, (251 + d) & 255),
                f"Dispatch or clock changed on display {i}")
        require(cx == 3584 and 272 <= cy <= 3328, f"Camera left the shaft at {d}")
        require(all(len(bytes.fromhex(h)) == 32 for h in row[9:]), f"Invalid domain hash on display {i}")
    return rows


def characters(image):
    """Replay the initial patterns and stage-five descriptor, independently of the two runs."""
    from struct import unpack
    from native_probe import Probe
    import native_stage_jobs as jobs
    import native_tile_programs as tiles
    import native_resource_streams as streams

    p = Probe(image, db=6)
    p.put(0x4210, 128)
    p.x = 0
    p.run(0x87AF, limit=3000)
    ports = [(a & 65535, v) for a, v in p.writes if 0x2115 <= a & 65535 <= 0x2119]
    require(ports[:3] == [(0x2115, 128), (0x2116, 0), (0x2117, 16)] and
            [r for r, _ in ports[3:]] == [0x2118, 0x2119] * 256, "Different initial patterns")
    first = bytes(v for _, v in ports[3:])
    report = jobs.catalogue("X2", image)
    req = report["stages"][5]
    _, queue = jobs.probe(image, report, int(req["selector"], 16), deferred=False)
    require(len(queue) == 1 and unpack("<BHHHB", queue[0]) == (128, 0x1100, 28160, 0, 127),
            "Changed X2 final stage DMA")
    dynamic = tiles.catalogue("X2", image)
    require(len(dynamic["stages"][5]["selectors"]) == 1 and not tiles.probe(image, dynamic, 5, 0)[1],
            "Unexpected dynamic tile stream")
    p, _ = streams.probe("X2", image, int(req["resource"], 16))
    return first + bytes(p.byte(0x7F0000 + j) for j in range(28160))


def check_patterns(folder):
    expected = characters((folder/"source.sfc").read_bytes())
    require(len(expected) == 0x7000, "Unexpected initial patterns or stage payload")
    with (folder/"VRAM.bin").open("rb") as stream:
        for i in range(DISPLAYS):
            actual = stream.read(BLOCKS["VRAM"])
            require(actual[0x2000:0x9000] == expected, f"Wrong stage graphics at display {i}")


def records(folder, paused):
    check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require((folder/"read.lua").read_text() == render(folder, paused), "Wrong route or observer")
    warnings = audit.playback_checks(folder, "paused-a" if paused else "normal", "X2")
    require(warnings["waterboxHashMismatch"] == 0, "Core memory mismatch")
    with (folder/"views.csv").open(newline="") as log:
        rows = validate(list(csv.reader(log)))
    for name, size in BLOCKS.items():
        file = folder/(name + ".bin")
        require(file.stat().st_size == size * DISPLAYS, f"Wrong length of {name}")
        if name != "low":
            col = 9 + DOMAINS.index(name)
            with file.open("rb") as f:
                for i, row in enumerate(rows):
                    require(sha256(f.read(size)).digest() == bytes.fromhex(row[col]), f"{name} mismatch on {i}")
    samples = sha256()
    positions = sha256()
    with (folder/"low.bin").open("rb") as memory:
        for i, row in enumerate(rows):
            low = memory.read(BLOCKS["low"])
            x, y, cx, cy = (int.from_bytes(low[a:a+n], "little")
                             for a, n in ((0x09DC, 3), (0x09DF, 3), (0x1E5D, 2), (0x1E60, 2)))
            require([x, y, cx, cy, low[0x09CC]] == list(map(int, row[4:9])), f"WRAM fields differ at {i}")
            if not i or visit(i) != visit(i-1):
                for a, n in MOTION:
                    samples.update(low[a:a+n])
                positions.update(pack("<iiii", x, y, cx, cy))
    require(samples.hexdigest() == MOTION_SHA256, "Release state or motion changed")
    require(positions.hexdigest() == TRAJECTORY_SHA256, "Position or camera changed")
    return rows, warnings


def rgb(path):
    from PIL import Image
    with Image.open(path) as image:
        require(image.size == (256, 224), f"Unexpected native dimensions for {path.name}")
        return image.convert("RGB").tobytes()


def compare(a, b):
    require(a != b, "Use two separate runs")
    primary, wa = records(a, False)
    other, wb = records(b, True)
    require(primary == other, "Display metadata or memory differs between runs")
    for name in ["path.csv", "ports.csv", *(n + ".bin" for n in BLOCKS)]:
        require(digest(a/name) == digest(b/name), f"Different {name} in the two runs")
    # A pair made after selecting the stage too late also agrees with itself.
    check_patterns(a)
    index = bytearray()
    for row in primary:
        name = f"native-{row[0]}.png"
        image = rgb(a/name)
        require(image == rgb(b/name), f"RGB24 differs in {name}")
        index.extend(sha256(image).digest())
    require(sha256(index).hexdigest() == RGB_INDEX, "Unexpected display sequence")
    return bytes(index), (wa, wb)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("normal", type=Path)
    parser.add_argument("paused", type=Path)
    for name in ("emulator", "rom", "cx4", "index"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    pair = private(args.normal), private(args.paused)
    require(pair[0] != pair[1], "Use separate folders")
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4 and not any(p.exists() for p in pair),
                "Supply all private inputs and two new folders for capture")
        for i, path in enumerate(pair):
            capture(path, bool(i), args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    index, warnings = compare(*pair)
    if args.index:
        dest = private(args.index)
        if dest.exists():
            require(dest.read_bytes() == index, "Stored RGB24 hashes disagree")
        else:
            with dest.open("xb") as f:
                f.write(index)
    print(dict(displays=len(index)//32, visits=DISPLAYS-WAITS, rgb24=RGB_INDEX, warnings=warnings))


if __name__ == "__main__":
    main()
