"""Observe the first X2 Pararoid room in a private control after Slope Jumps."""
import argparse
import csv
from collections import Counter, defaultdict
from functools import lru_cache
import json
from pathlib import Path
from hashlib import sha256
import sys

import linux_movie_audit as audit
from linux_movie_audit import require, digest
from linux_x2_water import private, background, rgb5, tile_pixel, u16
from native_obj_order import Entry, Submission, mode1_winner, project, unpack
from native_x2_moth_parts import ordered
from native_sprite_assemblies import asm
import native_x2_moth_approach as opening
import native_x2_moth_finish as fight

SLOPE = opening.slope
LAST = 1147
TURN = 915
VIEWS = {"normal": None, "bg": "11110000", "objects": "00001111", "no-bg1": "01111111"}
OBS = r"""
local pads = {@KEYS@}
local function supply(n)
 local names={"B","Y","Select","Start","Up","Down","Left","Right","A","X","L","R"}
 local held={}
 for k,name in ipairs(names) do held[name]=(pads[n]&(65536>>k))~=0 end
 joypad.set(held,1)
end
local low=assert(io.open(out.."low.bin","wb"))
local function block(stream,name,n)
 local a=memory.read_bytes_as_array(0,n,name)
 local first=a[0]~=nil and 0 or 1
 for p=first,n+first-1,256 do
  stream:write(string.char(table.unpack(a,p,math.min(p+255,n+first-1))))
 end
end
local function store(name,domain,n)
 local stream=assert(io.open(out..name..".bin","wb"))
 block(stream,domain,n)
 stream:close()
end
local detailed=@DETAIL@
local q=assert(io.open(out.."logic.csv","w"))
local ports=assert(io.open(out.."ports.csv","w"))
q:write("step,clock,pc,d,x,y,a,flags,frameID,cell,attr,selector,worldX,worldY\n")
ports:write("step,address,value,pc,clock,v,h\n")
local function hook(site)
 local id=event.on_bus_exec(function()
  local step=emu.framecount()+1-568
  if step<1 then return end
  local r=emu.getregisters()
  local slot=site==0xD42A and (r.X&0xFFFF) or r.D
  if slot<0 or slot>0x1F80 then slot=0 end
  local v={step,b(0x9CC),site,r.D,r.X,r.Y,r.A,b(slot+15),b(slot+22),b(slot+23),
   b(slot+17),b(slot+18),u(slot+5),u(slot+8)}
  q:write(table.concat(v,","),"\n")
  if site==0xD291 then
   store("queues-"..step,"WRAM",0x880)
  end
 end,site,"X2 slots "..site,"System Bus")
 assert(id and #id>1)
end
local function watch()
 for _,site in ipairs({0xD8A7,0xD8BC,0xD8D1,0xD8E6,0xD8FB,0xD910,0xD291,0xD42A,0xD29D}) do hook(site) end
 for _,base in ipairs({0,0x60000}) do
  for _,addr in ipairs({0x2101,0x2105,0x2107,0x2108,0x2109,0x210B,0x210C,0x2123,0x2124,0x2125,
                       0x212C,0x212D,0x212E,0x212F,0x2130,0x2131,0x420C}) do
   local bus=base+addr
   local id=event.on_bus_write(function(at,value)
    local step=emu.framecount()+1-568
    if step<1 then return end
    local r=emu.getregisters()
    ports:write(table.concat({step,at,value%256,r.PC,b(0x9CC),r.V,r.H},","),"\n")
   end,bus,"X2 room port "..bus,"System Bus")
   assert(id and #id>1)
  end
 end
end
local stored={}
local function observe(i)
 block(low,"WRAM",8192)
 low:flush()
 if i<568 then return end
 local step=i-568
 if detailed then
  store(step.."-OAM","OAM",544)
  store(step.."-CGRAM","CGRAM",512)
  local key=memory.hash_region(0,65536,"VRAM")
  if not stored[key] then
   store("VRAM-"..key,"VRAM",65536)
   stored[key]=true
  end
  q:flush()
  ports:flush()
 end
end
@PLANES@
"""
BRANCH = r""" if i==569 then
  assert(movie.isloaded() and movie.getreadonly() and emu.framecount()==568)
  movie.stop()
  put("branch",tostring(movie.isloaded()),emu.framecount())
  if not STEP then client.unpause() end
  if @DETAIL@ then watch() end
 end
 if i>568 then supply(i-568) end
 emu.frameadvance()"""


def held(n, turn=False):
    """The turn changes only controller one, starting after the first room checkpoint at +425."""
    if n <= opening.END:
        return opening.synthetic(n)
    if turn:
        return opening.RIGHT | (fight.JUMP if 509 <= n <= 531 else 0)
    return fight.keys(n)


def controller(turn, pads):
    """Optional continuations are ordered like the movie, starting with the first new input."""
    if pads is None:
        return tuple(held(n, turn) for n in range(1, (TURN if turn else LAST)+1))
    require(not turn and isinstance(pads, tuple) and pads and
            all(type(x) is int and 0 <= x < 65536 and not x & 15 for x in pads),
            "Supply a single SNES controller sequence")
    return pads


def script(folder, view, turn=False, *, pads=None, first=0):
    """Keep every low-WRAM and memory-domain sample, optionally deferring the expensive display observers."""
    inputs = controller(turn, pads)
    last = len(inputs)
    require(type(first) is int and 0 <= first < last, "Invalid first display window")
    mode = "normal"
    data = audit.render(folder, "X2", mode)
    flags = VIEWS[view]
    detail = "true" if view == "normal" else "false"
    select = "" if flags is None else "emu.setrenderplanes(" + ",".join(
        "true" if char == "1" else "false" for char in flags) + ")"
    extra = (OBS.replace("@KEYS@", ",".join(map(str, inputs)))
             .replace("@PLANES@", select).replace("@DETAIL@", detail))
    for old, new in (
            ("local LAST = 60", "local LAST = 568"),
            ("local function sample(i)", extra+"local function sample(i)"),
            ('assert(client.ispaused()==(STEP or i==0),"Unexpected pause status")',
             'assert((i==568 and not STEP) or client.ispaused()==(STEP or i==0),"Unexpected pause status")'),
            ('assert(movie.isloaded() and (movie.mode()=="PLAY" or (i==LAST and movie.length()==i)),"Movie stopped early")',
             'assert((i<=568 and movie.isloaded() and movie.getreadonly() and (movie.mode()=="PLAY" or i==568)) or (i>568 and not movie.isloaded()),"Boundary error")'),
            (" file:write(i)", " observe(i)\n file:write(i)"),
            ("for i=1,LAST do", f"for i=1,{568+last} do"),
            (" emu.frameadvance()", BRANCH.replace("@DETAIL@", detail)),
            ('put("verified",LAST+1,', f'put("verified",{569+last},'),
            ("\nlog:close()", "\nlow:close()\nq:close()\nports:close()\nlog:close()")):
        require(data.count(old) == 1, "Review audit template " + old)
        data = data.replace(old, new)
    if first:
        start = START+first
        for old, new in (
                (" if i<568 then return end", f" if i<{start} then return end"),
                (' client.screenshot(out.."native-"..i..".png")',
                 f' if i>={start} then client.screenshot(out.."native-"..i..".png") end'),
                (f"  if {detail} then watch() end\n end\n if i>568",
                 f" end\n if i=={start} and {detail} then watch() end\n if i>568")):
            require(data.count(old) == 1, "Review display window " + old)
            data = data.replace(old, new)
    return data


def capture(folder, view, emulator, movie, rom, firmware, timeout, turn=False, *, pads=None, first=0):
    ref = SLOPE.references()[SLOPE.SLOPE]
    require(digest(movie) == ref["movie_sha256"] and audit.inspect(movie, rom, firmware) == ("X2", 568),
            "Check the original Slope Jumps movie, ROM and firmware")
    folder = private(folder)
    mode = "normal"
    audit.capture(folder, emulator, movie, rom, firmware, "X2", mode, timeout,
                  script_text=script(folder, view, turn, pads=pads, first=first), x11_shm=False)


START = 568
FLIGHT = ("normal", "objects", "bg", "no-bg1")
DATA = audit.ROOT / "docs/parity/cloud-reviews/b164-pararoid-display.json"
PINS = audit.ROOT / "docs/parity/native-cx4-windows/movie.json"
BLOCK = 8192
PARENT, CHASSIS = 0xD18, 0xD58
MAIN = tuple(range(0xD98, 0xF19, 64))
CROWD = (PARENT, *MAIN, 0xF58, 0xF98)
NEAR, CENTER, FAR = 0xE18, 0xE58, 0xED8
# Front first. The isolated host test measures a back-to-front list.
HOST = (0xDD8, 0xE98, CENTER, 0xD98, NEAR, FAR, 0xF18)
RANK = {a: n for n, a in enumerate(HOST)}
FORWARD_POINTS = {31: (254, 165), 32: (254, 157), 404: (183, 188), 605: (221, 184), 727: (153, 84)}
TURN_POINTS = {668: (228, 151), 703: (170, 102)}
QUEUE = (0xD8A7, 0xD8BC, 0xD8D1, 0xD8E6, 0xD8FB, 0xD910)
WRITES = ((0x420C, 0), (0x2105, 9), (0x2130, 0), (0x2131, 0), (0x2123, 0),
          (0x2124, 0), (0x2125, 2), (0x2109, 10), (0x210C, 0), (0x420C, 0),
          (0x212C, 23), (0x212D, 0))


def fingerprint(data):
    return sha256(data).hexdigest().upper()


def block(data, step):
    pos = (START+step)*BLOCK
    return data[pos:pos+BLOCK]


def receipt(folder, view, turn=False, *, pads=None, first=0):
    volume = START+1+len(controller(turn, pads))
    folder = private(folder)
    ref = SLOPE.references()[SLOPE.SLOPE]
    fixed = json.loads(PINS.read_bytes())
    require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, view, turn, pads=pads, first=first),
            "Changed renderer settings, observers or controller data")
    movie = folder/"recording.bk2"
    emu = folder/"emulator"
    require(digest(movie) == ref["movie_sha256"] and
            audit.inspect(movie, folder/"source.sfc", emu/"Firmware/SNES_cx4.rom") == ("X2", START),
            "Check the private X2 recording, revision and firmware")
    require(digest(emu/"EmuHawk.exe") == fixed["emuHawkSha256"] and
            digest(emu/"dll/bsnes.wbx.zst") == fixed["coreFileSha256"], "Build mismatch")
    mode = "normal"
    warnings = audit.playback_checks(folder, mode, "X2")
    log = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
    proof = ("version 2.11 Lua 5.4", "image SNES "+audit.REVISIONS["X2"].upper(),
             "movie true true 568 PLAY true", "core BSNESv115+ BSNESv115+", "branch false 568",
             f"verified {volume} normal false 100 true 0")
    require(all(log.count(line) == 1 for line in proof), "Unexpected core, branch or completion")
    fields, rows = audit.read_trace(folder/"domains.csv", view, volume)
    labels, states = audit.read_trace(folder/"frames.csv", view, volume)
    require(fields == ["frame", "WRAM:131072", "VRAM:65536", "CGRAM:512", "OAM:544", "APURAM:65536"]
            and all(audit.SHA256.fullmatch(x) for row in rows for x in row[1:]), "Invalid domain log")
    require(labels == audit.FIELDS and all(r[1] in ("0", "1") and r[2] == "1"
            and all(x.isdecimal() for x in r) for r in states), "Invalid state log")
    low = (folder/"low.bin").read_bytes()
    require(len(low) == volume*BLOCK and fingerprint(low[:(START+1)*BLOCK]) == ref["scene_sha256"],
            "Failed to reproduce the 569 original low WRAM samples")
    return low, rows, states, warnings


def records(folder, file, last=LAST, *, first=1):
    table = defaultdict(list)
    with (folder/file).open(encoding="utf-8", newline="") as stream:
        for row in csv.DictReader(stream):
            step = int(row.pop("step"))
            table[step].append({k: int(v) for k, v in row.items()})
    require(list(table) == list(range(first, last+1)), "Missing visits in " + file)
    return table


def submission(entry, w):
    slot = entry["x"]
    require(slot+24 < len(w), "Invalid direct page")
    return Submission(slot, entry["selector"], entry["worldX"], entry["worldY"],
                      entry["attr"], entry["frameID"], entry["cell"], w[slot+24])


def command(folder, s, w, rows):
    """Check the queued WRAM words before the CX4 command, including any empty queues."""
    q = (folder/f"queues-{s}.bin").read_bytes()
    require(len(q) == 0x880 and q[0xE4] == 16 and max(q[0xE8:0xEE]) <= 32, f"HUD or queue size +{s}")
    groups = [tuple(u16(q, 0x700+64*k+2*j) for j in range(n))
              for k, n in enumerate(q[0xE8:0xEE])]
    queues = [(0x700+64*k, slot) for k, group in enumerate(groups) for slot in group]
    require(all(row["clock"] == w[0x9CC] for row in rows), f"Actor clock +{s}")
    begin = next(i for i, row in enumerate(rows) if row["pc"] == 0xD291)
    require(all(r["pc"] in QUEUE for r in rows[:begin])
            and [tuple(r["d"] for r in rows[:begin] if r["pc"] == site) for site in QUEUE] == groups,
            f"Queue append sites +{s}")
    require(rows[-1]["pc"] == 0xD29D and all(r["pc"] == 0xD42A for r in rows[begin+1:-1]),
            f"Command bounds +{s}")
    actors = tuple(submission(r, w) for r in rows[begin+1:-1])
    require(tuple(a.owner for a in actors) == ordered(w, queues), f"Command order +{s}")
    return actors, q[0xE4]


def projection(image, w, actors, reserve, oam):
    predicted = project("X2", image, actors, (u16(w, 0x1E5D), u16(w, 0x1E60)), reserve)
    entries = unpack(oam)
    require(all(p.entry == entries[p.entry.slot] for p in predicted), "Unexpected packed OBJ")
    require(all(e.y == 240 for e in entries[reserve+len(predicted):]), "Unexplained trailing OBJ")
    return predicted, entries


def fetch_rows(entries):
    """Candidate screen columns, then those outside the observed tile budget.

    Visit object slots backwards for fetch, left screen half before right.
    For this route we also bound *all* entries on a line before X clipping,
    so there is no ambiguity about which 32 objects can be evaluated.
    """
    full = [0] * 224
    tiles = [[] for _ in full]
    for e in reversed(entries):
        if e.y == 240:
            continue
        candidates = tuple((e.slot, x) for x in range(e.x, e.x+e.side, 8)
                           if -7 <= x <= 255 or e.x == -256)
        for row in range(e.y, e.y+e.side):
            y = row & 255
            if y < 224:
                full[y] += 1
                tiles[y].extend(candidates)
    require(max(full) <= 32, "Object evaluation overflow needs its own control")
    return max(full), max(map(len, tiles)), {y: set(row[34:]) for y, row in enumerate(tiles) if len(row) > 34}


@lru_cache(maxsize=8192)
def tile(data, hflip, vflip):
    """Only opaque pixels. The cache is keyed by the entire character, including both plane pairs."""
    planes = len(data)//8
    return tuple((x ^ (7 if hflip else 0), y ^ (7 if vflip else 0), index)
                 for y in range(8) for x in range(8)
                 if (index := tile_pixel(data, 0, 0, x, y, planes)))


def inked(e, vram):
    """Yield screen point, eight-pixel fetch origin and CGRAM index."""
    h, v = bool(e.attr & 64), bool(e.attr & 128)
    base = 0xC000 + (e.attr & 1)*0x2000
    palette = 128 + ((e.attr >> 1) & 7)*16
    for yi in range(e.side//8):
        top = e.y + 8*(e.side//8-1-yi if v else yi)
        row = ((e.tile >> 4)+yi) & 15
        for xi in range(e.side//8):
            left = e.x + 8*(e.side//8-1-xi if h else xi)
            if not -7 <= left <= 255:
                continue
            at = base + 32*(16*row+((e.tile+xi) & 15))
            for dx, dy, index in tile(vram[at:at+32], h, v):
                x, y = left+dx, (top+dy) & 255
                if 0 <= x < 256 and y < 224:
                    yield x, y, left, palette+index


def coverage(entries, vram, rejected):
    """Include the HUD and any earlier opaque cells of the same actor."""
    points, cut = defaultdict(list), defaultdict(list)
    for e in entries:
        if e.y == 240:
            continue
        for x, y, base, color in inked(e, vram):
            table = cut if y in rejected and (e.slot, base) in rejected[y] else points
            table[x, y].append((e.slot, color))
    return points, cut


def scenery(vram, x, y, layer):
    """Read one BG1/BG2 cell from the observed two-screen horizontal maps."""
    x, y = x & 511, y & 255
    offset = (x >> 8)*1024 + (y >> 3)*32 + ((x >> 3) & 31)
    word = u16(vram, (0xA000 if layer == 1 else 0xB000)+2*offset)
    dx = (x & 7) ^ (7 if word & 0x4000 else 0)
    dy = (y & 7) ^ (7 if word & 0x8000 else 0)
    index = tile_pixel(vram, 0x2000, word & 1023, dx, dy, 4)
    return word, ((word >> 10) & 7)*16+index if index else 0


class Plane:
    """Use the submitted scroll values and the following display's tile and palette contents."""
    def __init__(self, low, vram, cgram):
        self.vram = vram
        self.offsets = tuple((u16(low, i), 1+u16(low, i+2)) for i in (0xB5, 0xB9, 0xBD))
        self.palette = tuple(u16(cgram, 2*j) & 0x7FFF for j in range(256))

    def layers(self, x, y):
        result = {}
        for layer, (dx, dy) in enumerate(self.offsets, 1):
            word, addr = (background(self.vram, x+dx, y+dy) if layer == 3
                          else scenery(self.vram, x+dx, y+dy, layer))
            if addr:
                result[layer] = (word, self.palette[addr])
        return result


@lru_cache(maxsize=108)
def priorities(priority, flags):
    """Only the two priority bits survive OBJ arbitration. Cache at most 4 × 3³ cases."""
    high = dict(flags)
    representative = Entry(0, 0, 0, 0, priority << 4, 8)
    win = mode1_winner(9, representative, high)
    bg = mode1_winner(9, None, high)
    high.pop(1, None)
    return win, bg, mode1_winner(9, representative, high)


def colors(entry, obj, layers, backdrop):
    """Color per renderer view, including coincident colors on separate layers."""
    flags = tuple((k, bool(w & 0x2000)) for k, (w, _) in layers.items())
    win, bg, uncovered = priorities(entry.priority, flags)

    def pick(which):
        if which == "backdrop":
            return backdrop
        if which.startswith("OBJ"):
            return obj
        return layers[int(which[2])][1]

    return win, uncovered, (pick(win), obj, pick(bg), pick(uncovered))


def pixels(folder, n):
    from PIL import Image
    with Image.open(folder/f"native-{n}.png") as im:
        require(im.format == "PNG" and im.mode == "RGB" and im.size == (256, 224), "Unexpected image layout")
        im.load()
        return im.copy()


def decode(folder, step, domains):
    oam = (folder/f"{step}-OAM.bin").read_bytes()
    cgram = (folder/f"{step}-CGRAM.bin").read_bytes()
    key = domains[2]
    vram = (folder/f"VRAM-{key}.bin").read_bytes()
    require(tuple(map(len, (oam, cgram, vram))) == (544, 512, 65536)
            and tuple(map(fingerprint, (vram, cgram, oam))) == tuple(domains[2:5]),
            f"Corrupt display dumps on +{step}")
    return oam, cgram, vram


def views(base, s, handles):
    return tuple(pixels(base/view, START+s+1).load() for view in handles)


class Sight:
    """Measure distinct opaque points per actor before and after covering layers."""
    def __init__(self):
        self.n = self.own = self.shown = 0
        self.min_y, self.max_y = 224, -1
        self.first_y, self.last_y = 224, -1

    def mark(self, y, own, visible):
        self.n += 1
        self.min_y = min(self.min_y, y)
        self.max_y = max(self.max_y, y)
        if own:
            self.own += 1
        if visible:
            self.shown += 1
            self.first_y = min(self.first_y, y)
            self.last_y = max(self.last_y, y)

    def values(self):
        return [self.n, self.own, self.shown, self.min_y, self.max_y, self.first_y, self.last_y]


def full_group(step, entries, owners, rank=RANK):
    """Only permute complete contiguous groups with equal priority."""
    active = [n for n, addr in enumerate(owners) if addr in rank]
    if not active or set(owners[i] for i in active) != set(rank):
        return False
    require(active == list(range(active[0], active[-1]+1)) and
            all(entries[i].priority == 2 for i in active), f"Cannot isolate component order +{step}")
    return True


def horizon(step, plane):
    """Use the same screen line across the settled camera, descent, attachment and first walk."""
    if not 66 <= step <= 727:
        return None
    dx, dy = plane.offsets[0]
    line = []
    for y in (190, 191):
        cells = [scenery(plane.vram, x+dx, y+dy, 1) for x in range(160, 240)]
        word, index = cells[43]
        line.extend([sum(1 for w, i in cells if i and w & 8192), word, index])
    return [dx, dy, *line]


def measure(step, entries, placements, plane, points, rejected, cut, screens, *, crowd=CROWD, rank=RANK):
    """Read every overflow row and every on-screen intersection involving a tracked slot."""
    require([p.entry.slot for p in placements] == list(range(16, 16+len(placements))),
            f"Noncontiguous OAM slots +{step}")
    owners = [0]*16+[p.owner for p in placements]
    complete = full_group(step, entries, owners, rank)
    lookup = TURN_POINTS if len(screens) == 2 else FORWARD_POINTS
    witness = lookup.get(step)
    sample_point = None
    changes = Counter()
    tally = Counter()
    crosses, examples = Counter(), {}
    sample = defaultdict(Sight)
    palette = plane.palette
    for y in rejected:
        for x in range(256):
            kept = points.get((x, y))
            addr = kept[0][1] if kept else 0
            require(rgb5(screens[1][x, y]) == palette[addr], f"+{step} OBJ overflow at {x},{y}")
            removed = cut.get((x, y))
            if removed:
                slot, pal = removed[0]
                if (not kept or slot < kept[0][0]) and palette[pal] != palette[addr]:
                    tally["changed"] += 1
                    examples.setdefault("loss", [x, y, owners[slot], slot, palette[pal], palette[addr]])
    for (x, y), hits in points.items():
        slot, addr = hits[0]
        owner = owners[slot]
        if owner not in crowd and not any(owners[i] in crowd for i, _ in hits[1:]):
            continue
        layers = plane.layers(x, y)
        label, reveal, target = colors(entries[slot], palette[addr], layers, palette[0])
        values = tuple(rgb5(img[x, y]) for img in screens)
        if values != target[:len(values)]:
            raise ValueError(f"+{step} at ({x},{y}) {label} {values} expected {target} with {layers}")
        tally[label] += 1
        shown = label.startswith("OBJ")
        if complete and shown and owner in rank and (len(hits) > 1 or (x, y) == witness):
            # Do not reschedule the scanline fetch. Change only owner order, keeping the
            # first opaque cell of a given owner, its palette and its real background.
            other, index = min(hits, key=lambda hit: rank.get(owners[hit[0]], len(rank)))
            if palette[index] != palette[addr]:
                changes[f"{owner:X}>{owners[other]:X}"] += 1
            if (x, y) == witness:
                sample_point = [x, y, slot, other, [[s, f"{owners[s]:X}", palette[i]] for s, i in hits]]
        previous = set()
        for i, pix in hits:
            current = owners[i]
            if current not in crowd or current in previous:
                continue
            previous.add(current)
            sample[current].mark(y, current == owner, current == owner and shown)
            if current == owner:
                if not shown and len(screens) == 4 and reveal.startswith("OBJ"):
                    tally["restored"] += 1
                    examples.setdefault(f"floor_{current:X}", [x, y, slot, layers[1][0], target[0], target[1]])
                continue
            if not shown or owner not in crowd:
                continue
            if palette[addr] != palette[pix]:
                name = f"{owner:X}>{current:X}"
                crosses[name] += 1
                examples.setdefault(name, [x, y, slot, i, palette[addr], palette[pix]])
    require(witness is None or sample_point is not None, f"Lost overlap +{step}")
    return dict(complete=complete, changes=dict(changes), witness=sample_point,
                counts=dict(tally), masks={f"{k:X}": v.values() for k, v in sample.items()},
                pairs=dict(crosses), examples=examples)


def observe(base, image, *, turn=False, progress=None):
    """Verify the final producer too. Its following display is outside the run."""
    handles = FLIGHT[:2] if turn else FLIGHT
    last = TURN if turn else LAST
    folder = base/"normal"
    low, domains, state, warn = receipt(folder, "normal", turn)
    require(image == (folder/"source.sfc").read_bytes(), "Decoder and movie revisions differ")
    warnings = {"normal": warn}
    for view in handles[1:]:
        other, fields, rows, messages = receipt(base/view, view, turn)
        require((other, fields, rows) == (low, domains, state), f"Different simulation with {view}")
        warnings[view] = messages
    logic = records(folder, "logic.csv", last)
    ports = records(folder, "ports.csv", last)
    results = []
    for s in range(1, last+1):
        w, before = block(low, s), block(low, s-1)
        require(w[0x9CC] == (before[0x9CC]+1) & 255, f"Changed logic tick +{s}")
        require([(p["address"]-0x60000, p["value"]) for p in ports[s]] == list(WRITES)
                and all(p["clock"] == before[0x9CC] for p in ports[s]), f"Unexpected PPU state +{s}")
        actors, reserve = command(folder, s, w, logic[s])
        owners = [a.owner for a in actors]
        require(CHASSIS not in owners and [a for a in owners if a in MAIN] ==
                [a for a in MAIN if a in owners], f"Changed main part order +{s}")
        if s == last:
            break
        # The command built by visit s reaches OAM on the following display.
        oam, cgram, vram = decode(folder, s+1, domains[s+1+START])
        packed, entries = projection(image, w, actors, reserve, oam)
        objects, cols, rejected = fetch_rows(entries)
        points, cut = coverage(entries, vram, rejected)
        plane = Plane(w, vram, cgram)
        stats = measure(s, entries, packed, plane, points, rejected, cut, views(base, s, handles))
        stats.update(step=s, floor=horizon(s, plane), commands=len(actors), accepted=len(packed), maxObj=objects, maxTiles=cols,
                     clippedRows=len(rejected), clippedPixels=len(cut),
                     poses={f"{a.owner:X}": [a.group, a.pose, a.attr, a.x, a.y,
                                              sum(p.owner == a.owner for p in packed)] for a in actors
                            if a.owner in CROWD})
        results.append(stats)
        if progress:
            progress(stats)
    return results, warnings



def boundaries(rows, predicate):
    found = [r["step"] for r in rows if predicate(r)]
    return [found[0], found[-1], len(found)] if found else []


def overlap(rows):
    """Only count distinguishable colors with an OBJ winner on the composite screen."""
    total = Counter()
    for row in rows:
        total.update(row["pairs"])
    result = {}
    for key in sorted(total):
        first, last, count = boundaries(rows, lambda r: key in r["pairs"])
        sample = next(r["examples"][key] for r in rows if key in r["pairs"])
        result[key] = [first, last, count, total[key], *sample]
    return result


def by_actor(rows, crowd=CROWD):
    result = {}
    for address in crowd:
        key = f"{address:X}"
        commands = [r for r in rows if key in r["poses"]]
        seen = [r for r in rows if key in r["masks"]]
        if not commands:
            continue
        detail = dict(command=boundaries(rows, lambda r: key in r["poses"]),
                      accepted=boundaries(commands, lambda r: r["poses"][key][5]))
        for n, label in enumerate(("opaque", "firstObj", "visible")):
            detail[label] = boundaries(seen, lambda r: r["masks"][key][n])
        for row in seen:
            if row["masks"][key][2]:
                detail["firstRows"] = row["masks"][key][5:]
                break
        for row in seen:
            if (pixel := row["examples"].get(f"floor_{key}")) is not None:
                detail["withoutBG1"] = [row["step"], *pixel]
                break
        result[key] = detail
    return result


def report(rows, *, turn=False):
    last = TURN if turn else LAST
    require([r["step"] for r in rows] == list(range(1, last)), "Missing command or following display")
    totals = Counter()
    for r in rows:
        totals.update(r["counts"])
    out = dict(views=list(FLIGHT[:2] if turn else FLIGHT), producers=last, displays=len(rows),
               commands=sum(r["commands"] for r in rows), accepted=sum(r["accepted"] for r in rows),
               maxObjects=max(r["maxObj"] for r in rows), maxTiles=max(r["maxTiles"] for r in rows),
               overflow=boundaries(rows, lambda r: r["clippedRows"]),
               clippedRows=sum(r["clippedRows"] for r in rows),
               clippedPoints=sum(r["clippedPixels"] for r in rows), counts=dict(sorted(totals.items())),
               actors=by_actor(rows), winners=overlap(rows))
    out["fixedOrder"] = dict(complete=boundaries(rows, lambda r: r["complete"]),
                              changes=dict(sorted(sum((Counter(r["changes"]) for r in rows), Counter()).items())),
                              samples={str(r["step"]): r["witness"] for r in rows if r["witness"]})
    floor = [r for r in rows if r["floor"] is not None]
    out["horizon"] = dict(first=floor[0]["step"], last=floor[-1]["step"],
                          samples=len(floor), distinct=sorted([list(t) for t in {tuple(r["floor"]) for r in floor}]))
    losses = [[r["step"], *r["examples"]["loss"]] for r in rows if "loss" in r["examples"]]
    if losses:
        out["firstLoss"] = losses[0]
    if not turn:
        out["settlingOmissions"] = [r["step"] for r in rows[342:403] if "D18" not in r["poses"]]
        out["burialWinners"] = {str(n): {k: v for k, v in row["pairs"].items() if "D18" in k}
                                 for n in (343, 403, 404, 409, 416) for row in (rows[n-1],)}
    if turn:
        out["winnersAfterTurn"] = overlap(rows[667:])
    checks = (667, 668, 669, 685, 716) if turn else (
        66, 138, 211, 284, 306, 342, 343, 344, 345, 402, 403, 404, 409, 416, 417, 593, 601, 605, 607, 667, 727)
    out["attachment"] = {
        str(n): [*rows[n-1]["poses"]["D18"], *rows[n-1]["masks"].get("D18", [])]
        if "D18" in rows[n-1]["poses"] else [] for n in checks}
    out["walk"] = {
        str(n): {k: [p[1], p[2], *r["masks"].get(k, [])] for k, p in r["poses"].items()
                 if int(k, 16) in (PARENT, NEAR, CENTER, FAR, MAIN[-1])}
        for n in ((667, 668, 669, 685, 716) if turn else (66, 404, 593, 601, 605, 607, 668, 727))
        for r in (rows[n-1],)}
    return out


def together(primary, turned):
    """At the fork only the controller changes. Disabled render planes do not alter the first visits."""
    for a, b in zip(primary[:opening.END], turned[:opening.END], strict=True):
        for key in ("commands", "accepted", "masks", "poses", "pairs", "clippedRows", "clippedPixels", "changes", "floor"):
            require(a[key] == b[key], f"Changed {key} before the fork at +{a['step']}")
    return dict(schema=1, inputFrames=START, sharedContinuation=opening.END,
                primary=report(primary), turn=report(turned, turn=True))


def verify(primary, turn):
    primary, turn = private(primary), private(turn)
    require(primary != turn, "Use separate trial directories")
    image = asm.load_game("X2")
    normal = primary/"normal"
    alternate = turn/"normal"
    limit = BLOCK*(START+1+opening.END)
    with (normal/"low.bin").open("rb") as a, (alternate/"low.bin").open("rb") as b:
        require(a.read(limit) == b.read(limit) and a.read(BLOCK) != b.read(BLOCK),
                "The first changed low WRAM block must be +426")
    a, first = observe(primary, image)
    b, other = observe(turn, image, turn=True)
    return together(a, b), dict(primary=first, turn=other)


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--primary", type=Path, required=True, help="Four private renderer runs")
    cli.add_argument("--turn", type=Path, required=True, help="Two private renderer runs with an alternate input")
    cli.add_argument("--capture", action="store_true", help="Start six fresh instances before verification")
    cli.add_argument("--write", action="store_true", help="Regenerate the public measurements")
    cli.add_argument("--timeout", type=int, default=1800)
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    args = cli.parse_args()
    primary, turn = private(args.primary), private(args.turn)
    require(primary != turn and primary not in turn.parents and turn not in primary.parents,
            "Use independent directories outside Git")
    if args.capture:
        require(sys.platform == "linux" and args.emulator and args.emulator.name == "EmuHawk.exe"
                and args.emulator.is_file() and args.movie and args.rom and args.cx4 and args.timeout > 0,
                "Supply a local BizHawk 2.11 installation, X2 movie, ROM and firmware")
        require(not primary.exists() and not turn.exists(), "Select two new private directories")
        require(asm.load_game("X2") == args.rom.read_bytes(), "Check XSHARP_TEST_ROM_X2")
        for base, selected in ((primary, FLIGHT), (turn, FLIGHT[:2])):
            base.mkdir(mode=0o700, parents=True, exist_ok=False)
            for name in selected:
                capture(base/name, name, args.emulator, args.movie, args.rom, args.cx4,
                        args.timeout, turn=base == turn)
    result, warnings = verify(primary, turn)
    if args.write:
        DATA.write_text(json.dumps(result, indent=2, ensure_ascii=False)+"\n", encoding="utf-8")
    require(json.loads(DATA.read_bytes()) == result, "Display measurements changed")
    print(json.dumps(dict(verified=[result[k]["displays"] for k in ("primary", "turn")],
                          warnings=warnings), indent=2))


if __name__ == "__main__":
    main()
