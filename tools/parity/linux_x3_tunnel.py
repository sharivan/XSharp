"""Verify an input-only X3 USA run from power-on through the stage 07 miniboss.
All emulator output, screenshots and sampled memory belong outside the checkout.
"""
import argparse
import csv
from hashlib import sha256
from io import BytesIO
import json
from pathlib import Path
import re
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private, tile_pixel, u16
from linux_x3_kurageil import pixels


ROOT = audit.ROOT / "docs/parity/cloud-reviews/tunnel-rhino"
LENGTH = 30839
MODES = ("normal", "paused")
CONTROLLER_LUA = r"""
local paused = @PAUSED@
local out = [[@OUT@/]]
local pad = [[@PAD@]]
local function run()
 client.SetSoundOn(false)
 client.pause()
 client.speedmode(100)
 client.setscreenshotosd(false)
 client.invisibleemulation(false)
 local cfg=client.getconfig()
 local function check()
  assert(not client.GetSoundOn() and not client.isturbo() and not client.isseeking())
  assert(cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100)
  assert(cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping)
  assert(client.bufferwidth()==256 and client.bufferheight()==224)
 end
 assert(client.getversion()=='2.11' and cfg.PreferredCores.SNES=="BSNESv115+")
 assert(gameinfo.getromhash():upper()=="@ROM@" and not movie.isloaded() and emu.framecount()==0)
 local domains={'WRAM','VRAM','CGRAM','OAM','APURAM'}
 local sizes={131072,65536,512,544,65536}
 local hashes=assert(io.open(out..'domains.csv','w'))
 hashes:write('frame')
 for j,name in ipairs(domains) do
  assert(memory.getmemorydomainsize(name)==sizes[j])
  hashes:write(',',name,':',sizes[j])
 end
 hashes:write('\n')
 local function b(a) return memory.read_u8(a,'WRAM') end
 local function w(a) return memory.read_u16_le(a,'WRAM') end
 local function dump(frame,name,count)
  local stream=assert(io.open(out..frame..'-'..name..'.bin','wb'))
  local raw=memory.read_bytes_as_array(0,count,name)
  local j=raw[0]~=nil and 0 or 1
  for n=j,count+j-1,256 do stream:write(string.char(table.unpack(raw,n,math.min(n+255,count+j-1)))) end
  stream:close()
 end
@TRACE_OPEN@
 local n=0
 local names={S='Start',L='Left',R='Right',U='Up',D='Down',A='A',B='B',Y='Y',T='Select',X='X',['1']='L',['2']='R'}
 check()
 for count,token in pad:gmatch('(%d+)([%u%-]+)') do
  local keys={}
  for id,button in pairs(names) do keys[button]=token:find(id,1,true)~=nil end
  for _=1,tonumber(count) do
   n=n+1
   joypad.set(keys,1)
   if client.ispaused() then client.unpause() end
   emu.frameadvance()
   if paused then client.pause() end
   assert(emu.framecount()==n and client.ispaused()==paused)
   check()
   client.screenshot(out..n..'.png')
   hashes:write(n)
   for j,name in ipairs(domains) do hashes:write(',',memory.hash_region(0,sizes[j],name)) end
   hashes:write('\n')
@TRACE_FRAME@
  end
 end
 assert(n==@LENGTH@)
 hashes:close()
 f:close()
 client.pause()
end
local ok,err=pcall(run)
local result=assert(io.open(out..'result.txt','w'))
result:write(ok and 'OK' or tostring(err))
result:close()
client.exit()
"""


def controller_script(folder, mode, game, length, pad, trace_open, trace_frame):
    """Both controller runs use the same throttle, screenshot and memory checks."""
    path = private(folder).as_posix()
    require(mode in MODES and not any(c in path for c in ("]]", "\r", "\n")), "Unexpected output or mode")
    return (CONTROLLER_LUA.replace("@OUT@", path).replace("@PAUSED@", str(mode == "paused").lower())
            .replace("@LENGTH@", str(length)).replace("@ROM@", audit.REVISIONS[game].upper())
            .replace("@PAD@", pad).replace("@TRACE_OPEN@", trace_open).replace("@TRACE_FRAME@", trace_frame))


def read_pad():
    raw = (ROOT / "controller.txt").read_text(encoding="ascii")
    count = 0
    for word in raw.split():
        run = re.fullmatch(r"([1-9][0-9]{0,4})(-|[LRUDSABY]+)", word)
        require(run is not None, "Invalid controller run")
        count += int(run[1])
    require(count == LENGTH and sha256(raw.encode('ascii')).hexdigest() == CONTROLLER,
            "Unexpected input length or digest")
    return raw


def script(folder, mode):
    trace_open = r""" local f=assert(io.open(out..'trace.csv','w'))
 f:write('frame,lag,stage,checkpoint,x,y,action,step,hp,left,top,tile,active,id,mode,phase,sub,bx,by,bhp,clear,returnState,arm,tracks,hurt,wait,music,mask25\n')"""
    trace_frame = r"""   local k=0xd18
   f:write(table.concat({n,emu.islagged() and 1 or 0,b(0x1fae),b(0x1fb5),w(0x9dd),w(0x9e0),b(0x9da),b(0x9db),b(0x9ff),
    w(0x1e5d),w(0x1e60),b(0x1f18),b(k),b(k+10),b(k+1),b(k+2),b(k+3),w(k+5),w(k+8),b(k+39),b(k+52),b(k+59),
    b(k+64),b(k+128),b(0xa08),b(0x1f2c),b(0xfffd),b(0x1f25)},','),'\n')
   if n%100==0 then hashes:flush();f:flush() end
   if n==14400 or n==22800 or n>=23025 and n<=23295 or n>=25950 and n<=26340 or n>=29880 then
    dump(n,'WRAM',8192)
    dump(n,'OAM',544)
    dump(n,'CGRAM',512)
    if n%60==0 or n==26234 then dump(n,'VRAM',65536) end
   end"""
    return controller_script(folder, mode, "X3", LENGTH, read_pad(), trace_open, trace_frame)


def capture(folder, emulator, rom, firmware, mode, timeout=10800):
    """Start on a private X display. The observer checks the clock and pause status on every frame."""
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Choose a new private directory and a BizHawk 2.11 Linux installation")
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


DOMAINS = ("WRAM:131072", "VRAM:65536", "CGRAM:512", "OAM:544", "APURAM:65536")
FIELDS = ("frame,lag,stage,checkpoint,x,y,action,step,hp,left,top,tile,active,id,mode,phase,sub,"
          "bx,by,bhp,clear,returnState,arm,tracks,hurt,wait,music,mask25").split(",")
CONTROLLER = "a17ee12655c4ca9002529ff288b0f28e87e55d4a355511858844d89f6ee8ea06"
KEYS = (14400, 22800, 23100, 26234, 29888, 29920, 29980, 29981, 29982,
        30005, 30569, 30633, 30693, 30743, 30744, LENGTH)


def read_csv(path, columns, n, *, hashes=False):
    with path.open(encoding="ascii", newline="") as file:
        data = csv.reader(file, strict=True)
        require(next(data, None) == ["frame", *columns], f"Unexpected {path.name} columns")
        for frame, values in enumerate(data, 1):
            require(frame <= n and len(values) == len(columns) + 1 and values[0] == str(frame),
                    f"Missing or extra frame at {path.name} row {frame}")
            fields = values[1:]
            if hashes:
                require(all(re.fullmatch("[0-9A-F]{64}", value) for value in fields),
                        f"Invalid memory hash at {frame}")
                yield tuple(bytes.fromhex(value) for value in fields)
            else:
                require(all(value.isdigit() for value in fields) and fields[0] in ("0", "1"),
                        f"Unexpected state at {frame}")
                yield tuple(map(int, fields))
        require(data.line_num == n + 1, f"Incomplete {path.name}")


def stream(root, n):
    hashes = read_csv(root/"domains.csv", DOMAINS, n, hashes=True)
    trace = read_csv(root/"trace.csv", FIELDS[1:], n)
    yield from zip(hashes, trace, strict=True)


def check_frame(normal, paused, frame, da, db, domains, images):
    """Match the complete domains and the decoded image, independent of PNG compression."""
    for name, left, right in zip(DOMAINS, da, db, strict=True):
        require(left == right, f"{name} mismatch at {frame}")
        domains[name].update(left)
    # Decode the actual bytes read for this frame. Even an identical pair
    # must pass the PNG format, dimensions and full RGBA decode checks.
    a, b = ((folder/f"{frame}.png").read_bytes() for folder in (normal, paused))
    left = pixels(BytesIO(a))
    if a != b:
        require(left == pixels(BytesIO(b)), f"RGBA mismatch at {frame}")
    images.update(left)
    return left


def check_samples(normal, paused, frame, da, *, vram):
    """Verify the local extracts against both runs. Only the low WRAM window is retained."""
    for key, digest in zip(DOMAINS, da, strict=True):
        domain, size = key.split(":")
        if domain == "APURAM" or domain == "VRAM" and not vram:
            continue
        path = f"{frame}-{domain}.bin"
        data = (normal/path).read_bytes()
        require(data == (paused/path).read_bytes(), f"Sample mismatch in {path}")
        if domain == "WRAM":
            require(len(data) == 8192, f"Short WRAM sample in {path}")
        else:
            require(len(data) == int(size) and sha256(data).digest() == digest,
                    f"Domain dump does not match its frame in {path}")


def compare_frames(normal, paused, n):
    """Compare the decoded buffers and every domain, with independent sequence checks."""
    require(normal != paused and n > 0, "Need two different runs")
    domains = {key: sha256() for key in DOMAINS}
    images, states = sha256(), sha256()
    lagged = 0
    rows, samples = {}, {}
    for frame, (a, b) in enumerate(zip(stream(normal, n), stream(paused, n), strict=True), 1):
        da, ta = a
        db, tb = b
        require(ta == tb, f"State mismatch at {frame}")
        lagged += ta[0]
        states.update((",".join(map(str, (frame, *ta))) + "\n").encode("ascii"))
        left = check_frame(normal, paused, frame, da, db, domains, images)
        if frame in KEYS:
            samples[str(frame)] = sha256(left).hexdigest()
        if frame in KEYS or 29888 <= frame <= 30744:
            rows[frame] = dict(zip(FIELDS, (frame, *ta), strict=True))
        if frame in (14400, 22800) or 23025 <= frame <= 23295 or 25950 <= frame <= 26340 or frame >= 29880:
            check_samples(normal, paused, frame, da, vram=frame % 60 == 0 or frame == 26234)
    for folder in (normal, paused):
        require(sum(1 for _ in folder.glob("*.png")) == n, "Unexpected image count")
    return dict(frames=n, lagged=lagged, rgba=images.hexdigest(), states=states.hexdigest(),
                domains={key: value.hexdigest() for key, value in domains.items()}, samples=samples), rows


def defeat(folder):
    """Count live small-slot runs once per update, skipping repeated counter samples."""
    visits, previous, active = 0, None, {}
    starts, counts = {2: [], 9: []}, {2: 0, 9: 0}
    keyframes = {}
    colors = {}
    for frame in range(29888, 30745):
        ram = (folder/f"{frame}-WRAM.bin").read_bytes()
        row = (folder/f"{frame}-CGRAM.bin").read_bytes()[322:352]
        if not colors or row != last:
            colors[str(frame)] = sha256(row).hexdigest()
            last = row
        clock = ram[0x09CC]
        if previous is None:
            previous = clock
            continue
        if clock == previous:
            continue
        require((clock - previous) % 256 == 1, f"Unexpected logic clock at {frame}")
        visits += 1
        previous = clock
        if frame in KEYS:
            keyframes[str(frame)] = visits
        new = {}
        for address in range(0x1818, 0x1D18, 32):
            kind, variant = ram[address + 10:address + 12]
            if not ram[address] or (kind, variant) not in ((2, 5), (9, 128)):
                continue
            require(ram[address + 17] == 0x24 and ram[address + 18] == (0 if kind == 2 else 255),
                    f"Unexpected effect plane or queue at {frame}")
            new[address] = kind
            counts[kind] += 1
            if active.get(address) != kind:
                starts[kind].append(visits)
        active = new
    require(visits == 675 and len(starts[2]) == 43 and starts[9] == list(range(96, 337, 4)) and
            counts == {2: 43 * 22, 9: 61 * 32}, "Different room defeat")
    return dict(visits=keyframes, explosionStart=starts[2], smokeStart=starts[9],
                explosionVisits=counts[2], smokeVisits=counts[9], obj2Changes=colors)


def object_bounds(oam, slot):
    left, top = oam[4*slot:4*slot+2]
    high = oam[512+slot//4] >> (2*(slot % 4)) & 3
    return left - 256*(high & 1), top, 16 if high & 2 else 8


def object_cutoffs(oam):
    """First excluded screen column for (slot, line), in normal 8/16 OBJ mode."""
    lines = [[] for _ in range(224)]
    cutoffs = {}
    for slot in range(128):
        left, top, side = object_bounds(oam, slot)
        # The PPU counts raw X=$100 specially, even though it draws no pixels.
        tiles = tuple(x for x in range(left, left+side, 8) if left == -256 or -8 < x < 256)
        if not tiles:
            continue
        for dy in range(side):
            y = (top + dy) & 255
            if y >= 224:
                continue
            if len(lines[y]) < 32:
                lines[y].append((slot, tiles))
            else:
                cutoffs[slot, y] = 0

    # Evaluation admits the first 32 sprites, then fetch scans that list
    # backwards. Fetch is left to right within a sprite, before transparency.
    for y, line in enumerate(lines):
        if len(line) <= 17:
            continue
        remaining = 34
        for slot, tiles in reversed(line):
            if len(tiles) > remaining:
                cutoffs[slot, y] = tiles[remaining]
            remaining = max(0, remaining - len(tiles))
    return cutoffs


def object_colors(vram, oam, cgram, slots, priority, palette):
    """Visible nonzero colors. SNES keeps the first OBJ at an occupied pixel."""
    colors = {}
    for slot in slots:
        left, top, side = object_bounds(oam, slot)
        number, attr = oam[4*slot+2:4*slot+4]
        require((attr >> 4 & 3, attr >> 1 & 7) == (priority, palette), f"Wrong attributes at OBJ {slot}")
        for y in range(side):
            py = side-1-y if attr & 128 else y
            for x in range(side):
                px = side-1-x if attr & 64 else x
                dest = left+x, (top+y) & 255
                if not (0 <= dest[0] < 256 and dest[1] < 224):
                    continue
                tile = ((attr & 1) << 8) | ((number + (py//8)*16) & 0xF0) | ((number + px//8) & 15)
                index = tile_pixel(vram, 0xC000, tile, px & 7, py & 7, 4)
                if index:
                    colors.setdefault(dest, u16(cgram, 256 + 32*palette + 2*index) & 0x7FFF)
    return colors


def stage_cell(vram, plane, x, y):
    """$00:A1D9..A1DE. Each 64 by 32 map has two adjacent screen pages."""
    address = 0xA000 if plane == 1 else 0xB000
    address += (x & 256)*8 + (y & 248)*8 + (x & 248)//4
    word = u16(vram, address)
    px = (x & 7) ^ (7 if word & 0x4000 else 0)
    py = (y & 7) ^ (7 if word & 0x8000 else 0)
    index = tile_pixel(vram, 0x2000, word & 1023, px, py, 4)
    return bool(word & 0x2000), ((word >> 10 & 7)*16 + index if index else 0)


def visible_source(bg1, bg2, obj, *, mode=1):
    """Dry rooms with BG3 unused. Resolve all OBJ ties before the two maps."""
    if mode not in (1, 2):
        raise ValueError("Unsupported two-plane display mode")
    if obj and obj[0] == 3:
        return "OBJ3", obj[1]
    if bg1[0] and bg1[1]:
        return "BG1H", bg1[1]
    # Mode 2 interleaves the four OBJ levels with the four BG planes.
    if mode == 2 and obj and obj[0] == 2:
        return "OBJ2", obj[1]
    if bg2[0] and bg2[1]:
        return "BG2H", bg2[1]
    if obj and obj[0] == 2:
        return "OBJ2", obj[1]
    if mode == 2 and obj and obj[0] == 1:
        return "OBJ1", obj[1]
    if bg1[1]:
        return "BG1L", bg1[1]
    if mode == 2 and obj:
        return "OBJ0", obj[1]
    if bg2[1]:
        return "BG2L", bg2[1]
    if obj:
        return "OBJ" + str(obj[0]), obj[1]
    return "backdrop", 0


def visible_objects(vram, oam, cgram):
    """In normal OAM order a lower slot masks later slots even across priorities."""
    result = {}
    cutoffs = object_cutoffs(oam)
    for slot in range(128):
        attr = oam[slot*4+3]
        priority, palette = attr >> 4 & 3, attr >> 1 & 7
        opaque = object_colors(vram, oam, cgram, (slot,), priority, palette)
        for point, color in opaque.items():
            if point[0] < cutoffs.get((slot, point[1]), 256):
                result.setdefault(point, (priority, color, slot))
    return result


def verify_stage_frame(folder, frame, *, mode=1, vram_sample=None):
    """Compare each visible RGB555 value to the dry room layers without changing the PPU."""
    def data(n, region):
        return (folder/f"{n}-{region}.bin").read_bytes()

    if vram_sample is None:
        vram = data(frame, "VRAM")
    else:
        sample, expected = vram_sample
        vram = data(sample, "VRAM")
        require(sha256(vram).digest() == expected, f"Different VRAM at {frame}")
    oam, colors = data(frame, "OAM"), data(frame, "CGRAM")
    clock = data(frame, "WRAM")[0x09CC]
    previous = frame - 1
    scroll = data(previous, "WRAM")
    while scroll[0x09CC] == clock:
        previous -= 1
        scroll = data(previous, "WRAM")
    require((scroll[0x09CC] + 1) % 256 == clock, f"Missing scroll visit at {frame}")
    require(not any(vram[0x1000:0x2000]), f"Unexpected BG3 map at {frame}")
    x1, y1, x2, y2 = (u16(scroll, addr) for addr in range(0xB5, 0xBD, 2))
    # X2 $07:99F5 clears BG2 when both ends of the window reach the
    # screen edges. $08:8336 copies the main-screen mask to TM.
    if mode == 2:
        require(scroll[0xC1] in (0x11, 0x13) and scroll[0xC2] == 0, "Unexpected main or sub-screen mask")
    bg2_visible = mode != 2 or bool(scroll[0xC1] & 2)
    objects = visible_objects(vram, oam, colors)
    rgba = pixels(folder/f"{frame}.png")
    counts = {}
    covered = 0
    for y in range(224):
        for x in range(256):
            bg1 = stage_cell(vram, 1, x+x1, y+1+y1)
            bg2 = stage_cell(vram, 2, x+x2, y+1+y2) if bg2_visible else (False, 0)
            obj = objects.get((x, y))
            source, value = visible_source(bg1, bg2, obj, mode=mode)
            if not source.startswith("OBJ"):
                value = u16(colors, value*2) & 0x7FFF
                if obj and obj[0] == 2 and obj[1] != value:
                    covered += 1
            offset = (y*256+x)*4
            actual = sum((rgba[offset+c] >> 3) << (5*c) for c in range(3))
            if value != actual:
                raise ValueError(f"Different {source} at frame {frame}, pixel {(x, y)}: {value} vs {actual}")
            counts[source] = counts.get(source, 0) + 1
    return dict(scrollFrom=previous, scroll=[x1, y1, x2, y2], pixels=counts, coveredObj2=covered)


def graphics_banks(folder):
    """An early stage edit can keep the intro's character data despite correct actor IDs."""
    def characters(frame):
        return (folder/f"{frame}-VRAM.bin").read_bytes()[0x2460:0x8000]
    intro = characters(14400)
    cave = characters(23100)
    require(len(intro) == len(cave) == 23456 and intro != cave, "Missing graphics or stale intro tiles")
    return dict(startByte=0x2460, length=len(cave), differentBytes=sum(a != b for a, b in zip(intro, cave)),
                intro=sha256(intro).hexdigest(), cave=sha256(cave).hexdigest())


def drill_order(folder):
    """Test the hub in front of the shaft on both extension and return."""
    result = {}
    for frame, (hub, end) in ((23100, (29, 40)), (23280, (29, 37))):
        blocks = [(folder/f"{frame}-{kind}.bin").read_bytes() for kind in ("VRAM", "OAM", "CGRAM")]
        head = object_colors(*blocks, range(hub, hub+2), 2, 6)
        column = object_colors(*blocks, range(hub+2, end), 2, 6)
        rgba = pixels(folder/f"{frame}.png")
        witnesses = {(x, y) for x, y in head.keys() & column.keys()
                     if 64 <= y < 144 and head[x, y] != column[x, y]}
        require(witnesses, f"Missing hub / shaft overlap at {frame}")
        for x, y in witnesses:
            offset = (y*256+x)*4
            shown = sum((rgba[offset+c] >> 3) << (5*c) for c in range(3))
            require(shown == head[x, y], f"Hub hidden at {frame} pixel {(x, y)}")
        result[str(frame)] = len(witnesses)
    return result


def arm_order(folder):
    """Independent color witnesses for the arm in front of the cab and treads."""
    blocks = [(folder/f"26234-{name}.bin").read_bytes() for name in ("VRAM", "OAM", "CGRAM")]
    frame = pixels(folder/"26234.png")
    arm = object_colors(*blocks, range(18, 30), 3, 4)
    body = object_colors(*blocks, range(38, 61), 2, 4)
    for (x, y), color in arm.items():
        offset = (y*256+x)*4
        shown = sum((frame[offset+c] >> 3) << (5*c) for c in range(3))
        require(color == shown, f"Arm not visible at {(x, y)}")
    common = arm.keys() & body.keys()
    distinct = sum(arm[point] != body[point] for point in common)
    require(arm and distinct, "No overlapping witnesses for arm order")
    return dict(frame=26234, pixels=len(arm), overlap=len(common), distinct=distinct)


def validate_capture(folder, mode):
    root = private(folder)
    check_inputs("X3", root/"source.sfc", root/"emulator/Firmware/SNES_cx4.rom")
    require((root/"read.lua").read_text(encoding="utf-8") == script(root, mode),
            f"Unexpected controller or observer in {mode}")
    return audit.playback_checks(root, mode, "X3")


def compare(normal, paused):
    roots = tuple(map(private, (normal, paused)))
    warnings = {mode: validate_capture(folder, mode) for folder, mode in zip(roots, MODES, strict=True)}
    summary, states = compare_frames(*roots, LENGTH)
    return dict(game="X3", region="USA", revision=audit.REVISIONS["X3"], firmware=audit.CX4,
                emulator="BizHawk 2.11", core=audit.selected_core("X3"), speed=100, size=[256, 224],
                controller=CONTROLLER, paired=summary, warnings=warnings, banks=graphics_banks(roots[0]),
                planes={str(i): verify_stage_frame(roots[0], i)
                        for i in (23040, 23100, 23160, 23220, 23280, 26220, 26234)},
                drill=drill_order(roots[0]),
                milestones={str(i): states[i] for i in KEYS}, arm=arm_order(roots[0]), defeat=defeat(roots[0]))


def controller_main(description, capture, compare, root):
    parser = argparse.ArgumentParser(description=description)
    commands = parser.add_subparsers(dest="command", required=True)
    run = commands.add_parser("capture", help="record one complete pass from power-on")
    run.add_argument("mode", choices=MODES)
    run.add_argument("folder", type=Path)
    for option in ("emulator", "rom", "firmware"):
        run.add_argument("--" + option, type=Path, required=True)
    run.add_argument("--timeout", type=int, default=10800)
    pair = commands.add_parser("compare", help="check both passes and print a JSON receipt")
    pair.add_argument("normal", type=Path)
    pair.add_argument("paused", type=Path)
    pair.add_argument("--verify", action="store_true", help="also require the reviewed result")
    args = parser.parse_args()
    if args.command == "capture":
        receipt = capture(args.folder, args.emulator, args.rom, args.firmware, args.mode, args.timeout)
    else:
        receipt = compare(args.normal, args.paused)
        if args.verify:
            reference = json.loads((root/"paired.json").read_text(encoding="utf-8"))
            require(receipt.keys() == reference.keys(), "Unexpected fields in receipt")
            for key, value in receipt.items():
                if key != "warnings":
                    require(reference[key] == value, f"Different {key} from reviewed receipt")
    print(json.dumps(receipt, indent=2, ensure_ascii=True))


def main():
    controller_main(__doc__, capture, compare, ROOT)


if __name__ == "__main__":
    main()
